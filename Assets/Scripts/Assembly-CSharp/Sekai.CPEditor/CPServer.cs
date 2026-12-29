using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using ReSekai;
using Sekai.CustomProfile;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

namespace Sekai.CPEditor
{
	public enum CPServerKind
	{
		Jp,
		Cn
	}

	/// <summary>
	/// The game server the cards are made for. The CN client has the same card layout as the JP one, but other font files
	/// under the same names (so text art made with the JP fonts falls apart there), 3 fonts instead of 10 and fewer items.
	/// In CN mode the editor uses the CN fonts and the CN lists, so a card looks here as it will in that game.
	/// Each card remembers which server it was made for (<see cref="Of"/>).
	/// </summary>
	public static class CPServer
	{
		public static readonly string[] Names = { "日服", "国服" };

		private const string Pref = "SERVER";

		/// <summary>The CN client's font bundle. The path names the asset version that has it; the CDN keeps old versions.</summary>
		private const string FontPath = "-mkcncdn-tos.dailygn.com/obj/sf-game-lf/gdl_app_5236/AssetBundle/6.4.0/Release/cn_online/android6/custom_profile/font";
		private static readonly string[] FontUrls = { "https://lf3" + FontPath, "https://lf6" + FontPath, "https://lf9" + FontPath };

		/// <summary>Master tables of the items a card can hold, with the name the game has for each.</summary>
		private static readonly (string table, ResourceType type)[] ResourceTables =
		{
			("customProfilePlayerInfoResources", ResourceType.player_info),
			("customProfileGeneralBackgroundResources", ResourceType.general_background),
			("customProfileStoryBackgroundResources", ResourceType.story_background),
			("customProfileCollectionResources", ResourceType.collection),
			("customProfileMemberStandingPictureResources", ResourceType.member_standing_picture),
			("customProfileEtcResources", ResourceType.etc),
			("customProfileShapeResources", ResourceType.shape)
		};
		private static readonly string[] IdTables = { "customProfileTextFonts", "stamps", "cards", "honors" };

		private static int current = -1;
		private static HashSet<string> cnCards;
		private static AssetBundle cnFonts;
		private static JObject catalog;
		private static readonly Dictionary<string, HashSet<int>> ids = new Dictionary<string, HashSet<int>>();
		private static Dictionary<ResourceType, List<MasterResource>> jpResources, cnResources;
		/// <summary>The CN ids of the picture a JP id stands for.</summary>
		private static readonly Dictionary<(ResourceType, int), List<int>> cnIds = new Dictionary<(ResourceType, int), List<int>>();
		private static Dictionary<int, MasterFont> jpFonts, cnFontList;

		/// <summary>Not in the browser: the CN file host does not let pages read its files.</summary>
		public static bool Available => !ReSekaiWeb.Active;

		public static CPServerKind Current
		{
			get
			{
				if (current < 0) current = Available && PlayerPrefs.GetInt(Pref, 0) == (int)CPServerKind.Cn ? 1 : 0;
				return (CPServerKind)current;
			}
			set
			{
				current = (int)value;
				PlayerPrefs.SetInt(Pref, current);
				PlayerPrefs.Save();
			}
		}

		public static bool IsCn => Current == CPServerKind.Cn;

		public static string Name(CPServerKind kind) => Names[(int)kind];

		// ------------------------------------------------------------------ which server a card is for

		private static string TagFile => Path.Combine(CPStore.RootDir, "cn_cards.json");

		private static HashSet<string> CnCards
		{
			get
			{
				if (cnCards != null) return cnCards;
				cnCards = new HashSet<string>();
				try
				{
					if (File.Exists(TagFile)) cnCards.UnionWith(JArray.Parse(File.ReadAllText(TagFile)).Select(x => (string)x));
				}
				catch (Exception ex)
				{
					Debug.LogWarning("[CPServer] " + TagFile + ": " + ex.Message);
				}
				return cnCards;
			}
		}

		/// <summary>Cards from before there was a choice are JP cards.</summary>
		public static CPServerKind Of(int profileId, int cardId) => CnCards.Contains(profileId + "/" + cardId) ? CPServerKind.Cn : CPServerKind.Jp;

		public static void SetOf(int profileId, int cardId, CPServerKind kind)
		{
			string key = profileId + "/" + cardId;
			if (kind == CPServerKind.Cn ? !CnCards.Add(key) : !CnCards.Remove(key)) return;
			Directory.CreateDirectory(CPStore.RootDir);
			File.WriteAllText(TagFile, new JArray(CnCards.Cast<object>().ToArray()).ToString(Newtonsoft.Json.Formatting.None));
		}

		// ------------------------------------------------------------------ CN files

		private static string Folder => Path.Combine(ReSekaiPaths.AppData, "cn");

		private static string FontFile => Path.Combine(Folder, "custom_profile_font.ab");

		private static string CatalogFile => Path.Combine(Folder, "catalog.json");

		public static bool CnReady => cnFonts != null && catalog != null;

		/// <summary>Downloads what CN mode needs (about 70 MB of fonts the first time; the lists once a day) and loads it.</summary>
		public static async UniTask PrepareCnAsync(Action<string> onStatus, Action<float> onProgress, CancellationToken ct)
		{
			Directory.CreateDirectory(Folder);
			if (!File.Exists(FontFile)) await DownloadFontsAsync(onStatus, onProgress, ct);
			if (cnFonts == null)
			{
				cnFonts = AssetBundle.LoadFromFile(FontFile);
				if (cnFonts == null || cnFonts.LoadAsset<TMP_FontAsset>("FOT-RodinNTLGPro-DB") == null)
				{
					if (cnFonts != null) cnFonts.Unload(true);
					cnFonts = null;
					ReSekaiCache.TryDelete(FontFile);
					throw new Exception("无法打开国服字体，再次选择将重新下载");
				}
			}
			bool have = File.Exists(CatalogFile);
			if (!have || DateTime.UtcNow - File.GetLastWriteTimeUtc(CatalogFile) > TimeSpan.FromDays(1))
			{
				try
				{
					await DownloadCatalogAsync(onStatus, onProgress, ct);
				}
				catch (Exception ex) when (have && !(ex is OperationCanceledException))
				{
					// Yesterday's lists will do.
					Debug.LogWarning("[CPServer] lists: " + ex.Message);
				}
			}
			if (catalog == null)
			{
				catalog = JObject.Parse(File.ReadAllText(CatalogFile));
				ids.Clear();
				jpResources = null;
				jpFonts = null;
			}
		}

		private static async UniTask DownloadFontsAsync(Action<string> onStatus, Action<float> onProgress, CancellationToken ct)
		{
			string temp = FontFile + ".part";
			string error = null;
			foreach (string url in FontUrls)
			{
				using (var req = new UnityWebRequest(url, UnityWebRequest.kHttpVerbGET, new DownloadHandlerFile(temp) { removeFileOnAbort = true }, null))
				{
					try
					{
						await req.SendWebRequest().ToUniTask(Progress.Create<float>(p =>
						{
							onStatus?.Invoke($"下载国服字体（{req.downloadedBytes / 1048576.0:F0}/66 MB）");
							onProgress?.Invoke(p);
						}), cancellationToken: ct);
					}
					catch (UnityWebRequestException)
					{
					}
					error = req.result == UnityWebRequest.Result.Success ? null : $"{req.responseCode} {req.error}";
				}
				if (error == null) break;
			}
			if (error != null)
			{
				ReSekaiCache.TryDelete(temp);
				throw new Exception("国服字体下载失败：" + error);
			}
			onStatus?.Invoke("处理国服字体");
			try
			{
				string target = FontFile;
				await UniTask.RunOnThreadPool(() =>
				{
					byte[] bundle = CPCnBundle.Convert(File.ReadAllBytes(temp));
					ReSekaiCache.WriteAllBytes(target, bundle, replace: true);
				});
			}
			finally
			{
				ReSekaiCache.TryDelete(temp);
			}
		}

		private static async UniTask DownloadCatalogAsync(Action<string> onStatus, Action<float> onProgress, CancellationToken ct)
		{
			var result = new JObject();
			// The CN data is kept beside the JP data in all of its places; the one set in the settings first.
			string[] urls = EnvironmentConfig.MasterDataSourceUrls.OrderBy(x => x != EnvironmentConfig.MasterDataBaseUrl)
				.Select(x => x.Replace("moe/jp/", "moe/cn/").Replace("masterdata-jp/", "masterdata-cn/") + "master/").ToArray();
			int done = 0, total = ResourceTables.Length + IdTables.Length, source = 0;
			foreach (string table in ResourceTables.Select(x => x.table).Concat(IdTables))
			{
				onStatus?.Invoke($"下载国服素材列表 {++done}/{total}");
				onProgress?.Invoke(done / (float)total);
				byte[] json = null;
				while (json == null)
				{
					try
					{
						json = await ReSekaiSync.GetBytesAsync(urls[source] + table + ".json", ct, 60);
					}
					catch (Exception ex) when (source + 1 < urls.Length && !ct.IsCancellationRequested)
					{
						Debug.LogWarning("[CPServer] " + urls[source] + table + ": " + ex.Message);
						source++;
					}
				}
				bool idsOnly = IdTables.Contains(table);
				result[table] = await UniTask.RunOnThreadPool(() => new JArray(JArray.Parse(System.Text.Encoding.UTF8.GetString(json)).Select(x => idsOnly
					? x["id"]
					: new JArray(x["id"], x["resourceLoadVal"], x["fileName"]))), cancellationToken: ct);
			}
			ReSekaiCache.WriteAllBytes(CatalogFile, System.Text.Encoding.UTF8.GetBytes(result.ToString(Newtonsoft.Json.Formatting.None)), replace: true);
			catalog = null;
		}

		// ------------------------------------------------------------------ what the card screens see

		/// <summary>A card font as the game of the current server has it.</summary>
		public static TMP_FontAsset LoadFont(string fontName) => LoadFont(Current, fontName);

		internal static TMP_FontAsset LoadFont(CPServerKind kind, string fontName)
		{
			return kind == CPServerKind.Cn && cnFonts != null
				? cnFonts.LoadAsset<TMP_FontAsset>(fontName)
				: SingletonMonoBehaviour<AssetManager>.Instance.LoadAssetBundle<TMP_FontAsset>("custom_profile/font", fontName);
		}

		/// <summary>The fonts of the current server out of the (JP) master data's.</summary>
		public static Dictionary<int, MasterFont> Fonts(Dictionary<int, MasterFont> all)
		{
			if (!IsCn || catalog == null || all == null) return all;
			if (jpFonts != all)
			{
				HashSet<int> have = Ids("customProfileTextFonts");
				cnFontList = all.Where(x => have.Contains(x.Key)).ToDictionary(x => x.Key, x => x.Value);
				jpFonts = all;
			}
			return cnFontList;
		}

		/// <summary>
		/// The items of the current server: in CN mode the CN list, by its own ids (some stand for another picture than in
		/// JP), each as the JP row of the same picture. Pictures JP has not got are left out: there is nothing to show.
		/// </summary>
		public static Dictionary<ResourceType, List<MasterResource>> Resources(Dictionary<ResourceType, List<MasterResource>> all)
		{
			if (!IsCn || catalog == null || all == null) return all;
			BuildCnResources(all);
			return cnResources;
		}

		private static void BuildCnResources(Dictionary<ResourceType, List<MasterResource>> all)
		{
			if (jpResources == all) return;
			cnResources = new Dictionary<ResourceType, List<MasterResource>>(all);
			cnIds.Clear();
			foreach ((string table, ResourceType type) in ResourceTables)
			{
				if (!all.TryGetValue(type, out List<MasterResource> jp)) continue;
				var byPicture = jp.GroupBy(x => Picture(x.resourceLoadVal, x.fileName)).ToDictionary(g => g.Key, g => g.ToList());
				var list = new List<MasterResource>();
				foreach (JToken row in catalog[table])
				{
					int id = (int)row[0];
					if (!byPicture.TryGetValue(Picture((string)row[1], (string)row[2]), out List<MasterResource> same)) continue;
					MasterResource r = same.Find(x => x.id == id) ?? same[0];
					if (!cnIds.TryGetValue((type, r.id), out List<int> cn)) cnIds[(type, r.id)] = cn = new List<int>();
					cn.Add(id);
					list.Add(r.id == id ? r : new MasterResource
					{
						customProfileResourceType = r.customProfileResourceType, id = id, seq = r.seq, name = r.name, resourceLoadType = r.resourceLoadType,
						resourceLoadVal = r.resourceLoadVal, fileName = r.fileName, characterId = r.characterId, groupId = r.groupId, tag = r.tag,
						customProfileResourceCollectionType = r.customProfileResourceCollectionType, pronunciation = r.pronunciation
					});
				}
				cnResources[type] = list;
			}
			jpResources = all;
		}

		/// <summary>
		/// The account's items under the current server's ids: in CN mode, what the CN list has of the pictures the account
		/// has. Every other use of the account's items is by the ids a card holds, so both must be the same server's.
		/// </summary>
		public static List<UserCustomProfileResource> Owned(List<UserCustomProfileResource> owned)
		{
			Dictionary<ResourceType, List<MasterResource>> all = SingletonMonoBehaviour<MasterDataManager>.Instance.AllCustomProfileResources;
			if (!IsCn || catalog == null || all == null) return owned;
			BuildCnResources(all);
			var result = new List<UserCustomProfileResource>();
			foreach (UserCustomProfileResource x in owned)
			{
				if (!cnIds.TryGetValue((x.ResourceType, x.customProfileResourceId), out List<int> cn)) continue;
				foreach (int id in cn) result.Add(new UserCustomProfileResource(x) { customProfileResourceId = id });
			}
			return result;
		}

		/// <summary>The same picture has the same files on both servers, but for one set the CN client renamed.</summary>
		private static string Picture(string folder, string file) => (folder + "|" + file).Replace("/resonance-beats|lon_vbs_", "/resonancebeats|resonancebeats_");

		/// <summary>The icon kinds JP added in 7.x, which CN has not got.</summary>
		public static List<T> Icons<T>(List<T> all) => IsCn ? new List<T>() : all;

		/// <summary>For the pickers: the current server has this stamp, card or honor ("stamps", "cards", "honors").</summary>
		public static bool Has(string table, int id) => !IsCn || CnHas(table, id);

		internal static bool CnHas(string table, int id) => catalog == null || Ids(table).Contains(id);

		private static HashSet<int> Ids(string table)
		{
			if (!ids.TryGetValue(table, out HashSet<int> set))
			{
				ids[table] = set = new HashSet<int>(catalog[table].Select(x => (int)x));
			}
			return set;
		}

		/// <summary>The other server's id of the same picture, or null.</summary>
		internal static int? MapResource(ResourceType type, int id, CPServerKind to)
		{
			Dictionary<ResourceType, List<MasterResource>> all = SingletonMonoBehaviour<MasterDataManager>.Instance.AllCustomProfileResources;
			if (catalog == null || all == null) return id;
			BuildCnResources(all);
			if (!(to == CPServerKind.Cn ? all : cnResources).TryGetValue(type, out List<MasterResource> from)
				|| !(to == CPServerKind.Cn ? cnResources : all).TryGetValue(type, out List<MasterResource> into)) return id;
			MasterResource r = from.Find(x => x.id == id);
			if (r == null) return null;
			bool Same(MasterResource x) => x.resourceLoadVal == r.resourceLoadVal && x.fileName == r.fileName;
			MasterResource found = into.Find(x => x.id == id && Same(x)) ?? into.Find(Same);
			return found?.id;
		}
	}

	/// <summary>
	/// The CN font bundle made loadable here. It has the same internal file name as the JP one, and Unity refuses to have
	/// two bundles with the same file open, so that name is changed; then the changes every bundle needs on this platform.
	/// </summary>
	internal static class CPCnBundle
	{
		public static byte[] Convert(byte[] file)
		{
			byte[] bundle = Rename(Decrypt(file));
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
			bundle = ReSekaiBundlePatcher.PatchUnityFsBundle(bundle, 19);
#elif UNITY_STANDALONE_LINUX && !UNITY_EDITOR
			bundle = ReSekaiBundlePatcher.PatchUnityFsBundle(bundle, 24);
#elif UNITY_STANDALONE_OSX && !UNITY_EDITOR
			bundle = ReSekaiBundlePatcher.PatchUnityFsBundle(bundle, 2);
#endif
			return bundle;
		}

		private static bool IsUnityFs(byte[] b, int at) => b.Length > at + 7 && b[at] == 'U' && b[at + 1] == 'n' && b[at + 2] == 'i' && b[at + 3] == 't' && b[at + 4] == 'y' && b[at + 5] == 'F' && b[at + 6] == 'S';

		/// <summary>The game's files: a 4-byte head, then the bundle with part of its first 128 bytes inverted.</summary>
		private static byte[] Decrypt(byte[] file)
		{
			if (IsUnityFs(file, 0)) return file;
			var b = new byte[Math.Max(0, file.Length - 4)];
			Buffer.BlockCopy(file, Math.Min(4, file.Length), b, 0, b.Length);
			if (!IsUnityFs(b, 0))
			{
				for (int i = 0; i < Math.Min(128, b.Length); i++)
				{
					if ((i & 7) < 5) b[i] = (byte)~b[i];
				}
			}
			if (!IsUnityFs(b, 0)) throw new Exception("下载的文件不是字体文件");
			return b;
		}

		private static byte[] Rename(byte[] b)
		{
			int p = 0;
			SkipString(b, ref p);
			uint format = U32(b, ref p);
			SkipString(b, ref p);
			SkipString(b, ref p);
			int sizeAt = p;
			p += 8;
			int packed = (int)U32(b, ref p), size = (int)U32(b, ref p);
			uint flags = U32(b, ref p);
			if (format >= 7) p = (p + 15) & ~15;
			uint method = flags & 0x3F;
			if ((flags & 0x80) != 0 || method == 1) throw new Exception("国服字体的文件格式已变更");
			int data = p + packed;
			if ((flags & 0x200) != 0) data = (data + 15) & ~15;
			byte[] info;
			if (method == 0)
			{
				info = new byte[packed];
				Buffer.BlockCopy(b, p, info, 0, packed);
			}
			else
			{
				info = ReSekaiBundlePatcher.Lz4Decompress(b, p, packed, size);
			}
			int renamed = 0;
			for (int i = 0; i + 6 < info.Length; i++)
			{
				if (info[i] != 'C' || info[i + 1] != 'A' || info[i + 2] != 'B' || info[i + 3] != '-') continue;
				info[i + 4] = (byte)'c';
				info[i + 5] = (byte)'n';
				renamed++;
			}
			if (renamed == 0) throw new Exception("国服字体的文件格式已变更");

			var o = new MemoryStream(b.Length + size);
			o.Write(b, 0, sizeAt + 8);
			W32(o, (uint)info.Length);
			W32(o, (uint)info.Length);
			W32(o, flags & ~0x3Fu);
			if (format >= 7) Pad(o);
			o.Write(info, 0, info.Length);
			if ((flags & 0x200) != 0) Pad(o);
			o.Write(b, data, b.Length - data);
			byte[] result = o.ToArray();
			long total = result.Length;
			for (int i = 7; i >= 0; i--, total >>= 8) result[sizeAt + i] = (byte)total;
			return result;
		}

		private static void SkipString(byte[] b, ref int p)
		{
			while (b[p++] != 0)
			{
			}
		}

		private static uint U32(byte[] b, ref int p)
		{
			uint v = (uint)(b[p] << 24 | b[p + 1] << 16 | b[p + 2] << 8 | b[p + 3]);
			p += 4;
			return v;
		}

		private static void W32(Stream s, uint v)
		{
			for (int i = 24; i >= 0; i -= 8) s.WriteByte((byte)(v >> i));
		}

		private static void Pad(Stream s)
		{
			while ((s.Position & 15) != 0) s.WriteByte(0);
		}
	}
}
