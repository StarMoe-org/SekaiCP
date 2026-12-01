using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace Sekai.CPLite
{
	/// <summary>
	/// Account-free start, same route as SekaiVL:
	/// 1. versions/current_version.json from the master data repo (mirrors as fallback),
	/// 2. CloudFront cookie from issue.sekai.colorfulpalette.org/api/signature,
	/// 3. AppInfo from game-version.sekai.colorfulpalette.org,
	/// 4. the asset bundle manifest from the official CDN,
	/// 5. every master table SuiteMaster knows, as JSON, turned into msgpack and read by the game's own formatters.
	/// </summary>
	public static class CPLCdn
	{
		private const string PrefCookie = "CP_CDN_COOKIE";
		private const string PrefCookieUtc = "CP_CDN_COOKIE_UTC";
		private const double CookieTtlHours = 3.0;

		[Serializable]
		public class VersionInfo
		{
			public string appVersion;
			public string appHash;
			public string dataVersion;
			public string assetVersion;
			public string assetHash;
			public string systemProfile;
		}

		/// <summary>Large tables the custom profile never reads; they stay empty to keep the first sync small.</summary>
		public static readonly HashSet<string> SkipTables = new HashSet<string>
		{
			"costume3ds", "gachas", "resourceBoxes", "costume3dModels", "costume3dShopItems", "virtualLives", "bondsRewards",
			"costume3dModelDefaultHairs", "ingameCutinCharacters", "liveMissions", "characterArchiveVoices",
			"costume3dModelNotAvailablePatterns", "systemLive2ds", "mysekaiCharacterTalks", "materialExchangeSummaries",
			"gachaCeilExchangeSummaries", "eventExchangeSummaries", "mysekaiCharacterTalkTweets", "shopItems",
			"panelMissionCampaigns", "mysekaiCharacterTalkPreActions", "characterArchiveMysekaiCharacterTalkGroups",
			"mysekaiBlueprintMysekaiMaterialCosts", "materialExchanges"
		};

		public static bool IsReady { get; private set; }

		/// <summary>Master data version in memory, so a second sync does not parse again.</summary>
		public static string LoadedDataVersion { get; private set; }

		public static VersionInfo Last { get; private set; }

		public static string MasterDir(string dataVersion)
		{
			return Path.Combine(Application.persistentDataPath, "cp_master", string.IsNullOrEmpty(dataVersion) ? "local" : dataVersion);
		}

		/// <summary>Master table names: the msgpack keys of SuiteMaster's fields.</summary>
		public static List<string> MasterTables()
		{
			var names = new List<string>();
			foreach (FieldInfo f in typeof(SuiteMaster).GetFields(BindingFlags.Public | BindingFlags.Instance))
			{
				var key = f.GetCustomAttribute<MessagePack.KeyAttribute>();
				string n = key?.StringKey ?? f.Name;
				if (!string.IsNullOrEmpty(n) && f.FieldType.IsArray) names.Add(n);
			}
			return names;
		}

		private static MasterDataManager Master => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		private static AssetBundleManager Bundles => CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;

		/// <summary>What the last sync left on disk; no network.</summary>
		public static async UniTask<bool> LoadCachedAsync(Action<string> onStatus = null)
		{
			ApplicationLocalVersionData ver = EnvironmentConfig.VersionData;
			if (ver == null || string.IsNullOrEmpty(ver.DataVersion) || string.IsNullOrEmpty(ver.AssetVersion))
			{
				return false;
			}
			onStatus?.Invoke("读取本地数据…");
			try
			{
				string dir = MasterDir(ver.DataVersion);
				if (!File.Exists(Path.Combine(dir, "cards.json")))
				{
					return false;
				}
				if (LoadedDataVersion != ver.DataVersion)
				{
					SuiteMaster suite = await UniTask.RunOnThreadPool(() => ReadMasterDirectory(dir));
					Master.UpdateMasterData(suite, ver.DataVersion);
					LoadedDataVersion = ver.DataVersion;
				}
				InitBundles(localOnly: true);
				IsReady = await Bundles.LoadCachedResourceListAsync(ver.AssetVersion);
				return IsReady;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				return false;
			}
		}

		public static async UniTask<bool> SyncAsync(bool forceCookie, Action<string> onStatus, CancellationToken ct)
		{
			ApplicationLocalVersionData version = EnvironmentConfig.VersionData;
			string oldData = version.DataVersion, oldAsset = version.AssetVersion, oldHash = version.AssetHash;
			try
			{
				onStatus?.Invoke("1/5 获取版本信息…");
				(VersionInfo info, string baseUrl) = await FetchVersionInfoAsync(onStatus, ct);
				EnvironmentConfig.ClientVersionAPI = info.appVersion;
				EnvironmentConfig.ClientAppHash = info.appHash;
				if (!string.IsNullOrEmpty(info.systemProfile))
				{
					EnvironmentConfig.EnvironmentProfile = info.systemProfile;
				}
				version.DataVersion = info.dataVersion;
				version.AssetVersion = info.assetVersion;
				version.AssetHash = info.assetHash;

				onStatus?.Invoke("2/5 获取下载签名…");
				await EnsureCookieAsync(forceCookie, ct);

				onStatus?.Invoke($"3/5 获取应用信息 {info.appVersion}…");
				await FetchAppInfoAsync(info.appVersion, info.appHash, ct);

				onStatus?.Invoke($"4/5 获取资源清单 {info.assetVersion}…");
				try
				{
					await RefreshManifestAsync(ct);
				}
				catch (Exception) when (!forceCookie && !ct.IsCancellationRequested)
				{
					await EnsureCookieAsync(true, ct);
					await RefreshManifestAsync(ct);
				}

				string dir = MasterDir(info.dataVersion);
				await DownloadMasterAsync(baseUrl, dir, onStatus, ct);
				onStatus?.Invoke("5/5 解析主数据…");
				if (LoadedDataVersion != info.dataVersion)
				{
					SuiteMaster suite = await UniTask.RunOnThreadPool(() => ReadMasterDirectory(dir), cancellationToken: ct);
					Master.UpdateMasterData(suite, info.dataVersion);
					LoadedDataVersion = info.dataVersion;
				}

				ApplicationLocalVersionData.SaveToStorage(version);
				DeleteOtherVersions(dir);
				Last = info;
				IsReady = true;
				onStatus?.Invoke($"已同步  游戏 {info.appVersion}  数据 {info.dataVersion}");
				return true;
			}
			catch (Exception ex)
			{
				version.DataVersion = oldData;
				version.AssetVersion = oldAsset;
				version.AssetHash = oldHash;
				if (ex is OperationCanceledException)
				{
					onStatus?.Invoke("已取消");
				}
				else
				{
					Debug.LogException(ex);
					onStatus?.Invoke("同步失败：" + ex.Message);
				}
				return false;
			}
		}

		/// <summary>All table files in one JSON object, converted to msgpack, read with the game's formatters.</summary>
		public static SuiteMaster ReadMasterDirectory(string dir)
		{
			var sb = new StringBuilder(64 << 20);
			sb.Append('{');
			bool first = true;
			foreach (string table in MasterTables())
			{
				// Tables that are skipped or absent become empty arrays: the cache builder expects every table.
				string path = Path.Combine(dir, table + ".json");
				string body = File.Exists(path) ? File.ReadAllText(path).Trim() : "[]";
				if (body.Length == 0 || body[0] != '[')
				{
					body = "[]";
				}
				if (!first)
				{
					sb.Append(',');
				}
				first = false;
				sb.Append('"').Append(table).Append("\":").Append(body);
			}
			sb.Append('}');
			byte[] msgpack = CPLStore.JsonToMsgpack(sb.ToString());
			return CP.BinarySerializer.Deserialize<SuiteMaster>(msgpack);
		}

		private static async UniTask<(VersionInfo, string)> FetchVersionInfoAsync(Action<string> onStatus, CancellationToken ct)
		{
			string configured = EnvironmentConfig.MasterDataBaseUrl;
			var candidates = new List<string> { configured };
			string[] known = { EnvironmentConfig.DEFAULT_MASTER_DATA_BASE_URL, EnvironmentConfig.MIRROR_GHFAST_MASTER_DATA_BASE_URL, EnvironmentConfig.MIRROR_GHPROXY_MASTER_DATA_BASE_URL };
			if (known.Contains(configured))
			{
				candidates.AddRange(known.Where(k => k != configured));
			}
			Exception last = null;
			for (int i = 0; i < candidates.Count; i++)
			{
				try
				{
					if (i > 0)
					{
						onStatus?.Invoke($"1/5 换用镜像 {i}/{candidates.Count - 1}…");
					}
					string json = Encoding.UTF8.GetString(await GetBytesAsync(candidates[i] + "versions/current_version.json", ct, 12));
					VersionInfo info = JsonConvert.DeserializeObject<VersionInfo>(json);
					if (info == null || string.IsNullOrEmpty(info.appVersion) || string.IsNullOrEmpty(info.assetVersion) || string.IsNullOrEmpty(info.dataVersion))
					{
						throw new Exception("版本信息格式不对");
					}
					return (info, candidates[i]);
				}
				catch (Exception ex) when (!(ex is OperationCanceledException))
				{
					last = ex;
				}
			}
			throw last ?? new Exception("没有可用的主数据源");
		}

		private static async UniTask DownloadMasterAsync(string baseUrl, string dir, Action<string> onStatus, CancellationToken ct)
		{
			Directory.CreateDirectory(dir);
			string missingList = Path.Combine(dir, "_absent.txt");
			var absent = new HashSet<string>(File.Exists(missingList) ? File.ReadAllLines(missingList) : new string[0]);
			var todo = MasterTables().Where(t => !SkipTables.Contains(t) && !absent.Contains(t) && !File.Exists(Path.Combine(dir, t + ".json"))).ToList();
			int done = 0;
			var queue = new Queue<string>(todo);
			async UniTask Worker()
			{
				while (queue.Count > 0)
				{
					ct.ThrowIfCancellationRequested();
					string table = queue.Dequeue();
					byte[] data = null;
					for (int attempt = 1; data == null; attempt++)
					{
						try
						{
							data = await GetBytesAsync(baseUrl + "master/" + table + ".json", ct, 60);
						}
						catch (HttpStatusException e) when (e.Code == 404)
						{
							lock (absent)
							{
								absent.Add(table);
							}
							break;
						}
						catch (Exception) when (!ct.IsCancellationRequested && attempt < 3)
						{
							await UniTask.Delay(1000 * attempt, DelayType.Realtime, cancellationToken: ct);
						}
					}
					if (data != null)
					{
						string path = Path.Combine(dir, table + ".json");
						File.WriteAllBytes(path + ".tmp", data);
						File.Move(path + ".tmp", path);
					}
					done++;
					onStatus?.Invoke($"5/5 下载主数据 {done}/{todo.Count}");
				}
			}
			await UniTask.WhenAll(Worker(), Worker(), Worker(), Worker(), Worker(), Worker());
			File.WriteAllLines(missingList, absent);
		}

		private static void DeleteOtherVersions(string keep)
		{
			try
			{
				foreach (string d in Directory.GetDirectories(Path.GetDirectoryName(keep)))
				{
					if (Path.GetFileName(d) != Path.GetFileName(keep))
					{
						Directory.Delete(d, true);
					}
				}
			}
			catch (IOException ex)
			{
				Debug.LogWarning("[CPLCdn] " + ex.Message);
			}
		}

		public static async UniTask EnsureCookieAsync(bool force, CancellationToken ct)
		{
			UserAccountManager account = CP.SingletonMonoBehaviour<UserAccountManager>.Instance;
			if (!force)
			{
				string cached = PlayerPrefs.GetString(PrefCookie, string.Empty);
				if (!string.IsNullOrEmpty(cached) && long.TryParse(PlayerPrefs.GetString(PrefCookieUtc, string.Empty), out long ticks)
					&& (DateTime.UtcNow - new DateTime(ticks, DateTimeKind.Utc)).TotalHours < CookieTtlHours)
				{
					account.SignedCookieSignature = cached;
					return;
				}
			}
			using (var req = new UnityWebRequest(EnvironmentConfig.SIGNED_COOKIE_URL_BASE + "api/signature", UnityWebRequest.kHttpVerbPOST))
			{
				req.uploadHandler = new UploadHandlerRaw(Array.Empty<byte>());
				req.downloadHandler = new DownloadHandlerBuffer();
				req.SetRequestHeader("Accept", "application/octet-stream");
				req.SetRequestHeader("Content-Type", "application/octet-stream");
				req.SetRequestHeader("X-App-Version", EnvironmentConfig.ClientVersionAPI);
				req.SetRequestHeader("X-App-Hash", EnvironmentConfig.ClientAppHash);
				req.SetRequestHeader("X-OS", "android");
				req.SetRequestHeader("X-Platform", "Android");
				req.SetRequestHeader("User-Agent", "UnityPlayer/2022.3.62f2 (UnityWebRequest/1.0, libcurl/8.5.0-DEV)");
				req.timeout = 20;
				await req.SendWebRequest().ToUniTask(cancellationToken: ct);
				if (req.result != UnityWebRequest.Result.Success)
				{
					throw new Exception($"下载签名失败 {req.responseCode} {req.error}");
				}
				string setCookie = req.GetResponseHeader("Set-Cookie") ?? req.GetResponseHeader("set-cookie");
				if (string.IsNullOrEmpty(setCookie))
				{
					throw new Exception("下载签名没有返回 Cookie");
				}
				var pairs = setCookie.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim())
					.Where(s => s.StartsWith("CloudFront-", StringComparison.OrdinalIgnoreCase)).ToList();
				string cookie = pairs.Count > 0 ? string.Join("; ", pairs) : setCookie;
				account.SignedCookieSignature = cookie;
				PlayerPrefs.SetString(PrefCookie, cookie);
				PlayerPrefs.SetString(PrefCookieUtc, DateTime.UtcNow.Ticks.ToString());
				PlayerPrefs.Save();
			}
		}

		private static async UniTask FetchAppInfoAsync(string appVersion, string appHash, CancellationToken ct)
		{
			using (UnityWebRequest req = UnityWebRequest.Get(string.Format(EnvironmentConfig.VERSION_API_URL_BASE_FORMAT, appVersion, appHash)))
			{
				req.SetRequestHeader("Accept", "application/octet-stream");
				req.SetRequestHeader("X-App-Version", appVersion);
				req.SetRequestHeader("X-App-Hash", appHash);
				req.SetRequestHeader("X-OS", "android");
				req.SetRequestHeader("X-Platform", "Android");
				req.timeout = 20;
				await req.SendWebRequest().ToUniTask(cancellationToken: ct);
				if (req.result != UnityWebRequest.Result.Success)
				{
					throw new Exception($"应用信息获取失败 {req.responseCode} {req.error}");
				}
				byte[] plain = APIManager.CreateCrypt().DecryptBytes(req.downloadHandler.data);
				AppInfoResponse appInfo = CP.BinarySerializer.Deserialize<AppInfoResponse>(plain);
				if (appInfo == null || string.IsNullOrEmpty(appInfo.assetbundleHostHash))
				{
					throw new Exception("应用信息解析失败");
				}
				EnvironmentConfig.SetAppInfo(appInfo);
			}
		}

		private static void InitBundles(bool localOnly)
		{
			AssetBundleMetaManager meta = CP.SingletonMonoBehaviour<AssetBundleMetaManager>.Instance;
			meta.Initialize();
			meta.SetAssetBundleMeta();
			if (localOnly)
			{
				Bundles.InitializeForLocalCache();
			}
			else
			{
				Bundles.Initialize();
			}
		}

		private static async UniTask RefreshManifestAsync(CancellationToken ct)
		{
			InitBundles(localOnly: false);
			bool finished = false, ok = false;
			string error = string.Empty;
			Bundles.DownloadResourceList(r =>
			{
				finished = true;
				ok = r != null && r.HttpStatus == CP.HttpResult.Status.Success;
				if (!ok)
				{
					error = r != null ? $"HTTP {r.StatusCode} ({r.HttpStatus})" : "没有结果";
				}
			});
			await UniTask.WaitUntil(() => finished, PlayerLoopTiming.Update, ct);
			if (!ok)
			{
				throw new Exception("资源清单下载失败：" + error);
			}
		}

		/// <summary>Names from the list that still have to be downloaded.</summary>
		public static List<string> GetMissingBundles(List<string> bundleNames)
		{
			var abm = CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance;
			var wanted = bundleNames.Where(b => !string.IsNullOrEmpty(b)).Distinct().ToList();
			var unknown = wanted.Where(b => !abm.ExistsBundleFile(b)).ToList();
			if (unknown.Count > 0)
			{
				Debug.LogWarning($"[CPLCdn] not in the manifest: {string.Join(", ", unknown)}");
			}
			// Dependencies count too: they are what the models actually load their materials from.
			var all = new HashSet<string>(wanted.Where(abm.ExistsBundleFile));
			foreach (string name in all.ToList())
			{
				foreach (string dependency in abm.GetDependencies(name) ?? Array.Empty<string>()) all.Add(dependency);
			}
			foreach (string name in all) abm.ForgetMissingBundle(name);
			return all.Where(b => abm.ExistsBundleFile(b) && abm.CheckNeedsDownload(b)).ToList();
		}

		public static async UniTask DownloadBundlesAsync(List<string> needed, Action<string, float> onProgress, CancellationToken ct)
		{
			if (needed.Count == 0) return;
			const int maxFailuresInARow = 6;
			var abm = CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance;
			bool done = false;
			int failures = 0, lastCompleted = 0;
			string error = null;

			async UniTaskVoid HandleError(global::Sekai.AssetBundleManager.DownloadInfo info)
			{
				if (info.CompletedNumber > lastCompleted)
				{
					lastCompleted = info.CompletedNumber;
					failures = 0;
				}
				failures++;
				int code = info.HttpResult != null ? info.HttpResult.StatusCode : 0;
				error = code > 0 ? $"HTTP {code}" : info.ResultCode.ToString();
				if (ct.IsCancellationRequested || failures > maxFailuresInARow)
				{
					info.ErrorAction = global::Sekai.AssetBundleManager.DownloadErrorAction.Cancel;
					return;
				}
				try
				{
					onProgress?.Invoke($"{error}，第 {failures} 次重试…", info.AllProgress);
					if (code == 403)
					{
						await EnsureCookieAsync(true, ct);
						abm.RefreshSignedCookie();
					}
					await UniTask.Delay(Math.Min(8000, 500 * failures * failures), DelayType.Realtime, cancellationToken: ct);
					info.ErrorAction = global::Sekai.AssetBundleManager.DownloadErrorAction.Retry;
				}
				catch (OperationCanceledException)
				{
					info.ErrorAction = global::Sekai.AssetBundleManager.DownloadErrorAction.Cancel;
				}
				catch (Exception ex)
				{
					Debug.LogException(ex);
					info.ErrorAction = global::Sekai.AssetBundleManager.DownloadErrorAction.Retry;
				}
			}

			abm.StartBundleListDownload(
				needed,
				info =>
				{
					if (ct.IsCancellationRequested)
					{
						// Finishes the files in flight, so nothing half-written is left behind.
						info.ErrorAction = global::Sekai.AssetBundleManager.DownloadErrorAction.Cancel;
						onProgress?.Invoke("正在取消…", info.AllProgress);
						return;
					}
					double total = info.TotalFileSize / (1024.0 * 1024.0);
					onProgress?.Invoke($"下载 {info.CompletedNumber}/{info.FileNumber}（{total * info.AllProgress:F0}/{total:F0} MB）", Mathf.Clamp01(info.AllProgress));
				},
				info => done = true,
				info => HandleError(info).Forget(),
				parallelDLSize: 4);

			await UniTask.WaitUntil(() => done);
			ct.ThrowIfCancellationRequested();
			int left = needed.Count(abm.CheckNeedsDownload);
			if (left > 0)
			{
				throw new Exception($"还有 {left} 个文件没下载完（{error ?? "未知错误"}），再点一次会接着下");
			}
		}

		/// <summary>Files of the given bundles and their dependencies that are on disk.</summary>
		public static List<string> GetStoragePaths(List<string> bundleNames)
		{
			var abm = CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance;
			var all = new HashSet<string>(bundleNames.Where(b => !string.IsNullOrEmpty(b) && abm.ExistsBundleFile(b)));
			foreach (string name in all.ToList())
			{
				foreach (string dependency in abm.GetDependencies(name) ?? Array.Empty<string>()) all.Add(dependency);
			}
			return all.Select(abm.GetDownloadedBundlePath).Where(p => p != null).Distinct().ToList();
		}

		public class HttpStatusException : Exception
		{
			public long Code { get; }

			public HttpStatusException(long code, string message) : base(message)
			{
				Code = code;
			}
		}

		public static async UniTask<byte[]> GetBytesAsync(string url, CancellationToken ct, int timeoutSec)
		{
			using (UnityWebRequest req = UnityWebRequest.Get(url))
			{
				req.timeout = timeoutSec;
				try
				{
					await req.SendWebRequest().ToUniTask(cancellationToken: ct);
				}
				catch (UnityWebRequestException)
				{
				}
				if (req.result != UnityWebRequest.Result.Success)
				{
					throw new HttpStatusException(req.responseCode, $"{new Uri(url).Host} 返回 {req.responseCode} {req.error}");
				}
				return req.downloadHandler.data;
			}
		}
	}
}
