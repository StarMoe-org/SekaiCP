using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using ReSekai;

namespace Sekai.CPEditor
{
	/// <summary>
	/// Start panel (Title.unity): sync master data and the manifest, set up the account
	/// (everything maxed, or a captured suite/user), then open the custom profile screens in OutGame.
	/// </summary>
	public class CPBootDashboard : MonoBehaviour
	{
		private const string PrefOptions = "MOCK_OPTIONS";
		private const string PrefMockDataVersion = "MOCK_DATA_VERSION";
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

		private CPMock.Options options = new CPMock.Options();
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

		/// <summary>The start panel while it is shown (the remote control drives it through the methods below).</summary>
		internal static CPBootDashboard Current { get; private set; }

		internal bool IsReady => ready && !busy;

		/// <summary>Remote control: enter the card screens like the button does. Returns why it cannot, or null.</summary>
		internal string RemoteEnter()
		{
			if (busy)
			{
				return "开始面板正在忙：" + status;
			}
			if (!ready)
			{
				return "还没准备好：" + status;
			}
			Enter();
			return null;
		}

		/// <summary>Remote control: import a file like the files panel does; returns the status line.</summary>
		internal string RemoteImport(string path)
		{
			if (busy)
			{
				throw new InvalidOperationException("开始面板正在忙：" + status);
			}
			ImportAccount(path);
			return status;
		}

		/// <summary>The limits were changed from outside; show them in the settings fields.</summary>
		internal void ReloadLimitInputs()
		{
			int elements = CPLimits.ElementsOverride;
			elementsInput = elements > 0 ? elements.ToString() : string.Empty;
			int text = CPLimits.TextOverride;
			textInput = text >= 0 ? text.ToString() : string.Empty;
		}

		private void Awake()
		{
			Current = this;
		}

		private void Start()
		{
			Screen.sleepTimeout = SleepTimeout.NeverSleep;
			masterUrlInput = EnvironmentConfig.MasterDataBaseUrl;
			int elements = CPLimits.ElementsOverride;
			elementsInput = elements > 0 ? elements.ToString() : string.Empty;
			int text = CPLimits.TextOverride;
			textInput = text >= 0 ? text.ToString() : string.Empty;
			LoadOptions();
			RefreshFiles();
			if (started && CPCdn.IsReady && CPStore.Suite != null)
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
			if (Current == this)
			{
				Current = null;
			}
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
			online = await CPCdn.SyncAsync(forceCookie, SetStatus, ct);
			if (!online)
			{
				ct.ThrowIfCancellationRequested();
				string why = status;
				if (!await CPCdn.LoadCachedAsync(SetStatus))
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
				status = $"就绪  数据 {EnvironmentConfig.VersionData.DataVersion}  账号：{CPStore.SourceLabel}";
			}
			ready = true;
		}

		private async UniTask PreloadAsync(CancellationToken ct)
		{
			AssetBundleManager bundles = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			List<string> names = bundles.GetServerBundleNamesStartingWith(PreloadPrefixes);
			List<string> missing = CPCdn.GetMissingBundles(names);
			if (missing.Count > 0)
			{
				await CPCdn.DownloadBundlesAsync(missing, (text, p) =>
				{
					status = "下载基础资源 " + text;
					progress = p * 0.8f;
				}, ct);
			}
			await ReSekaiBundlePatcher.PrepareAsync(CPCdn.GetStoragePaths(names), (done, total) =>
			{
				status = $"转换贴图 {done}/{total}（每个文件只做一次）";
				progress = 0.8f + 0.2f * done / Mathf.Max(1, total);
			}, ct);
		}

		/// <summary>The saved account, or a maxed one. A maxed account follows new master data by itself.</summary>
		private void PrepareAccount()
		{
			string dataVersion = EnvironmentConfig.VersionData.DataVersion;
			bool loaded = CPStore.LoadSaved();
			if (!loaded || (CPStore.SourceLabel == MockSource && PlayerPrefs.GetString(PrefMockDataVersion, string.Empty) != dataVersion))
			{
				Regenerate();
			}
			LoadFormFromSuite();
		}

		private void Regenerate()
		{
			SuiteUser old = CPStore.Suite;
			SuiteUser s = CPMock.Build(ReadForm());
			if (old != null)
			{
				s.userCustomProfiles = old.userCustomProfiles;
				s.userCustomProfileCards = old.userCustomProfileCards;
				if (old.userGamedata != null)
				{
					s.userGamedata.customProfileId = old.userGamedata.customProfileId;
				}
			}
			CPStore.Use(s);
			CPStore.SourceLabel = MockSource;
			PlayerPrefs.SetString(PrefMockDataVersion, EnvironmentConfig.VersionData.DataVersion ?? string.Empty);
			PlayerPrefs.Save();
		}

		private void ApplyForm()
		{
			CPMock.ApplyOptions(CPStore.Suite, ReadForm());
			CPStore.Use(CPStore.Suite);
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
					options = JsonUtility.FromJson<CPMock.Options>(json) ?? new CPMock.Options();
				}
			}
			catch (Exception)
			{
				options = new CPMock.Options();
			}
			options.DeckCardIds = options.DeckCardIds ?? new List<int>();
			options.HonorIds = options.HonorIds ?? new List<int>();
		}

		private CPMock.Options ReadForm()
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
			SuiteUser s = CPStore.Suite;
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
			List<int> deck = CPMock.CurrentDeck(s);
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
				Directory.CreateDirectory(CPStore.ImportDir);
				importFiles.AddRange(Directory.GetFiles(CPStore.ImportDir).Where(f => !f.EndsWith(".meta", StringComparison.OrdinalIgnoreCase)).OrderBy(f => f));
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
				status = CPStore.Import(path);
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
				PendingAnotherProfile = CPStore.ReadAnotherProfile(path);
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
			ReSekaiCacheGui.CleanNow(() => CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ClearCache());
			status = "已清理下载缓存";
		}

		// ------------------------------------------------------------------ drawing

		private void OnGUI()
		{
			ReSekaiGui.Begin();
			ReSekaiGui.Fill(ReSekaiGui.Full, new Color(0.04f, 0.045f, 0.06f, 1f));
			Rect area = ReSekaiGui.Area;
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
				DrawConfirm(ReSekaiCacheGui.ConfirmText, ClearDownloads, () => confirmClear = false);
			}
			ReSekaiGui.End();
		}

		private void DrawHeader(Rect rect)
		{
			GUILayout.BeginArea(rect);
			GUILayout.BeginHorizontal();
			GUILayout.Label("SekaiCP 自定义名片", ReSekaiGui.Title, GUILayout.Height(36f), GUILayout.ExpandWidth(true));
			bool enabled = GUI.enabled;
			GUI.enabled = enabled && !busy;
			if (ReSekaiGui.Btn("同步", 76f))
			{
				SyncAsync(false).Forget();
			}
			GUI.enabled = enabled;
			if (ReSekaiGui.Toggle("设置", showSettings, 76f))
			{
				showSettings = !showSettings;
			}
			GUILayout.EndHorizontal();
			GUILayout.EndArea();
		}

		private void DrawStatus(Rect rect)
		{
			float buttonWidth = busy ? 84f : 0f;
			GUI.Label(new Rect(rect.x, rect.y, rect.width - buttonWidth, 32f), status, ReSekaiGui.SmallLine);
			if (!busy)
			{
				return;
			}
			if (GUI.Button(new Rect(rect.xMax - 78f, rect.y - 2f, 78f, 34f), "取消", ReSekaiGui.ButtonStyle))
			{
				cts?.Cancel();
			}
			ReSekaiGui.Fill(new Rect(rect.x, rect.yMax - 5f, rect.width, 4f), new Color(1f, 1f, 1f, 0.12f));
			ReSekaiGui.Fill(new Rect(rect.x, rect.yMax - 5f, rect.width * Mathf.Clamp01(progress), 4f), new Color(0.2f, 0.75f, 0.75f, 1f));
		}

		private void DrawAccount(Rect rect)
		{
			GUI.Box(rect, GUIContent.none, ReSekaiGui.Panel);
			Rect inner = new Rect(rect.x + 12f, rect.y + 10f, rect.width - 24f, rect.height - 20f);
			const float footer = 52f;
			Rect scrollRect = new Rect(inner.x, inner.y, inner.width, inner.height - footer);
			formScroll = ReSekaiGui.DragScroll(20, scrollRect, formScroll);
			GUILayout.BeginArea(scrollRect);
			formScroll = GUILayout.BeginScrollView(formScroll);
			bool enabled = GUI.enabled;
			GUI.enabled = enabled && ready && !busy;
			GUILayout.Label("名片主人   来源：" + CPStore.SourceLabel, ReSekaiGui.Title);
			GUILayout.Label("卡牌、称号、印章、名片素材、歌曲记录、角色等级、区域道具和 MySEKAI 加成都是全满；下面这些没有「满」可言，自己填。", ReSekaiGui.Small);
			nameInput = Field("名字", nameInput, 20);
			wordInput = Field("简介", wordInput, 60);
			rankInput = Field("等级", rankInput, 4);
			GUILayout.Space(6f);
			GUILayout.Label("展示的称号（填称号 ID，空着 = 自动选最稀有的）", ReSekaiGui.Label);
			for (int i = 0; i < 3; i++)
			{
				honorInputs[i] = Field($"称号 {i + 1}", honorInputs[i], 8, HonorName(honorInputs[i]));
			}
			GUILayout.Space(6f);
			GUILayout.Label("卡组（填卡牌 ID，第 1 张是队长和头像，空着 = 自动选综合力最高的）", ReSekaiGui.Label);
			for (int i = 0; i < 5; i++)
			{
				deckInputs[i] = Field(i == 0 ? "队长" : $"成员 {i + 1}", deckInputs[i], 8, CardName(deckInputs[i]));
			}
			GUILayout.Space(6f);
			GUILayout.BeginHorizontal();
			if (ReSekaiGui.Btn("应用"))
			{
				ApplyForm();
			}
			if (ReSekaiGui.Btn("重新生成全满账号"))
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
			if (GUI.Button(new Rect(inner.x, inner.yMax - 48f, inner.width, 46f), "▶ 进入名片", ReSekaiGui.Primary))
			{
				PendingAnotherProfile = null;
				Enter();
			}
			GUI.enabled = enabled;
		}

		private static string Field(string label, string value, int maxLength, string note = null)
		{
			GUILayout.BeginHorizontal();
			GUILayout.Label(label, ReSekaiGui.Label, GUILayout.Width(70f), GUILayout.Height(34f));
			string result = GUILayout.TextField(value ?? string.Empty, maxLength, GUILayout.Height(34f), GUILayout.Width(note == null ? 260f : 110f));
			if (note != null)
			{
				GUILayout.Label(note, ReSekaiGui.SmallLine, GUILayout.Height(34f));
			}
			GUILayout.EndHorizontal();
			return result;
		}

		private void DrawFiles(Rect rect)
		{
			GUI.Box(rect, GUIContent.none, ReSekaiGui.Panel);
			Rect inner = new Rect(rect.x + 12f, rect.y + 10f, rect.width - 24f, rect.height - 20f);
			bool enabled = GUI.enabled;
			GUI.enabled = enabled && ready && !busy;
			const string title = "导入 / 导出";
			const string hint = "把抓包得到的 suite/user（账号）或 user/…/profile（他人名片）放进导入文件夹，JSON 或 msgpack 都行。";
			// The hint wraps in a narrow window; the buttons under it must stay whole.
			float head = ReSekaiGui.Title.CalcHeight(new GUIContent(title), inner.width) + ReSekaiGui.Small.CalcHeight(new GUIContent(hint), inner.width) + 36f + 16f;
			GUILayout.BeginArea(new Rect(inner.x, inner.y, inner.width, head));
			GUILayout.Label(title, ReSekaiGui.Title);
			GUILayout.Label(hint, ReSekaiGui.Small);
			GUILayout.BeginHorizontal();
			if (ReSekaiGui.Btn("打开导入文件夹"))
			{
				OpenFolder(CPStore.ImportDir);
			}
			if (ReSekaiGui.Btn("刷新", 70f))
			{
				RefreshFiles();
			}
			GUILayout.EndHorizontal();
			GUILayout.EndArea();

			const float footer = 92f;
			Rect list = new Rect(inner.x, inner.y + head + 6f, inner.width, inner.height - head - 6f - footer);
			GUI.Box(list, GUIContent.none, ReSekaiGui.Panel);
			filesScroll = ReSekaiGui.DragScroll(21, list, filesScroll);
			GUILayout.BeginArea(new Rect(list.x + 6f, list.y + 6f, list.width - 12f, list.height - 12f));
			filesScroll = GUILayout.BeginScrollView(filesScroll);
			if (importFiles.Count == 0)
			{
				GUILayout.Label("（导入文件夹是空的）", ReSekaiGui.Small);
			}
			foreach (string file in importFiles.ToList())
			{
				GUILayout.Label(Path.GetFileName(file), ReSekaiGui.Line);
				GUILayout.BeginHorizontal();
				if (ReSekaiGui.Btn("导入为账号/名片"))
				{
					ImportAccount(file);
				}
				if (ReSekaiGui.Btn("作为他人名片查看"))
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
			if (ReSekaiGui.Btn("导出名片"))
			{
				Export(CPStore.ExportCards);
			}
			if (ReSekaiGui.Btn("导出整个账号"))
			{
				Export(CPStore.ExportSuite);
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			if (ReSekaiGui.Btn("打开导出文件夹"))
			{
				OpenFolder(CPStore.ExportDir);
			}
			if (ReSekaiGui.Btn("打开截图文件夹"))
			{
				OpenFolder(CPStore.PictureDir);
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
			GUI.Box(rect, GUIContent.none, ReSekaiGui.Panel);
			Rect inner = new Rect(rect.x + 12f, rect.y + 10f, rect.width - 24f, rect.height - 20f);
			settingsScroll = ReSekaiGui.DragScroll(22, inner, settingsScroll);
			GUILayout.BeginArea(inner);
			settingsScroll = GUILayout.BeginScrollView(settingsScroll);
			bool enabled = GUI.enabled;
			GUI.enabled = enabled && !busy;
			DrawLimits();
			GUILayout.Space(10f);
			GUILayout.Label("主数据来源", ReSekaiGui.Title);
			masterUrlInput = GUILayout.TextField(masterUrlInput, GUILayout.Height(36f));
			GUILayout.BeginHorizontal();
			SourceButton("GitHub", EnvironmentConfig.DEFAULT_MASTER_DATA_BASE_URL);
			SourceButton("ghfast", EnvironmentConfig.MIRROR_GHFAST_MASTER_DATA_BASE_URL);
			SourceButton("gh-proxy", EnvironmentConfig.MIRROR_GHPROXY_MASTER_DATA_BASE_URL);
			GUILayout.EndHorizontal();
			GUILayout.Label("连不上时会依次尝试另外两个；自己填写的地址不会被替换。", ReSekaiGui.Small);
			GUILayout.Space(10f);
			GUILayout.Label("下载", ReSekaiGui.Title);
			if (ReSekaiGui.Btn("重新获取下载签名并同步"))
			{
				SyncAsync(true).Forget();
			}
			GUILayout.Label("卡面、背景等大文件用到时才下载。", ReSekaiGui.Small);
			ReSekaiCacheGui.Draw(() => confirmClear = true);
			GUILayout.Space(10f);
			GUILayout.Label("文件", ReSekaiGui.Title);
			GUILayout.Label("账号存档：" + CPStore.SuitePath, ReSekaiGui.Small);
			GUILayout.Label("导入 / 导出：" + CPStore.WorkDir, ReSekaiGui.Small);
			GUILayout.Label("截图：" + CPStore.PictureDir, ReSekaiGui.Small);
			GUI.enabled = enabled;
			DrawRemoteSettings();
			GUILayout.EndScrollView();
			GUILayout.EndArea();
		}

		private static void DrawRemoteSettings()
		{
			GUILayout.Space(10f);
			GUILayout.Label("MCP", ReSekaiGui.Title);
			bool running = ReSekaiRemote.IsRunning;
			if (ReSekaiGui.Toggle(running ? "已开启" : "开启", running))
			{
				if (running)
				{
					ReSekaiRemote.Stop();
				}
				else
				{
					ReSekaiRemote.Start(ReSekaiRemote.DefaultPort, null, ReSekaiRemote.LanPreference);
				}
			}
			bool lan = ReSekaiGui.Check("允许局域网访问", ReSekaiRemote.LanPreference);
			if (lan != ReSekaiRemote.LanPreference)
			{
				ReSekaiRemote.LanPreference = lan;
				if (ReSekaiRemote.IsRunning)
				{
					ReSekaiRemote.Start(ReSekaiRemote.Port, null, lan);
				}
			}
			if (!string.IsNullOrEmpty(ReSekaiRemote.LastError))
			{
				GUILayout.Label(ReSekaiRemote.LastError, ReSekaiGui.Label);
			}
			if (!ReSekaiRemote.IsRunning)
			{
				return;
			}
			foreach (string url in ReSekaiRemote.Urls)
			{
				GUILayout.Label(McpUrl(url), ReSekaiGui.Label);
			}
			GUILayout.BeginHorizontal();
			if (ReSekaiGui.Btn("复制地址"))
			{
				GUIUtility.systemCopyBuffer = McpUrl(ReSekaiRemote.Urls[ReSekaiRemote.Urls.Count - 1]);
			}
			if (ReSekaiGui.Btn("复制提示词"))
			{
				GUIUtility.systemCopyBuffer = ReSekaiRemote.AgentPrompt();
			}
			if (ReSekaiGui.Btn("换令牌"))
			{
				ReSekaiRemote.NewToken();
			}
			GUILayout.EndHorizontal();
		}

		private static string McpUrl(string baseUrl) => baseUrl + "/mcp?token=" + ReSekaiRemote.Token;

		/// <summary>Editor limits (CPLimits); saved as typed, an entry that isn't a number is ignored.</summary>
		private void DrawLimits()
		{
			GUILayout.Label("名片编辑器上限", ReSekaiGui.Title);
			string master = CPCdn.IsReady ? " " + Master.GetMasterConfigToInt("custom_profile_max_place_content_count", 100) : "的值";
			string elements = Field("元素", elementsInput, 3, $"每张名片最多几个元素（1–{CPLimits.MaxElements}，空着 = 主数据{master}）");
			if (elements != elementsInput)
			{
				elementsInput = elements;
				string e = elements.Trim();
				if (e.Length == 0)
				{
					CPLimits.ElementsOverride = 0;
				}
				else if (int.TryParse(e, out int value) && value > 0)
				{
					CPLimits.ElementsOverride = value;
				}
			}
			string text = Field("字数", textInput, 4, $"每个文字元素最多几个字（空着 = 原版 {CPLimits.GameTextLimit}，0 = 不限）");
			if (text != textInput)
			{
				textInput = text;
				string t = text.Trim();
				if (t.Length == 0)
				{
					CPLimits.TextOverride = -1;
				}
				else if (int.TryParse(t, out int value) && value >= 0)
				{
					CPLimits.TextOverride = value;
				}
			}
			GUILayout.Label("改完直接生效。超过原版上限做出来的名片，原版游戏不一定认。", ReSekaiGui.Small);
		}

		private void SourceButton(string label, string url)
		{
			if (ReSekaiGui.Toggle(label, masterUrlInput == url))
			{
				masterUrlInput = url;
			}
		}

		private static void DrawConfirm(string text, Action yes, Action no)
		{
			ReSekaiGui.Fill(ReSekaiGui.Full, new Color(0f, 0f, 0f, 0.6f));
			Rect box = new Rect(ReSekaiGui.Full.center.x - 180f, ReSekaiGui.Full.center.y - 70f, 360f, 140f);
			GUI.Box(box, GUIContent.none, ReSekaiGui.Panel);
			GUI.Label(new Rect(box.x + 16f, box.y + 14f, box.width - 32f, 60f), text, ReSekaiGui.Center);
			if (GUI.Button(new Rect(box.x + 16f, box.yMax - 56f, 150f, 42f), "取消", ReSekaiGui.ButtonStyle))
			{
				no();
			}
			if (GUI.Button(new Rect(box.xMax - 166f, box.yMax - 56f, 150f, 42f), "确定", ReSekaiGui.Primary))
			{
				yes();
			}
		}
	}
}
