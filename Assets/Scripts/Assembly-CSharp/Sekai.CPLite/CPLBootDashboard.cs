using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.CPLite
{
	/// <summary>
	/// Start panel (Title.unity): sync master data and the manifest, set up the account
	/// (everything maxed, or a captured suite/user), then open the custom profile screens in OutGame.
	/// </summary>
	public class CPLBootDashboard : MonoBehaviour
	{
		private const string PrefOptions = "CP_MOCK_OPTIONS";
		private const string PrefMockDataVersion = "CP_MOCK_DATA_VERSION";
		private const string MockSource = "全满模拟";

		/// <summary>Bundles loaded synchronously by the custom profile screens; fetched before entering.</summary>
		private static readonly string[] PreloadPrefixes =
		{
			"font/", "ui/", "custom_profile/font", "custom_profile/template", "custom_profile/material", "custom_profile/shape",
			"custom_profile/user_interface_icon", "custom_profile/character_icon", "custom_profile/other/", "character/character_select"
		};

		/// <summary>Another player's profile to show after entering, read by OutGameController.</summary>
		public static GetAnotherProfileResponse PendingAnotherProfile { get; set; }

		private static bool started;

		private CPLMock.Options options = new CPLMock.Options();
		private string nameInput = string.Empty;
		private string wordInput = string.Empty;
		private string rankInput = string.Empty;
		private readonly string[] honorInputs = { string.Empty, string.Empty, string.Empty };
		private readonly string[] deckInputs = { string.Empty, string.Empty, string.Empty, string.Empty, string.Empty };
		private readonly List<string> importFiles = new List<string>();

		private string status = string.Empty;
		private float progress;
		private bool busy;
		private bool ready;
		private bool online;
		private bool showSettings;
		private bool confirmQuit;
		private bool confirmClear;
		private string masterUrlInput = string.Empty;
		private string elementsInput = string.Empty;
		private string textInput = string.Empty;
		private Vector2 formScroll;
		private Vector2 filesScroll;
		private Vector2 settingsScroll;
		private CancellationTokenSource cts;

		private static MasterDataManager Master => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		private void Start()
		{
			Screen.sleepTimeout = SleepTimeout.NeverSleep;
			masterUrlInput = EnvironmentConfig.MasterDataBaseUrl;
			int elements = CPLLimits.ElementsOverride;
			elementsInput = elements > 0 ? elements.ToString() : string.Empty;
			int text = CPLLimits.TextOverride;
			textInput = text >= 0 ? text.ToString() : string.Empty;
			LoadOptions();
			RefreshFiles();
			if (started && CPLCdn.IsReady && CPLStore.Suite != null)
			{
				// Back from OutGame: everything is still loaded.
				ready = true;
				online = !string.IsNullOrEmpty(EnvironmentConfig.AssetBundleUrlBase);
				LoadFormFromSuite();
				status = "就绪";
				return;
			}
			started = true;
			StartupAsync().Forget();
		}

		private void OnDestroy()
		{
			cts?.Cancel();
			cts?.Dispose();
			cts = null;
		}

		private void Update()
		{
			if (!Input.GetKeyDown(KeyCode.Escape))
			{
				return;
			}
			if (confirmClear)
			{
				confirmClear = false;
			}
			else if (confirmQuit)
			{
				confirmQuit = false;
			}
			else if (showSettings)
			{
				showSettings = false;
			}
			else if (busy)
			{
				cts?.Cancel();
			}
			else
			{
				confirmQuit = true;
			}
		}

		// ------------------------------------------------------------------ work

		private void SetStatus(string text)
		{
			status = text;
		}

		private string loggedStatus;

		private void LateUpdate()
		{
			// The status line also goes to Player.log, for checking a run from outside.
			if (status != loggedStatus)
			{
				loggedStatus = status;
				Debug.Log("[SekaiCP] " + status);
			}
		}

		private async UniTask RunBusy(Func<CancellationToken, UniTask> job)
		{
			if (busy)
			{
				return;
			}
			busy = true;
			progress = 0f;
			cts?.Dispose();
			cts = new CancellationTokenSource();
			try
			{
				await job(cts.Token);
			}
			catch (OperationCanceledException)
			{
				status = "已取消";
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				status = "出错：" + ex.Message;
			}
			finally
			{
				busy = false;
				progress = 0f;
			}
		}

		private async UniTaskVoid StartupAsync()
		{
			await RunBusy(async ct =>
			{
				await SyncCore(false, ct);
			});
		}

		private async UniTaskVoid SyncAsync(bool forceCookie)
		{
			await RunBusy(async ct =>
			{
				EnvironmentConfig.MasterDataBaseUrl = masterUrlInput;
				await SyncCore(forceCookie, ct);
			});
		}

		private async UniTask SyncCore(bool forceCookie, CancellationToken ct)
		{
			ready = false;
			online = await CPLCdn.SyncAsync(forceCookie, SetStatus, ct);
			if (!online)
			{
				ct.ThrowIfCancellationRequested();
				string why = status;
				if (!await CPLCdn.LoadCachedAsync(SetStatus))
				{
					status = why + "（第一次使用需要联网）";
					return;
				}
				status = "离线：只能显示已下载的资源。" + why;
			}
			// What TitleController did after loading master data: UI texts come from the wordings table.
			WordingManager.Init();
			WordingManager.AddMasterWording();
			PrepareAccount();
			if (online)
			{
				await PreloadAsync(ct);
				status = $"就绪  数据 {EnvironmentConfig.VersionData.DataVersion}  账号：{CPLStore.SourceLabel}";
			}
			ready = true;
		}

		private async UniTask PreloadAsync(CancellationToken ct)
		{
			AssetBundleManager bundles = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			List<string> names = bundles.GetServerBundleNamesStartingWith(PreloadPrefixes);
			List<string> missing = CPLCdn.GetMissingBundles(names);
			if (missing.Count > 0)
			{
				await CPLCdn.DownloadBundlesAsync(missing, (text, p) =>
				{
					status = "下载基础资源 " + text;
					progress = p * 0.8f;
				}, ct);
			}
			await CPLBundlePatcher.PrepareAsync(CPLCdn.GetStoragePaths(names), (done, total) =>
			{
				status = $"转换贴图 {done}/{total}（每个文件只做一次）";
				progress = 0.8f + 0.2f * done / Mathf.Max(1, total);
			}, ct);
		}

		/// <summary>The saved account, or a maxed one. A maxed account follows new master data by itself.</summary>
		private void PrepareAccount()
		{
			string dataVersion = EnvironmentConfig.VersionData.DataVersion;
			bool loaded = CPLStore.LoadSaved();
			if (!loaded || (CPLStore.SourceLabel == MockSource && PlayerPrefs.GetString(PrefMockDataVersion, string.Empty) != dataVersion))
			{
				Regenerate();
			}
			LoadFormFromSuite();
		}

		private void Regenerate()
		{
			SuiteUser old = CPLStore.Suite;
			SuiteUser s = CPLMock.Build(ReadForm());
			if (old != null)
			{
				s.userCustomProfiles = old.userCustomProfiles;
				s.userCustomProfileCards = old.userCustomProfileCards;
				if (old.userGamedata != null)
				{
					s.userGamedata.customProfileId = old.userGamedata.customProfileId;
				}
			}
			CPLStore.Use(s);
			CPLStore.SourceLabel = MockSource;
			PlayerPrefs.SetString(PrefMockDataVersion, EnvironmentConfig.VersionData.DataVersion ?? string.Empty);
			PlayerPrefs.Save();
		}

		private void ApplyForm()
		{
			CPLMock.ApplyOptions(CPLStore.Suite, ReadForm());
			CPLStore.Use(CPLStore.Suite);
			LoadFormFromSuite();
			status = "已应用";
		}

		private void Enter()
		{
			if (!ready || busy)
			{
				return;
			}
			CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.OutGame);
		}

		// ------------------------------------------------------------------ form

		private void LoadOptions()
		{
			try
			{
				string json = PlayerPrefs.GetString(PrefOptions, string.Empty);
				if (!string.IsNullOrEmpty(json))
				{
					options = JsonUtility.FromJson<CPLMock.Options>(json) ?? new CPLMock.Options();
				}
			}
			catch (Exception)
			{
				options = new CPLMock.Options();
			}
			options.DeckCardIds = options.DeckCardIds ?? new List<int>();
			options.HonorIds = options.HonorIds ?? new List<int>();
		}

		private CPLMock.Options ReadForm()
		{
			options.Name = nameInput.Length > 0 ? nameInput : options.Name;
			options.Word = wordInput;
			options.Rank = int.TryParse(rankInput, out int rank) && rank > 0 ? rank : options.Rank;
			options.HonorIds = honorInputs.Select(Parse).Where(x => x > 0).ToList();
			options.DeckCardIds = deckInputs.Select(Parse).Where(x => x > 0).ToList();
			PlayerPrefs.SetString(PrefOptions, JsonUtility.ToJson(options));
			PlayerPrefs.Save();
			return options;
		}

		private void LoadFormFromSuite()
		{
			SuiteUser s = CPLStore.Suite;
			if (s == null)
			{
				return;
			}
			nameInput = s.userGamedata?.name ?? string.Empty;
			wordInput = s.userProfile?.word ?? string.Empty;
			rankInput = (s.userGamedata?.rank ?? 1).ToString();
			UserProfileHonor[] shown = (s.userProfileHonors ?? new UserProfileHonor[0]).OrderBy(h => h.seq).ToArray();
			for (int i = 0; i < 3; i++)
			{
				honorInputs[i] = i < shown.Length && shown[i].honorId > 0 ? shown[i].honorId.ToString() : string.Empty;
			}
			List<int> deck = CPLMock.CurrentDeck(s);
			for (int i = 0; i < 5; i++)
			{
				deckInputs[i] = i < deck.Count ? deck[i].ToString() : string.Empty;
			}
		}

		private static int Parse(string text)
		{
			return int.TryParse((text ?? string.Empty).Trim(), out int v) ? v : 0;
		}

		private static string HonorName(string idText)
		{
			int id = Parse(idText);
			if (id <= 0 || !Master.GetMasterHonorMap().TryGetValue(id, out MasterHonor h))
			{
				return id > 0 ? "（没有这个称号）" : "（自动）";
			}
			return h.name;
		}

		private static string CardName(string idText)
		{
			int id = Parse(idText);
			if (id <= 0 || !Master.GetMasterCardMap().TryGetValue(id, out MasterCard c))
			{
				return id > 0 ? "（没有这张卡）" : "（自动：最强）";
			}
			Master.GetMasterGameCharacterMap().TryGetValue(c.characterId, out MasterGameCharacter chara);
			string who = chara != null ? chara.firstName + chara.givenName : $"角色 {c.characterId}";
			return $"{who}  {c.prefix}";
		}

		// ------------------------------------------------------------------ files

		private void RefreshFiles()
		{
			importFiles.Clear();
			try
			{
				Directory.CreateDirectory(CPLStore.ImportDir);
				importFiles.AddRange(Directory.GetFiles(CPLStore.ImportDir).Where(f => !f.EndsWith(".meta", StringComparison.OrdinalIgnoreCase)).OrderBy(f => f));
			}
			catch (Exception ex)
			{
				status = "读不了导入文件夹：" + ex.Message;
			}
		}

		private void ImportAccount(string path)
		{
			try
			{
				status = CPLStore.Import(path);
				LoadFormFromSuite();
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				status = "导入失败：" + ex.Message;
			}
		}

		private void ViewAnother(string path)
		{
			try
			{
				PendingAnotherProfile = CPLStore.ReadAnotherProfile(path);
				Enter();
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				status = "打开失败：" + ex.Message;
			}
		}

		private static void OpenFolder(string dir)
		{
			Directory.CreateDirectory(dir);
			Application.OpenURL("file:///" + dir.Replace('\\', '/'));
		}

		private void ClearDownloads()
		{
			confirmClear = false;
			try
			{
				CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ClearCache();
				CPLBundlePatcher.ClearPatched();
				status = "已删除全部下载的资源";
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				status = "删除失败：" + ex.Message;
			}
		}

		// ------------------------------------------------------------------ drawing

		private void OnGUI()
		{
			CPLGui.Begin();
			CPLGui.Fill(CPLGui.Full, new Color(0.04f, 0.045f, 0.06f, 1f));
			Rect area = CPLGui.Area;
			area = new Rect(area.x + 10f, area.y + 8f, area.width - 20f, area.height - 16f);
			bool modal = confirmQuit || confirmClear;
			GUI.enabled = !modal;
			DrawHeader(new Rect(area.x, area.y, area.width, 40f));
			DrawStatus(new Rect(area.x, area.y + 46f, area.width, 40f));
			Rect body = new Rect(area.x, area.y + 92f, area.width, area.height - 92f);
			if (showSettings)
			{
				DrawSettings(body);
			}
			else if (area.width < 620f)
			{
				DrawAccount(new Rect(body.x, body.y, body.width, body.height * 0.55f - 4f));
				DrawFiles(new Rect(body.x, body.y + body.height * 0.55f + 4f, body.width, body.height * 0.45f - 4f));
			}
			else
			{
				float w = body.width * 0.55f;
				DrawAccount(new Rect(body.x, body.y, w - 4f, body.height));
				DrawFiles(new Rect(body.x + w + 4f, body.y, body.width - w - 4f, body.height));
			}
			GUI.enabled = true;
			if (confirmQuit)
			{
				DrawConfirm("退出程序？", Application.Quit, () => confirmQuit = false);
			}
			if (confirmClear)
			{
				DrawConfirm("删除全部已下载的资源？", ClearDownloads, () => confirmClear = false);
			}
			CPLGui.End();
		}

		private void DrawHeader(Rect rect)
		{
			GUILayout.BeginArea(rect);
			GUILayout.BeginHorizontal();
			GUILayout.Label("SekaiCP 自定义名片", CPLGui.Title, GUILayout.Height(36f), GUILayout.ExpandWidth(true));
			bool enabled = GUI.enabled;
			GUI.enabled = enabled && !busy;
			if (CPLGui.Btn("同步", 76f))
			{
				SyncAsync(false).Forget();
			}
			GUI.enabled = enabled;
			if (CPLGui.Toggle("设置", showSettings, 76f))
			{
				showSettings = !showSettings;
			}
			GUILayout.EndHorizontal();
			GUILayout.EndArea();
		}

		private void DrawStatus(Rect rect)
		{
			float buttonWidth = busy ? 84f : 0f;
			GUI.Label(new Rect(rect.x, rect.y, rect.width - buttonWidth, 32f), status, CPLGui.SmallLine);
			if (!busy)
			{
				return;
			}
			if (GUI.Button(new Rect(rect.xMax - 78f, rect.y - 2f, 78f, 34f), "取消", CPLGui.ButtonStyle))
			{
				cts?.Cancel();
			}
			CPLGui.Fill(new Rect(rect.x, rect.yMax - 5f, rect.width, 4f), new Color(1f, 1f, 1f, 0.12f));
			CPLGui.Fill(new Rect(rect.x, rect.yMax - 5f, rect.width * Mathf.Clamp01(progress), 4f), new Color(0.2f, 0.75f, 0.75f, 1f));
		}

		private void DrawAccount(Rect rect)
		{
			GUI.Box(rect, GUIContent.none, CPLGui.Panel);
			Rect inner = new Rect(rect.x + 12f, rect.y + 10f, rect.width - 24f, rect.height - 20f);
			const float footer = 52f;
			Rect scrollRect = new Rect(inner.x, inner.y, inner.width, inner.height - footer);
			formScroll = CPLGui.DragScroll(20, scrollRect, formScroll);
			GUILayout.BeginArea(scrollRect);
			formScroll = GUILayout.BeginScrollView(formScroll);
			bool enabled = GUI.enabled;
			GUI.enabled = enabled && ready && !busy;
			GUILayout.Label("名片主人   来源：" + CPLStore.SourceLabel, CPLGui.Title);
			GUILayout.Label("卡牌、称号、印章、名片素材、歌曲记录、角色等级、区域道具和 MySEKAI 加成都是全满；下面这些没有「满」可言，自己填。", CPLGui.Small);
			nameInput = Field("名字", nameInput, 20);
			wordInput = Field("简介", wordInput, 60);
			rankInput = Field("等级", rankInput, 4);
			GUILayout.Space(6f);
			GUILayout.Label("展示的称号（填称号 ID，空着 = 自动选最稀有的）", CPLGui.Label);
			for (int i = 0; i < 3; i++)
			{
				honorInputs[i] = Field($"称号 {i + 1}", honorInputs[i], 8, HonorName(honorInputs[i]));
			}
			GUILayout.Space(6f);
			GUILayout.Label("卡组（填卡牌 ID，第 1 张是队长和头像，空着 = 自动选综合力最高的）", CPLGui.Label);
			for (int i = 0; i < 5; i++)
			{
				deckInputs[i] = Field(i == 0 ? "队长" : $"成员 {i + 1}", deckInputs[i], 8, CardName(deckInputs[i]));
			}
			GUILayout.Space(6f);
			GUILayout.BeginHorizontal();
			if (CPLGui.Btn("应用"))
			{
				ApplyForm();
			}
			if (CPLGui.Btn("重新生成全满账号"))
			{
				Regenerate();
				LoadFormFromSuite();
				status = "已重新生成全满账号（名片保留）";
			}
			GUILayout.EndHorizontal();
			GUI.enabled = enabled;
			GUILayout.EndScrollView();
			GUILayout.EndArea();
			GUI.enabled = enabled && ready && !busy;
			if (GUI.Button(new Rect(inner.x, inner.yMax - 48f, inner.width, 46f), "▶ 进入名片", CPLGui.Primary))
			{
				PendingAnotherProfile = null;
				Enter();
			}
			GUI.enabled = enabled;
		}

		private static string Field(string label, string value, int maxLength, string note = null)
		{
			GUILayout.BeginHorizontal();
			GUILayout.Label(label, CPLGui.Label, GUILayout.Width(70f), GUILayout.Height(34f));
			string result = GUILayout.TextField(value ?? string.Empty, maxLength, GUILayout.Height(34f), GUILayout.Width(note == null ? 260f : 110f));
			if (note != null)
			{
				GUILayout.Label(note, CPLGui.SmallLine, GUILayout.Height(34f));
			}
			GUILayout.EndHorizontal();
			return result;
		}

		private void DrawFiles(Rect rect)
		{
			GUI.Box(rect, GUIContent.none, CPLGui.Panel);
			Rect inner = new Rect(rect.x + 12f, rect.y + 10f, rect.width - 24f, rect.height - 20f);
			bool enabled = GUI.enabled;
			GUI.enabled = enabled && ready && !busy;
			GUILayout.BeginArea(new Rect(inner.x, inner.y, inner.width, 112f));
			GUILayout.Label("导入 / 导出", CPLGui.Title);
			GUILayout.Label("把抓包得到的 suite/user（账号）或 user/…/profile（他人名片）放进导入文件夹，JSON 或 msgpack 都行。", CPLGui.Small);
			GUILayout.BeginHorizontal();
			if (CPLGui.Btn("打开导入文件夹"))
			{
				OpenFolder(CPLStore.ImportDir);
			}
			if (CPLGui.Btn("刷新", 70f))
			{
				RefreshFiles();
			}
			GUILayout.EndHorizontal();
			GUILayout.EndArea();

			const float footer = 92f;
			Rect list = new Rect(inner.x, inner.y + 118f, inner.width, inner.height - 118f - footer);
			GUI.Box(list, GUIContent.none, CPLGui.Panel);
			filesScroll = CPLGui.DragScroll(21, list, filesScroll);
			GUILayout.BeginArea(new Rect(list.x + 6f, list.y + 6f, list.width - 12f, list.height - 12f));
			filesScroll = GUILayout.BeginScrollView(filesScroll);
			if (importFiles.Count == 0)
			{
				GUILayout.Label("（导入文件夹是空的）", CPLGui.Small);
			}
			foreach (string file in importFiles.ToList())
			{
				GUILayout.Label(Path.GetFileName(file), CPLGui.Line);
				GUILayout.BeginHorizontal();
				if (CPLGui.Btn("导入为账号/名片"))
				{
					ImportAccount(file);
				}
				if (CPLGui.Btn("作为他人名片查看"))
				{
					ViewAnother(file);
				}
				GUILayout.EndHorizontal();
				GUILayout.Space(4f);
			}
			GUILayout.EndScrollView();
			GUILayout.EndArea();

			GUILayout.BeginArea(new Rect(inner.x, inner.yMax - footer + 6f, inner.width, footer - 6f));
			GUILayout.BeginHorizontal();
			if (CPLGui.Btn("导出名片"))
			{
				Export(CPLStore.ExportCards);
			}
			if (CPLGui.Btn("导出整个账号"))
			{
				Export(CPLStore.ExportSuite);
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			if (CPLGui.Btn("打开导出文件夹"))
			{
				OpenFolder(CPLStore.ExportDir);
			}
			if (CPLGui.Btn("打开截图文件夹"))
			{
				OpenFolder(CPLStore.PictureDir);
			}
			GUILayout.EndHorizontal();
			GUILayout.EndArea();
			GUI.enabled = enabled;
		}

		private void Export(Func<string> export)
		{
			try
			{
				status = "已导出 " + export();
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				status = "导出失败：" + ex.Message;
			}
		}

		private void DrawSettings(Rect rect)
		{
			GUI.Box(rect, GUIContent.none, CPLGui.Panel);
			Rect inner = new Rect(rect.x + 12f, rect.y + 10f, rect.width - 24f, rect.height - 20f);
			settingsScroll = CPLGui.DragScroll(22, inner, settingsScroll);
			GUILayout.BeginArea(inner);
			settingsScroll = GUILayout.BeginScrollView(settingsScroll);
			bool enabled = GUI.enabled;
			GUI.enabled = enabled && !busy;
			DrawLimits();
			GUILayout.Space(10f);
			GUILayout.Label("主数据来源", CPLGui.Title);
			masterUrlInput = GUILayout.TextField(masterUrlInput, GUILayout.Height(36f));
			GUILayout.BeginHorizontal();
			SourceButton("GitHub", EnvironmentConfig.DEFAULT_MASTER_DATA_BASE_URL);
			SourceButton("ghfast", EnvironmentConfig.MIRROR_GHFAST_MASTER_DATA_BASE_URL);
			SourceButton("gh-proxy", EnvironmentConfig.MIRROR_GHPROXY_MASTER_DATA_BASE_URL);
			GUILayout.EndHorizontal();
			GUILayout.Label("连不上时会依次尝试另外两个；自己填写的地址不会被替换。", CPLGui.Small);
			GUILayout.Space(10f);
			GUILayout.Label("下载", CPLGui.Title);
			if (CPLGui.Btn("重新获取下载签名并同步"))
			{
				SyncAsync(true).Forget();
			}
			AssetBundleManager bundles = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			GUILayout.Label($"已下载 {bundles.GetClientBundleFileTotalSize() / (1024f * 1024f * 1024f):F2} GB（卡面、背景等大文件用到时才下载）", CPLGui.Label);
			GUILayout.Label(Application.persistentDataPath, CPLGui.Small);
			if (CPLGui.Btn("删除全部已下载的资源"))
			{
				confirmClear = true;
			}
			GUILayout.Space(10f);
			GUILayout.Label("文件", CPLGui.Title);
			GUILayout.Label("账号存档：" + CPLStore.SuitePath, CPLGui.Small);
			GUILayout.Label("导入 / 导出：" + CPLStore.WorkDir, CPLGui.Small);
			GUILayout.Label("截图：" + CPLStore.PictureDir, CPLGui.Small);
			GUI.enabled = enabled;
			GUILayout.EndScrollView();
			GUILayout.EndArea();
		}

		/// <summary>Editor limits (CPLLimits); saved as typed, an entry that isn't a number is ignored.</summary>
		private void DrawLimits()
		{
			GUILayout.Label("名片编辑器上限", CPLGui.Title);
			string master = CPLCdn.IsReady ? " " + Master.GetMasterConfigToInt("custom_profile_max_place_content_count", 100) : "的值";
			string elements = Field("元素", elementsInput, 3, $"每张名片最多几个元素（1–{CPLLimits.MaxElements}，空着 = 主数据{master}）");
			if (elements != elementsInput)
			{
				elementsInput = elements;
				string e = elements.Trim();
				if (e.Length == 0)
				{
					CPLLimits.ElementsOverride = 0;
				}
				else if (int.TryParse(e, out int value) && value > 0)
				{
					CPLLimits.ElementsOverride = value;
				}
			}
			string text = Field("字数", textInput, 4, $"每个文字元素最多几个字（空着 = 原版 {CPLLimits.GameTextLimit}，0 = 不限）");
			if (text != textInput)
			{
				textInput = text;
				string t = text.Trim();
				if (t.Length == 0)
				{
					CPLLimits.TextOverride = -1;
				}
				else if (int.TryParse(t, out int value) && value >= 0)
				{
					CPLLimits.TextOverride = value;
				}
			}
			GUILayout.Label("改完直接生效。超过原版上限做出来的名片，原版游戏不一定认。", CPLGui.Small);
		}

		private void SourceButton(string label, string url)
		{
			if (CPLGui.Toggle(label, masterUrlInput == url))
			{
				masterUrlInput = url;
			}
		}

		private static void DrawConfirm(string text, Action yes, Action no)
		{
			CPLGui.Fill(CPLGui.Full, new Color(0f, 0f, 0f, 0.6f));
			Rect box = new Rect(CPLGui.Full.center.x - 180f, CPLGui.Full.center.y - 70f, 360f, 140f);
			GUI.Box(box, GUIContent.none, CPLGui.Panel);
			GUI.Label(new Rect(box.x + 16f, box.y + 14f, box.width - 32f, 60f), text, CPLGui.Center);
			if (GUI.Button(new Rect(box.x + 16f, box.yMax - 56f, 150f, 42f), "取消", CPLGui.ButtonStyle))
			{
				no();
			}
			if (GUI.Button(new Rect(box.xMax - 166f, box.yMax - 56f, 150f, 42f), "确定", CPLGui.Primary))
			{
				yes();
			}
		}
	}
}
