using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using ReSekai;
using G = ReSekai.ReSekaiGui;

namespace Sekai.CPEditor
{
	/// <summary>
	/// Start screen (Title.unity): sync master data and the manifest, set up the account
	/// (everything maxed, or a captured suite/user), then open the custom profile screens in OutGame.
	/// The frame, the sync state and the settings page are ReSekaiLauncher's, as in SekaiVL and SekaiMV.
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
		private static readonly string[] HonorFields = { "cp-honor-0", "cp-honor-1", "cp-honor-2" };
		private static readonly string[] DeckFields = { "cp-deck-0", "cp-deck-1", "cp-deck-2", "cp-deck-3", "cp-deck-4" };

		private ReSekaiLauncher launcher;
		private bool ready;
		private bool online;
		private string elementsInput = string.Empty;
		private string textInput = string.Empty;
		private Vector2 formScroll;
		private float formHeight;
		private Vector2 filesScroll;
		private float filesHeight;
		private bool picking;

		private static MasterDataManager Master => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		/// <summary>The start panel while it is shown (the remote control drives it through the methods below).</summary>
		internal static CPBootDashboard Current { get; private set; }

		internal bool IsReady => ready && !launcher.Busy;

		/// <summary>Remote control: enter the card screens like the button does. Returns why it cannot, or null.</summary>
		internal string RemoteEnter()
		{
			if (launcher.Busy)
			{
				return "开始面板正在忙：" + launcher.Status;
			}
			if (!ready)
			{
				return "还没准备好：" + launcher.Status;
			}
			Enter();
			return null;
		}

		internal bool IsBusy => launcher.Busy;

		internal string StatusText => launcher.Status;

		/// <summary>Remote control: switch to the other game server's cards. Downloading what it needs is a job.</summary>
		internal void RemoteServer(CPServerKind server)
		{
			if (!IsReady)
			{
				throw new InvalidOperationException("开始面板正在忙：" + launcher.Status);
			}
			if (server == CPServerKind.Cn && !CPServer.Available)
			{
				throw new InvalidOperationException("网页版没有国服模式");
			}
			SwitchServerAsync(server).Forget();
		}

		/// <summary>Remote control: import a file like the files panel does; returns the status line.</summary>
		internal string RemoteImport(string path, string server)
		{
			if (launcher.Busy)
			{
				throw new InvalidOperationException("开始面板正在忙：" + launcher.Status);
			}
			Import(path, server == "cn" || server == null && (CPServer.IsCn || CPStore.IsCnExport(path)) ? CPServerKind.Cn : CPServerKind.Jp);
			return launcher.Status;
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
			launcher = new ReSekaiLauncher(new ReSekaiLauncher.Host
			{
				Page = "名片",
				MasterUrl = () => EnvironmentConfig.MasterDataBaseUrl,
				SetMasterUrl = url => EnvironmentConfig.MasterDataBaseUrl = url,
				SourceNames = EnvironmentConfig.MasterDataSourceNames,
				SourceUrls = EnvironmentConfig.MasterDataSourceUrls,
				Sync = force => SyncAsync(force).Forget(),
				CacheCleaned = () => CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ClearCache(),
				RemoteCan = "进入名片、编辑和保存名片、截图、导入导出",
				CacheNote = "卡面、背景等大文件用到时才下载。",
				LeftCards = DrawFilesCard,
				RightCards = DrawLimitsCard
			});
		}

		private void Start()
		{
			Screen.sleepTimeout = SleepTimeout.NeverSleep;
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
				// The mirror route never sets the game's bundle address: a finished sync is what counts there.
				online = ReSekaiSource.Mirror ? CPCdn.Last != null : !string.IsNullOrEmpty(EnvironmentConfig.AssetBundleUrlBase);
				launcher.Net = online ? ReSekaiLauncher.NetState.Online : ReSekaiLauncher.NetState.Offline;
				LoadFormFromSuite();
				return;
			}
			started = true;
			SyncAsync(false).Forget();
		}

		private void OnDestroy()
		{
			if (Current == this)
			{
				Current = null;
			}
			launcher.Dispose();
		}

		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.Escape) && !CPServerPrompt.Open) launcher.Back();
			if (picking) TakePicked();
		}

		// ------------------------------------------------------------------ work

		private void SetStatus(string text)
		{
			launcher.Status = text;
		}

		private async UniTaskVoid SyncAsync(bool forceCookie)
		{
			await launcher.Run("正在同步", true, ct => SyncCore(forceCookie, ct));
		}

		private async UniTask SyncCore(bool forceCookie, CancellationToken ct)
		{
			ready = false;
			online = await CPCdn.SyncAsync(forceCookie, SetStatus, ct);
			if (online)
			{
				launcher.Net = ReSekaiLauncher.NetState.Online;
			}
			else
			{
				ct.ThrowIfCancellationRequested();
				string why = launcher.Status;
				if (!await CPCdn.LoadCachedAsync(SetStatus))
				{
					launcher.Net = ReSekaiLauncher.NetState.Failed;
					launcher.Status = why + "（第一次使用需要联网）";
					return;
				}
				launcher.Net = ReSekaiLauncher.NetState.Offline;
				launcher.Status = "离线：只能显示已下载的资源。" + why;
			}
			// What TitleController did after loading master data: UI texts come from the wordings table.
			WordingManager.Init();
			WordingManager.AddMasterWording();
			PrepareAccount();
			if (online)
			{
				await PreloadAsync(ct);
				launcher.Status = $"就绪  数据 {EnvironmentConfig.VersionData.DataVersion}  账号：{CPStore.SourceLabel}";
			}
			if (CPServer.IsCn)
			{
				string status = launcher.Status;
				try
				{
					await PrepareCnAsync(ct);
					launcher.Status = status;
				}
				catch (Exception ex) when (!(ex is OperationCanceledException))
				{
					Debug.LogException(ex);
					CPServer.Current = CPServerKind.Jp;
					launcher.Status = "国服资源准备失败，先用日服：" + ex.Message;
				}
			}
			ready = true;
		}

		private UniTask PrepareCnAsync(CancellationToken ct) => CPServer.PrepareCnAsync(SetStatus, p => launcher.Progress = p, ct);

		private async UniTaskVoid SwitchServerAsync(CPServerKind server)
		{
			if (server == CPServer.Current) return;
			if (server == CPServerKind.Cn)
			{
				bool done = false;
				await launcher.Run("正在准备国服资源", false, async ct =>
				{
					await PrepareCnAsync(ct);
					done = true;
				});
				if (!done) return;
			}
			CPServer.Current = server;
			launcher.Status = $"已切换到{CPServer.Name(server)}";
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
					launcher.Status = "下载基础资源 " + text;
					launcher.Progress = p * 0.8f;
				}, ct);
			}
			await ReSekaiBundlePatcher.PrepareAsync(CPCdn.GetStoragePaths(names), (done, total) =>
			{
				launcher.Status = $"转换贴图 {done}/{total}（每个文件只做一次）";
				launcher.Progress = 0.8f + 0.2f * done / Mathf.Max(1, total);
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
			launcher.Status = "已应用";
		}

		private void Enter()
		{
			if (!ready || launcher.Busy)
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

		/// <summary>What a typed honor ID stands for: 1 found (its name), 0 empty (chosen automatically), -1 no such honor.</summary>
		private int LookupHonor(string idText, out string name)
		{
			name = null;
			int id = Parse(idText);
			if (id <= 0 || !ready)
			{
				return 0;
			}
			if (!Master.GetMasterHonorMap().TryGetValue(id, out MasterHonor h))
			{
				return -1;
			}
			name = h.name;
			return 1;
		}

		/// <summary>The same for a card ID: the character and the card's title.</summary>
		private int LookupCard(string idText, out string who, out string title)
		{
			who = null;
			title = null;
			int id = Parse(idText);
			if (id <= 0 || !ready)
			{
				return 0;
			}
			if (!Master.GetMasterCardMap().TryGetValue(id, out MasterCard c))
			{
				return -1;
			}
			Master.GetMasterGameCharacterMap().TryGetValue(c.characterId, out MasterGameCharacter chara);
			who = chara != null ? chara.firstName + chara.givenName : $"角色 {c.characterId}";
			title = c.prefix;
			return 1;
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
				launcher.Status = "读不了导入文件夹：" + ex.Message;
			}
		}

		private void ImportAccount(string path)
		{
			if (!CPServer.IsCn || CPStore.IsCnExport(path))
			{
				Import(path, CPStore.IsCnExport(path) ? CPServerKind.Cn : CPServerKind.Jp);
				return;
			}
			CPServerPrompt.Show("这个文件里的名片是哪个服的？", "选日服的话，打开名片时会问要不要转换成国服名片。", new CPServerPrompt.Choice { Label = "取消" },
				new CPServerPrompt.Choice { Label = CPServer.Names[0], Action = () => Import(path, CPServerKind.Jp) },
				new CPServerPrompt.Choice { Label = CPServer.Names[1], Action = () => Import(path, CPServerKind.Cn) });
		}

		private void Import(string path, CPServerKind server)
		{
			try
			{
				launcher.Status = CPStore.Import(path, server);
				LoadFormFromSuite();
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				launcher.Status = "导入失败：" + ex.Message;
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
				launcher.Status = "打开失败：" + ex.Message;
			}
		}

		/// <summary>Android: the system file picker copies the chosen file into the import folder.</summary>
		private void PickImportFile()
		{
			try
			{
				CPAndroidFiles.Pick(CPStore.ImportDir);
				picking = true;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				launcher.Status = "打不开文件选择器：" + ex.Message;
			}
		}

		private void TakePicked()
		{
			string picked = CPAndroidFiles.TakePicked();
			if (picked == null) return;
			picking = false;
			if (picked.Length == 0) return;
			if (picked[0] == '!')
			{
				launcher.Status = "读不了选中的文件：" + picked.Substring(1);
				return;
			}
			RefreshFiles();
			launcher.Status = "已加入导入列表：" + Path.GetFileName(picked);
		}

		private static void OpenFolder(string dir)
		{
			Directory.CreateDirectory(dir);
			Application.OpenURL("file:///" + dir.Replace('\\', '/'));
		}

		// ------------------------------------------------------------------ drawing

		private void OnGUI()
		{
			Rect body = launcher.Begin(CPServerPrompt.Open);
			if (launcher.Page != 0)
			{
				launcher.DrawPage(body);
			}
			else if (body.width < 720f)
			{
				float h = Mathf.Round(body.height * 0.56f);
				DrawAccount(new Rect(body.x, body.y, body.width, h - 5f));
				DrawFiles(new Rect(body.x, body.y + h + 5f, body.width, body.height - h - 5f));
			}
			else
			{
				float gap = launcher.Compact ? 10f : 20f;
				float w = Mathf.Round(body.width * 0.6f);
				DrawAccount(new Rect(body.x, body.y, w, body.height));
				DrawFiles(new Rect(body.x + w + gap, body.y, body.width - w - gap, body.height));
			}
			launcher.End();
		}

		private static void Heading(Rect r, string title, string note)
		{
			float w = G.Title(r, title, 15);
			if (note != null) G.Line(new Rect(r.x + w + 12f, r.y + 1f, r.width - w - 12f, r.height), note, 12, G.TextDim);
		}

		/// <summary>Whose card it is: name, rank, word, the honors and the deck shown on it.</summary>
		private void DrawAccount(Rect rect)
		{
			G.Panel(rect);
			bool compact = launcher.Compact || rect.height < 500f;
			float pad = compact ? 14f : 32f;

			float barHeight = compact ? 68f : 112f;
			Rect bar = new Rect(rect.x + pad, rect.yMax - barHeight, rect.width - pad * 2f, barHeight);
			// The bar is a shade off the panel (G.FootColor), under a hairline that runs the panel's width.
			G.RoundCorners(new Rect(rect.x, bar.y, rect.width, rect.yMax - bar.y), new Vector4(0f, 0f, 20f, 20f), G.FootColor);
			G.Fill(new Rect(rect.x, bar.y, rect.width, 1.5f), G.Hairline);
			Rect actions = compact ? new Rect(bar.x, bar.y + 10f, bar.width, 48f) : new Rect(bar.x, bar.y + 14f, bar.width, 84f);
			if (!launcher.DrawBusy(actions)) DrawAccountActions(actions, compact);

			bool was = GUI.enabled;
			GUI.enabled = was && ready && !launcher.Busy;
			Rect view = new Rect(rect.x + pad, rect.y + 1f, rect.width - pad - 8f, bar.y - rect.y - 1f);
			float width = Mathf.Min(G.BeginScroll(20, view, ref formScroll, formHeight), rect.width - pad * 2f);
			var col = new G.Column(0f, compact ? 12f : 28f, width);

			Rect head = col.Take(30f, 8f);
			float titleWidth = G.Measure("名片主人", 20, true);
			G.Text(new Rect(head.x, head.y, titleWidth + 4f, head.height), "名片主人", 20, G.TextColor, true);
			string source = "来源 · " + CPStore.SourceLabel;
			G.Tag(new Rect(head.x + titleWidth + 14f, head.y + 3f, G.TagWidth(source, 12, ReSekaiFont.Ui, true), 24f), source, G.OutlineText, G.Accent(0.16f), 12, ReSekaiFont.Ui, true);
			if (!compact)
			{
				const string note = "卡牌、称号、印章、名片素材、歌曲记录、角色等级、区域道具和 MySEKAI 加成都是全满；下面这些没有「满」可言，自己填。";
				float noteWidth = Mathf.Min(width, 680f);
				float noteHeight = G.ParagraphHeight(note, 13, noteWidth);
				Rect n = col.Take(noteHeight, 18f);
				G.Paragraph(new Rect(n.x, n.y, noteWidth, noteHeight), note, 13, G.TextDim);
			}

			const float rankWidth = 120f;
			Rect labels = col.Take(18f, 6f);
			G.Text(labels, "名字", 12, G.TextDim);
			G.Text(new Rect(labels.xMax - rankWidth, labels.y, rankWidth, labels.height), "等级", 12, G.TextDim);
			Rect fields = col.Take(44f, 14f);
			nameInput = G.TextField(new Rect(fields.x, fields.y, fields.width - rankWidth - 16f, 44f), "cp-name", nameInput, 20);
			rankInput = G.TextField(new Rect(fields.xMax - rankWidth, fields.y, rankWidth, 44f), "cp-rank", rankInput, 4, null, ReSekaiIcon.None, ReSekaiFont.Mono);
			G.Text(col.Take(18f, 6f), "简介", 12, G.TextDim);
			wordInput = G.TextField(col.Take(44f, 24f), "cp-word", wordInput, 60);

			Heading(col.Take(24f, 10f), "展示的称号", "填称号 ID；空着就自动选最稀有的");
			if (width >= 520f)
			{
				Rect row = col.Take(88f, 24f);
				float w = (row.width - 20f) / 3f;
				for (int i = 0; i < 3; i++) DrawHonor(new Rect(row.x + i * (w + 10f), row.y, w, row.height), i);
			}
			else
			{
				for (int i = 0; i < 3; i++) DrawHonor(col.Take(88f, i < 2 ? 8f : 24f), i);
			}

			Heading(col.Take(24f, 10f), "卡组", "填卡牌 ID；第 1 张是队长和头像，空着就自动选综合力最高的");
			int perRow = width >= 640f ? 5 : Mathf.Max(2, (int)((width + 10f) / 150f));
			float cardWidth = (width - 10f * (perRow - 1)) / perRow;
			const float cardHeight = 184f;
			int rows = (5 + perRow - 1) / perRow;
			Rect deck = col.Take(rows * cardHeight + (rows - 1) * 10f, 16f);
			for (int i = 0; i < 5; i++)
			{
				DrawDeckCard(new Rect(deck.x + i % perRow * (cardWidth + 10f), deck.y + i / perRow * (cardHeight + 10f), cardWidth, cardHeight), i);
			}
			formHeight = col.Y;
			G.EndScroll();
			GUI.enabled = was;
		}

		private void DrawHonor(Rect r, int i)
		{
			G.Round(r, 14f, G.Raised);
			G.Text(new Rect(r.x + 14f, r.y + 12f, r.width - 120f, 36f), $"称号 {i + 1}", 12, G.TextDim);
			honorInputs[i] = G.TextField(new Rect(r.xMax - 12f - 84f, r.y + 12f, 84f, 36f), HonorFields[i], honorInputs[i], 8, "ID", ReSekaiIcon.None, ReSekaiFont.Mono, true, TextAnchor.MiddleRight, 13);
			if (Event.current.type != EventType.Repaint) return;
			int state = LookupHonor(honorInputs[i], out string name);
			Rect line = new Rect(r.x + 14f, r.y + 54f, r.width - 28f, 24f);
			if (state > 0) G.Line(line, name, 14, G.TextColor, true);
			else G.Line(line, state < 0 ? "没有这个称号" : "自动 · 最稀有的", 14, state < 0 ? G.DangerText : G.TextDim);
		}

		private void DrawDeckCard(Rect r, int i)
		{
			bool leader = i == 0;
			G.Round(r, 14f, G.Raised);
			if (leader) G.RoundOutline(r, 14f, 2f, G.AccentLight);
			Rect art = new Rect(r.x + 10f, r.y + 10f, r.width - 20f, 70f);
			G.Round(art, 10f, G.Ground);
			G.RoundOutline(art, 10f, 1f, G.Hairline);
			ReSekaiIcons.Draw(art, ReSekaiIcon.Image, G.TextFaint, 20f);
			float y = art.yMax + 10f;
			G.Line(new Rect(r.x + 10f, y, r.width - 20f - 70f, 36f), leader ? "队长 · 头像" : $"成员 {i + 1}", 12, leader ? G.OutlineText : G.TextDim, leader);
			deckInputs[i] = G.TextField(new Rect(r.xMax - 10f - 64f, y, 64f, 36f), DeckFields[i], deckInputs[i], 8, "ID", ReSekaiIcon.None, ReSekaiFont.Mono, true, TextAnchor.MiddleRight, 13);
			if (Event.current.type != EventType.Repaint) return;
			y += 44f;
			int state = LookupCard(deckInputs[i], out string who, out string title);
			Rect first = new Rect(r.x + 10f, y, r.width - 20f, 20f), second = new Rect(r.x + 10f, y + 20f, r.width - 20f, 18f);
			if (state > 0)
			{
				G.Line(first, who, 13, G.TextColor, true);
				G.Line(second, title, 12, G.TextDim);
			}
			else if (state < 0)
			{
				G.Line(first, "没有这张卡", 13, G.DangerText);
			}
			else
			{
				G.Line(first, "自动", 13, G.TextDim);
				G.Line(second, "综合力最高的", 12, G.TextFaint);
			}
		}

		private void DrawAccountActions(Rect r, bool compact)
		{
			const float h = 48f;
			var row = new G.Row(r.x, r.xMax, r.center.y - h / 2f, h, 12f);
			bool was = GUI.enabled;
			GUI.enabled = was && ready;
			float enterWidth = G.ButtonWidth("进入名片", ReSekaiIcon.Play, 15, h, null, ReSekaiIcon.None, null, true, compact ? 16f : 26f);
			if (G.Button(row.FromRight(enterWidth), "进入名片", ReSekaiIcon.Play, G.Look.Accent, false, null, null, 15))
			{
				PendingAnotherProfile = null;
				Enter();
			}
			if (CPServer.Available)
			{
				Rect choice = row.FromRight(G.SegmentedWidth(CPServer.Names, 14), 44f);
				int server = G.Segmented(choice, CPServer.Names, (int)CPServer.Current, 14, -1, new[] { "名片按日服显示和导出", "名片按国服的字体和素材显示、导出；第一次会下载约 70 MB" });
				if (server >= 0) SwitchServerAsync((CPServerKind)server).Forget();
			}
			if (G.Button(row.FromRight(compact ? 64f : 78f), "应用", ReSekaiIcon.None, G.Look.Panel, false, "把上面填的写进账号", null, 14, ReSekaiIcon.None, null, true)) ApplyForm();
			const string again = "重新生成全满账号";
			float againWidth = G.ButtonWidth(again, ReSekaiIcon.Refresh, 13, 44f, null, ReSekaiIcon.None, null, false, 14f);
			if (row.Free >= againWidth && G.Button(row.Left(againWidth, 44f), again, ReSekaiIcon.Refresh, G.Look.Line, false, "按最新主数据重新生成；做好的名片保留", null, 13))
			{
				Regenerate();
				LoadFormFromSuite();
				launcher.Status = "已重新生成全满账号（名片保留）";
			}
			GUI.enabled = was;
		}

		/// <summary>Captured files in, cards and the account out.</summary>
		private void DrawFiles(Rect rect)
		{
			G.Panel(rect);
			bool compact = launcher.Compact || rect.height < 440f;
			float pad = compact ? 14f : 24f;
			bool was = GUI.enabled;
			GUI.enabled = was && ready && !launcher.Busy;
			var col = new G.Column(rect.x + pad, rect.y + (compact ? 12f : 26f), rect.width - pad * 2f);

			if (!compact)
			{
				G.Text(col.Take(26f, 8f), "导入", 18, G.TextColor, true);
				string hint = CPAndroidFiles.Active
					? "选择导出的名片，或抓包得到的 suite/user（账号）、user/…/profile（他人名片）文件，JSON 或 msgpack 都行。"
					: "把导出的名片，或抓包得到的 suite/user（账号）、user/…/profile（他人名片）放进导入文件夹，JSON 或 msgpack 都行。";
				float hintHeight = G.ParagraphHeight(hint, 13, col.W);
				G.Paragraph(col.Take(hintHeight, 14f), hint, 13, G.TextDim);
			}
			var open = new G.Row(col.Take(44f, 14f), 8f);
			if (G.Button(open.FromRight(44f), null, ReSekaiIcon.Refresh, G.Look.Panel, false, "重新读取导入文件夹")) RefreshFiles();
			if (CPAndroidFiles.Active)
			{
				if (G.Button(open.Rest(), "选择文件导入", ReSekaiIcon.File, G.Look.Panel, false, null, null, 14, ReSekaiIcon.None, null, true)) PickImportFile();
			}
			else if (G.Button(open.Rest(), "打开导入文件夹", ReSekaiIcon.Folder, G.Look.Panel, false, null, null, 14, ReSekaiIcon.None, null, true)) OpenFolder(CPStore.ImportDir);

			// Export at the bottom.
			float exportHeight = compact ? 58f : 162f;
			Rect export = new Rect(col.X, rect.yMax - exportHeight - (compact ? 8f : 18f), col.W, exportHeight);
			G.Fill(new Rect(export.x, export.y, export.width, 1f), G.Hairline);
			float y = export.y + (compact ? 10f : 22f);
			if (!compact)
			{
				G.Text(new Rect(export.x, y, export.width, 26f), "导出", 18, G.TextColor, true);
				y += 38f;
			}
			float half = (export.width - 10f) / 2f;
			if (G.Button(new Rect(export.x, y, half, 48f), "导出名片", ReSekaiIcon.Upload, G.Look.Panel, false, null, null, 14, ReSekaiIcon.None, null, true)) Export(ExportCards);
			if (G.Button(new Rect(export.x + half + 10f, y, half, 48f), "导出整个账号", ReSekaiIcon.Upload, G.Look.Panel, false, null, null, 14, ReSekaiIcon.None, null, true)) Export(CPStore.ExportSuite);
			if (!compact && CPAndroidFiles.Active)
			{
				// No folder to open on Android: say where the files went.
				string note = ReSekai.ReSekaiWeb.Active
					? "导出的文件和名片图片由浏览器下载保存"
					: CPAndroidFiles.Shared
					? $"导出的文件在 {CPAndroidFiles.ExportFolder}，名片图片在相册 {CPAndroidFiles.PictureFolder}"
					: "导出的文件和名片图片在本程序的 Android/data 文件夹里（见设置页），连电脑可以取出";
				G.Paragraph(new Rect(export.x, y + 58f, export.width, 44f), note, 12, G.TextDim);
			}
			else if (!compact)
			{
				y += 58f;
				var links = new G.Row(export.x - 6f, export.xMax, y, 34f, 4f);
				float a = G.ButtonWidth("打开导出文件夹", ReSekaiIcon.Folder, 13, 34f, null, ReSekaiIcon.None, null, false, 10f);
				float b = G.ButtonWidth("打开截图文件夹", ReSekaiIcon.Folder, 13, 34f, null, ReSekaiIcon.None, null, false, 10f);
				if (G.Button(links.Left(a), "打开导出文件夹", ReSekaiIcon.Folder, G.Look.Ghost, false, null, null, 13)) OpenFolder(CPStore.ExportDir);
				if (links.Free >= b && G.Button(links.Left(b), "打开截图文件夹", ReSekaiIcon.Folder, G.Look.Ghost, false, null, null, 13)) OpenFolder(CPStore.PictureDir);
			}

			// The import folder's files between the two.
			Rect view = new Rect(col.X, col.Y, rect.xMax - col.X - 6f, export.y - col.Y - 14f);
			if (importFiles.Count == 0)
			{
				G.Text(view, CPAndroidFiles.Active ? "还没有选择要导入的文件" : "导入文件夹是空的", 13, G.TextFaint, false, TextAnchor.MiddleCenter);
				GUI.enabled = was;
				return;
			}
			const float pitch = 112f;
			float width = Mathf.Min(G.BeginScroll(21, view, ref filesScroll, filesHeight), col.W);
			string import = null, look = null;
			for (int i = 0; i < importFiles.Count; i++)
			{
				Rect card = new Rect(0f, i * pitch, width, pitch - 10f);
				G.Round(card, 14f, G.Raised);
				ReSekaiIcons.Draw(new Rect(card.x + 12f, card.y + 8f, 20f, 28f), ReSekaiIcon.File, G.TextDim, 17f);
				G.Line(new Rect(card.x + 40f, card.y + 8f, card.width - 52f, 28f), Path.GetFileName(importFiles[i]), 13, G.TextColor, false, TextAnchor.MiddleLeft, ReSekaiFont.Mono);
				float bw = (card.width - 24f - 8f) / 2f;
				if (G.Button(new Rect(card.x + 12f, card.y + 48f, bw, 42f), "导入为账号 / 名片", ReSekaiIcon.None, G.Look.Panel, false, null, null, 13, ReSekaiIcon.None, null, true)) import = importFiles[i];
				if (G.Button(new Rect(card.x + 20f + bw, card.y + 48f, bw, 42f), "作为他人名片查看", ReSekaiIcon.None, G.Look.Line, false, null, null, 13)) look = importFiles[i];
			}
			filesHeight = importFiles.Count * pitch - 10f;
			G.EndScroll();
			GUI.enabled = was;
			if (import != null) ImportAccount(import);
			else if (look != null) ViewAnother(look);
		}

		private static string ExportCards()
		{
			string path = CPStore.ExportCards(out int left);
			return left > 0 ? $"{path}（只有{CPServer.Name(CPServer.Current)}名片，另外 {left} 张{CPServer.Name(1 - CPServer.Current)}的没导出）" : path;
		}

		private void Export(Func<string> export)
		{
			try
			{
				launcher.Status = "已导出 " + export();
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				launcher.Status = "导出失败：" + ex.Message;
			}
		}

		// ------------------------------------------------------------------ settings cards of this app

		private static void DrawFilesCard(ReSekaiLauncher.Sheet s)
		{
			s.Begin("cp-files", "文件", "仅 SekaiCP");
			if (ReSekai.ReSekaiWeb.Active)
			{
				// The page's files are in the browser's storage for this site, nothing a user could open.
				PathRow(s, "账号存档", "浏览器本地存储（只在本网站、本浏览器）", null);
				PathRow(s, "导出 / 截图", "浏览器下载", null);
				s.End();
				return;
			}
			PathRow(s, "账号存档", CPStore.SuitePath, CPStore.RootDir);
			if (CPAndroidFiles.Shared)
			{
				PathRow(s, "导出", CPAndroidFiles.ExportFolder, null);
				PathRow(s, "截图", CPAndroidFiles.PictureFolder + "（相册）", null);
			}
			else
			{
				PathRow(s, "导入 / 导出", CPStore.WorkDir, CPStore.WorkDir);
				PathRow(s, "截图", CPStore.PictureDir, CPStore.PictureDir);
			}
			s.End();
		}

		/// <summary>A path with a button that opens its folder; no button on Android, which can't open one.</summary>
		private static void PathRow(ReSekaiLauncher.Sheet s, string label, string path, string folder)
		{
			Rect r = s.Take(48f, 8f);
			G.Round(r, 12f, G.Raised);
			G.Text(new Rect(r.x + 14f, r.y, 84f, r.height), label, 13, G.TextDim);
			bool button = folder != null && !CPAndroidFiles.Active;
			Rect open = new Rect(r.xMax - 6f - 36f, r.y + 6f, 36f, 36f);
			float end = button ? open.x : r.xMax - 8f;
			G.Line(new Rect(r.x + 104f, r.y, end - r.x - 110f, r.height), path, 12, G.TextColor, false, TextAnchor.MiddleLeft, ReSekaiFont.Mono);
			if (button && G.Button(open, null, ReSekaiIcon.Folder, G.Look.Ghost, false, "打开文件夹")) OpenFolder(folder);
		}

		/// <summary>Editor limits (CPLimits); saved as typed, an entry that isn't a number is ignored.</summary>
		private void DrawLimitsCard(ReSekaiLauncher.Sheet s)
		{
			s.Begin("cp-limits", "名片编辑器上限", "仅 SekaiCP");
			string master = CPCdn.IsReady ? "主数据的值 " + Master.GetMasterConfigToInt("custom_profile_max_place_content_count", 100) : "主数据的值";
			string elementsLabel = $"每张名片最多几个元素（1–{CPLimits.MaxElements}）";
			const string textLabel = "每个文字元素最多几个字（0 = 不限）";
			Rect elementsField, textField;
			if (s.Width >= 420f)
			{
				Rect labels = s.Take(18f, 6f);
				float w = (labels.width - 16f) / 2f;
				G.Line(new Rect(labels.x, labels.y, w, 18f), elementsLabel, 12, G.TextDim);
				G.Line(new Rect(labels.x + w + 16f, labels.y, w, 18f), textLabel, 12, G.TextDim);
				Rect fields = s.Take(44f, 14f);
				elementsField = new Rect(fields.x, fields.y, w, 44f);
				textField = new Rect(fields.x + w + 16f, fields.y, w, 44f);
			}
			else
			{
				s.Label(elementsLabel);
				elementsField = s.Take(44f);
				s.Label(textLabel);
				textField = s.Take(44f, 14f);
			}
			string elements = G.TextField(elementsField, "cp-limit-elements", elementsInput, 3, master, ReSekaiIcon.None, ReSekaiFont.Mono);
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
			string text = G.TextField(textField, "cp-limit-text", textInput, 4, $"原版 {CPLimits.GameTextLimit}", ReSekaiIcon.None, ReSekaiFont.Mono);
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
			Rect warn = s.Take(20f);
			ReSekaiIcons.Draw(new Rect(warn.x, warn.y, 18f, 20f), ReSekaiIcon.Warning, G.WarnColor, 16f);
			G.Line(new Rect(warn.x + 26f, warn.y, warn.width - 26f, 20f), "改完直接生效。超过原版上限做出来的名片，原版游戏不一定认。", 12, G.WarnColor);
			s.End();
		}
	}
}
