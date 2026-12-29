using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Sekai.CustomProfile;
using UnityEngine;
using Sekai;
using Sekai.CPEditor;

namespace ReSekai
{
	/// <summary>
	/// The remote tools. Two levels that can be mixed: card data as JSON (cards, editor get_json/set_json/add/update…,
	/// catalog) and the screen as a person sees and touches it (screenshot, ui, render). Editor changes go through the
	/// game's own edit commands, so the undo button and the save check treat them like the user's.
	/// Picture coordinates: pixels of a picture <c>width</c> wide (default 960), origin top left, as in screenshot.
	/// Card coordinates: the card's own units, origin at its centre, +x right, +y up (editor elements and card JSON).
	/// </summary>
	public sealed partial class ReSekaiRemote
	{
		private const string AgentName = "SekaiCP 名片编辑器";

		private const string McpInstructions = "SekaiCP 名片编辑器（《世界计划》自定义名片）。完整说明（坐标、元素格式、工作流程）请调用 help 工具（同 GET /help）。先调用 status。"
			+ "cards 读写名片数据（JSON），editor 在编辑器里增删改元素（可撤销），ui 像人一样点按、拖动、输入，screenshot 看画面，render 出名片图片，catalog 查素材编号。";

		/// <summary>The touches of the ui tool go through the real input path.</summary>
		static partial void OnCreated(GameObject go)
		{
			go.AddComponent<CPRemoteInput>();
		}

		/// <summary>No badge in the pictures the UI scan takes.</summary>
		static partial void HideBadge(ref bool hide)
		{
			hide |= CPRemoteInput.Capturing;
		}

		private const int DefaultWidth = 960;
		private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		/// <summary>The element lists of a card, in the order of the card format.</summary>
		private static readonly string[] CardLists =
		{
			"generals", "generalBackgrounds", "storyBackgrounds", "standMembers", "cardMembers", "honors", "bondsHonors", "texts",
			"collections", "others", "shapes", "stamps", "characterIcons", "materials", "userInterfaceIcons"
		};

		private readonly List<CPRemoteInput.Item> lastScan = new List<CPRemoteInput.Item>();

		// ------------------------------------------------------------------ tool list

		private static List<Tool> Tools()
		{
			if (tools != null)
			{
				return tools;
			}
			const string widthArg = "\"width\":{\"type\":\"integer\",\"default\":960,\"description\":\"画面坐标按多宽的图片算（同 screenshot 的 width）\"}";
			tools = new List<Tool>
			{
				new Tool { Name = "help", Run = (r, c) => r.Help(c), Schema = Schema("{}"),
					Description = "完整使用说明（同 GET /help）：调用方式、两种坐标、名片 JSON 格式、工作流程、限制。第一次使用先读。" },
				new Tool { Name = "status", Run = (r, c) => r.Status(c), Schema = Schema("{}"),
					Description = "当前状态：在哪个画面（title/cards/editor/viewer…）、打开的对话框、编辑器里的名片（元素数、选中、能否撤销、是否有未保存修改）、下载进度。" },
				new Tool { Name = "screenshot", Run = (r, c) => r.Screenshot(c),
					Schema = Schema("{" + widthArg + ",\"region\":{\"type\":\"string\",\"enum\":[\"screen\",\"card\"],\"default\":\"screen\",\"description\":\"card 只截编辑器里的名片\"},"
						+ "\"ui\":{\"type\":\"boolean\",\"default\":false,\"description\":\"同时返回能点的界面元素（同 ui action=list）\"}}"),
					Description = "截取程序画面（JPG，含界面），和用户看到的一样。HTTP 返回图片地址，MCP 直接返回图片。" },
				new Tool { Name = "ui", Run = (r, c) => r.Ui(c),
					Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"list\",\"tap\",\"double_tap\",\"long_press\",\"drag\",\"pinch\",\"scroll\",\"type\",\"back\"],\"default\":\"list\"},"
						+ "\"target\":{\"description\":\"list 返回的编号，或界面上的文字（取第一个包含它的元素）；和 x、y 二选一\"},"
						+ "\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\",\"description\":\"画面坐标，左上角为原点\"},"
						+ "\"to\":{\"type\":\"array\",\"items\":{\"type\":\"number\"},\"description\":\"drag 的终点 [x,y]\"},"
						+ "\"dx\":{\"type\":\"number\"},\"dy\":{\"type\":\"number\",\"description\":\"drag 的位移，可代替 to\"},"
						+ "\"duration\":{\"type\":\"number\",\"description\":\"秒：long_press 按住多久（默认 1），drag/pinch 移动用多久（默认 0.3/0.4）\"},"
						+ "\"hold\":{\"type\":\"number\",\"default\":0,\"description\":\"drag 开始前先按住几秒\"},"
						+ "\"scale\":{\"type\":\"number\",\"default\":1,\"description\":\"pinch：两指距离变成几倍（放大 >1）\"},"
						+ "\"angle\":{\"type\":\"number\",\"default\":0,\"description\":\"pinch：两指转多少度，正数顺时针\"},"
						+ "\"radius\":{\"type\":\"number\",\"default\":80,\"description\":\"pinch：两指离中心多远（画面像素）\"},"
						+ "\"amount\":{\"type\":\"number\",\"default\":-3,\"description\":\"scroll：滚轮格数，正数向上\"},"
						+ "\"text\":{\"type\":\"string\",\"description\":\"type：要填入的文字（整段替换）\"},\"submit\":{\"type\":\"boolean\",\"default\":true,\"description\":\"type：填完后确认（同回车）\"},"
						+ "\"filter\":{\"type\":\"string\",\"description\":\"list：只要文字或名字包含它的\"},"
						+ "\"wait\":{\"type\":\"number\",\"default\":0.5,\"description\":\"动作后等几秒再返回（等动画）\"},"
						+ "\"shot\":{\"type\":\"boolean\",\"default\":false,\"description\":\"动作后附一张截图\"}," + widthArg + "}"),
					Description = "像人一样操作界面：list 列出现在能点的按钮、开关、输入框、列表（编号、文字、位置）；tap 点按、double_tap、long_press 长按、drag 拖动（列表滚动、在编辑器里拖元素）、"
						+ "pinch 双指缩放/旋转（编辑器里缩放旋转选中的元素）、scroll 滚轮、type 往输入框填字、back 点左上角返回。触摸走游戏本身的输入，和真手指一样。" },
				new Tool { Name = "navigate", Run = (r, c) => r.Navigate(c),
					Schema = Schema("{\"to\":{\"type\":\"string\",\"enum\":[\"title\",\"cards\",\"editor\",\"new_card\"]},"
						+ "\"profile_id\":{\"type\":\"integer\",\"description\":\"名片组 1–10（cards 页上方的标签），默认当前标签\"},"
						+ "\"card_id\":{\"type\":\"integer\",\"description\":\"editor：要打开的名片\"},"
						+ "\"template\":{\"type\":\"integer\",\"default\":0,\"description\":\"new_card：0 空白，1、2… 游戏自带模板\"},"
						+ "\"card\":{\"type\":\"object\",\"description\":\"new_card：用这份名片 JSON 起头（代替 template）\"},"
						+ "\"discard\":{\"type\":\"boolean\",\"default\":false,\"description\":\"离开编辑器时丢弃未保存的修改\"}}", "to"),
					Description = "切换画面并等它加载完：title 开始面板、cards 名片列表、editor 打开某张名片编辑、new_card 新建名片（空白、模板或给定 JSON）。离开有未保存修改的编辑器要 discard=true 或先 editor save。" },
				new Tool { Name = "cards", Run = (r, c) => r.Cards(c),
					Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"list\",\"get\",\"put\",\"delete\",\"copy\",\"convert\",\"reorder\",\"rename_profile\",\"set_profile\"],\"default\":\"list\"},"
						+ "\"profile_id\":{\"type\":\"integer\"},\"card_id\":{\"type\":\"integer\",\"description\":\"put 不给就新建\"},"
						+ "\"card\":{\"type\":\"object\",\"description\":\"put：名片 JSON（格式同 get）\"},"
						+ "\"to_profile_id\":{\"type\":\"integer\",\"description\":\"copy 到哪个名片组，默认同组\"},"
						+ "\"order\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"reorder：card_id 的新顺序\"},"
						+ "\"name\":{\"type\":\"string\",\"description\":\"rename_profile 的新名字\"}}"),
					Description = "直接读写存档里的名片数据（不经过编辑器）：list 名片组和名片、get 名片 JSON、put 写入/新建、delete、copy、convert 把另一个服的名片转换成当前服的（存成新的一张）、reorder 排序、rename_profile 改组名、set_profile 设为展示中的名片组（0 = 不用自定义名片）。"
						+ "编辑器打开时只能 list/get。put 不会重画缩略图：要更新缩略图就在编辑器里打开并 save。" },
				new Tool { Name = "editor", Run = (r, c) => r.EditorTool(c),
					Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"elements\",\"get_json\",\"set_json\",\"add\",\"update\",\"delete\",\"duplicate\",\"layer\",\"select\",\"deselect\",\"undo\",\"redo\",\"revert\",\"save\",\"close\"],\"default\":\"elements\"},"
						+ "\"index\":{\"type\":\"integer\",\"description\":\"元素编号（elements 的 index，1 = 最底层）\"},"
						+ "\"element\":{\"type\":\"object\",\"description\":\"add：{list, …该类字段, position, scale, rotation, visible, lock}，list 如 stamps、texts\"},"
						+ "\"changes\":{\"type\":\"object\",\"description\":\"update：要改的字段，如 {position:[0,100], scale:1.5, rotation:15, text:\\\"…\\\", colorId:3}\"},"
						+ "\"card\":{\"type\":\"object\",\"description\":\"set_json：整张名片 JSON（替换编辑器里的全部元素）\"},"
						+ "\"to\":{\"description\":\"layer：front、back、up、down 或目标编号\"},"
						+ "\"save\":{\"type\":\"boolean\",\"default\":false,\"description\":\"close：先保存\"},\"discard\":{\"type\":\"boolean\",\"default\":false,\"description\":\"close：丢弃未保存的修改\"}," + widthArg + "}"),
					Description = "在打开的编辑器里改名片，和手动编辑一样可撤销：elements 列出元素（编号、类型、数据、位置、在画面上的框）、get_json/set_json 整张名片、add 加元素、update 改位置大小角度或内容、"
						+ "delete、duplicate、layer 调层级、select/deselect、undo/redo、revert 撤销全部、save 保存（会重画缩略图）、close 关闭。" },
				new Tool { Name = "render", Run = (r, c) => r.Render(c),
					Schema = Schema("{\"width\":{\"type\":\"integer\",\"description\":\"图片宽度，默认名片原尺寸\"},\"save\":{\"type\":\"boolean\",\"default\":false,\"description\":\"同时存到用户的图片文件夹（同编辑器里的拍照；安卓 10 起存进相册 Pictures/SekaiCP）\"}}"),
					Description = "用游戏自己的渲染把编辑器里的名片画成 PNG（不含界面和选中框，和保存缩略图、拍照用的是同一条路）。" },
				new Tool { Name = "catalog", Run = (r, c) => r.Catalog(c),
					Schema = Schema("{\"category\":{\"type\":\"string\",\"description\":\"不给就列出所有类别和数量\"},\"query\":{\"type\":\"string\",\"description\":\"名称或编号的一部分\"},"
						+ "\"limit\":{\"type\":\"integer\",\"default\":100},\"offset\":{\"type\":\"integer\",\"default\":0}}"),
					Description = "查素材编号：背景、立绘、卡面、称号、贴纸、形状、图标、字体、颜色等，返回 id 和名称，add 元素时用。" },
				new Tool { Name = "account", Run = (r, c) => r.Account(c),
					Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"export_cards\",\"export_account\",\"import\",\"limits\",\"server\",\"answer\"]},"
						+ "\"file\":{\"type\":\"string\",\"description\":\"import：导入文件夹里的文件名，不给就列出可选文件\"},"
						+ "\"server\":{\"type\":\"string\",\"enum\":[\"jp\",\"cn\"],\"description\":\"server：切到哪个服；import：文件里的名片是哪个服的（默认当前服）\"},"
						+ "\"index\":{\"type\":\"integer\",\"description\":\"answer：按第几个按钮，从 0 数\"},"
						+ "\"elements\":{\"type\":\"integer\",\"description\":\"limits：每张名片最多几个元素，0 = 主数据的值\"},"
						+ "\"text\":{\"type\":\"integer\",\"description\":\"limits：每个文字元素最多几个字，-1 = 原版，0 = 不限\"}}", "action"),
					Description = "账号和文件：export_cards/export_account 导出到用户的导出文件夹（安卓 10 起是 Download/SekaiCP），import 从导入文件夹导入（要在 title 画面），limits 查看或修改编辑器上限（同设置页），server 查看或切换日服/国服（切换要在 title 画面），answer 回答弹出的提问（status 的 question）。" },
			};
			return tools;
		}

		// ------------------------------------------------------------------ where are we

		private static string SceneName() => UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

		private static bool OnTitle() => CPBootDashboard.Current != null;

		/// <summary>title, cards, editor, viewer, template, loading or other.</summary>
		private static string ScreenName()
		{
			if (OnTitle())
			{
				return "title";
			}
			if (!ScreenManager.ExistsInstance)
			{
				return "loading";
			}
			if (FindObjectOfType<ScreenLayerCustomProfileCardEditor>() != null)
			{
				return "editor";
			}
			if (FindObjectOfType<ScreenLayerCustomProfileViewer>() != null)
			{
				return "viewer";
			}
			if (FindObjectOfType<ScreenLayerCustomProfileSelectTemplateLayout>() != null)
			{
				return "template";
			}
			if (FindObjectOfType<ScreenLayerCustomProfileSelect>() != null)
			{
				return "cards";
			}
			return "other";
		}

		/// <summary>Open dialogs and sub windows, by type name.</summary>
		private static JArray Dialogs()
		{
			var names = new SortedSet<string>();
			foreach (MonoBehaviour b in FindObjectsOfType<MonoBehaviour>())
			{
				string n = b.GetType().Name;
				if (b.isActiveAndEnabled && (n.EndsWith("Dialog", StringComparison.Ordinal) || n.EndsWith("SubWindow", StringComparison.Ordinal)))
				{
					names.Add(n);
				}
			}
			return new JArray(names.Cast<object>().ToArray());
		}

		private static ScreenLayerCustomProfileCardEditor Editor()
		{
			ScreenLayerCustomProfileCardEditor editor = FindObjectOfType<ScreenLayerCustomProfileCardEditor>();
			return editor != null && editor.ScreenLayerState == ScreenLayer.State.Playing ? editor : null;
		}

		private static ScreenLayerCustomProfileCardEditor ReadyEditor()
		{
			ScreenLayerCustomProfileCardEditor editor = Editor();
			if (editor == null)
			{
				throw new InvalidOperationException("编辑器没有打开或还在加载（navigate to=editor 或 new_card；status 看 screen）");
			}
			if (editor.IsSaving)
			{
				throw new InvalidOperationException("正在保存，请稍后再试");
			}
			return editor;
		}

		private static ScreenLayerCustomProfileSelect CardList()
		{
			ScreenLayerCustomProfileSelect select = FindObjectOfType<ScreenLayerCustomProfileSelect>();
			return select != null && select.ScreenLayerState == ScreenLayer.State.Playing ? select : null;
		}

		private static object Field(object o, string name)
		{
			FieldInfo f = o.GetType().GetField(name, Any) ?? throw new MissingFieldException(o.GetType().Name, name);
			return f.GetValue(o);
		}

		private static object Invoke(object o, string name, params object[] args)
		{
			MethodInfo m = o.GetType().GetMethod(name, Any) ?? throw new MissingMethodException(o.GetType().Name, name);
			return m.Invoke(o, args);
		}

		private static ProfileCardView CardView(ScreenLayerCustomProfileCardEditor editor) => (ProfileCardView)Field(editor, "profileCardView");

		private static EditCommandController Commands(ScreenLayerCustomProfileCardEditor editor) => (EditCommandController)Field(editor, "commandController");

		/// <summary>Unsaved changes, as the editor's own back check decides.</summary>
		private static bool Dirty(ScreenLayerCustomProfileCardEditor editor) =>
			CustomProfileUtility.ExistDiffCardData((ProfileCardData)Field(editor, "profileCardData"), editor.BuildCardData());

		// ------------------------------------------------------------------ coordinates

		private static float PictureHeight(int width) => Mathf.Round(width * (float)Screen.height / Screen.width);

		/// <summary>Screen rect (origin bottom left) to [x, y, w, h] in picture pixels (origin top left).</summary>
		private static JArray PictureRect(Rect r, int width)
		{
			float k = (float)width / Screen.width;
			return new JArray(Mathf.Round(r.xMin * k), Mathf.Round((Screen.height - r.yMax) * k), Mathf.Round(r.width * k), Mathf.Round(r.height * k));
		}

		private static Vector2 ScreenPoint(float x, float y, int width)
		{
			float k = Screen.width / (float)width;
			return new Vector2(x * k, Screen.height - y * k);
		}

		private static int Width(Call c) => Mathf.Clamp((int?)c.Args["width"] ?? DefaultWidth, 160, 3840);

		// ------------------------------------------------------------------ status, screenshot

		private IEnumerator Status(Call c)
		{
			AssetBundleManager bundles = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			var o = new JObject
			{
				["app"] = "SekaiCP " + appVersion,
				["update"] = ReSekaiUpdate.ToJson(),
				["screen"] = ScreenName(),
				["scene"] = SceneName(),
				["server"] = CPServer.IsCn ? "cn" : "jp",
				["question"] = CPServerPrompt.Question,
				["dialogs"] = Dialogs(),
				["ready"] = OnTitle() ? CPBootDashboard.Current.IsReady : ScreenManager.ExistsInstance && !ScreenManager.Instance.IsUILayerWorking,
				["window"] = new JArray(Screen.width, Screen.height),
				["focused"] = Application.isFocused,
				["downloading"] = bundles != null ? bundles.OnDemandCount : 0,
				["converting"] = ReSekaiBundlePatcher.PreparingCount,
				["longest_frame"] = Math.Round(longestFrame, 2)
			};
			longestFrame = 0f;
			if (CPStore.Suite != null)
			{
				o["active_profile"] = CustomProfileUtility.SettingProfileId;
			}
			ScreenLayerCustomProfileSelect select = CardList();
			if (select != null)
			{
				o["cards_tab"] = (int)Field(select, "selectedProfileId");
			}
			ScreenLayerCustomProfileCardEditor editor = Editor();
			if (editor != null)
			{
				EditCommandController commands = Commands(editor);
				List<ProfileContentViewBase> contents = editor.GetSortedAllValidContents();
				Vector2 size = editor.ProfileCardRectTransform.sizeDelta;
				o["editor"] = new JObject
				{
					["profile_id"] = editor.BootData?.ProfileId,
					["card_id"] = editor.BootData?.CardId,
					["elements"] = contents.Count,
					["max_elements"] = CustomProfileUtility.MaxPlaceContentCount,
					["selected"] = editor.EditTarget != null && contents.Contains(editor.EditTarget) ? contents.IndexOf(editor.EditTarget) + 1 : 0,
					["can_undo"] = commands.CanUndo,
					["can_redo"] = commands.CanRedo,
					["unsaved"] = Dirty(editor),
					["saving"] = editor.IsSaving,
					["card_size"] = new JArray(Mathf.Round(size.x), Mathf.Round(size.y))
				};
			}
			c.Json(o);
			yield break;
		}

		private IEnumerator Screenshot(Call c)
		{
			int width = Width(c);
			string region = (string)c.Args["region"] ?? "screen";
			Rect? rect = null;
			if (region == "card")
			{
				rect = CPRemoteInput.ScreenRectOf(ReadyEditor().ProfileCardRectTransform);
			}
			else if (region != "screen")
			{
				throw new ArgumentException("region 只能是 screen 或 card");
			}
			byte[] jpg = null;
			int w = 0, h = 0;
			yield return CPRemoteInput.Capture(width, rect, (data, pw, ph) =>
			{
				jpg = data;
				w = pw;
				h = ph;
			});
			if (jpg == null)
			{
				throw new InvalidOperationException("截图失败（窗口最小化或用户会话断开时画不出来）");
			}
			c.Image(jpg);
			var o = new JObject { ["width"] = w, ["height"] = h, ["screen"] = ScreenName(), ["dialogs"] = Dialogs() };
			if (rect == null && ((bool?)c.Args["ui"] ?? false))
			{
				o["ui"] = ScanJson(width, null);
			}
			c.Json(o);
		}

		// ------------------------------------------------------------------ ui

		private JArray ScanJson(int width, string filter)
		{
			lastScan.Clear();
			lastScan.AddRange(CPRemoteInput.Scan());
			var items = new JArray();
			for (int i = 0; i < lastScan.Count; i++)
			{
				CPRemoteInput.Item item = lastScan[i];
				string name = item.Target.gameObject.name;
				if (!string.IsNullOrEmpty(filter) && item.Text.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 && name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
				{
					continue;
				}
				var o = new JObject { ["id"] = i + 1, ["kind"] = item.Kind, ["text"] = item.Text, ["name"] = name, ["rect"] = PictureRect(item.ScreenRect, width) };
				if (item.Target is UnityEngine.UI.Toggle toggle)
				{
					o["on"] = toggle.isOn;
				}
				items.Add(o);
			}
			return items;
		}

		/// <summary>The point to touch: x/y, or the centre of <c>target</c> (an id from the last list, or text on screen).</summary>
		private Vector2 TouchPoint(Call c, int width, out Component target)
		{
			target = null;
			JToken t = c.Args["target"];
			if (t != null && t.Type != JTokenType.Null)
			{
				if (t.Type == JTokenType.Integer)
				{
					int id = (int)t;
					if (id < 1 || id > lastScan.Count || lastScan[id - 1].Target == null || !lastScan[id - 1].Target.gameObject.activeInHierarchy)
					{
						throw new ArgumentException($"没有编号 {id} 的元素（编号来自最近一次 ui list，画面变了就重新 list）");
					}
					target = lastScan[id - 1].Target;
				}
				else
				{
					string text = t.ToString();
					List<CPRemoteInput.Item> found = CPRemoteInput.Scan();
					CPRemoteInput.Item hit = found.FirstOrDefault(i => i.Text == text)
						?? found.FirstOrDefault(i => i.Text.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
						?? found.FirstOrDefault(i => i.Target.gameObject.name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
					if (hit == null)
					{
						throw new ArgumentException($"画面上没有能点的“{text}”（ui list 看现有元素）");
					}
					target = hit.Target;
				}
				return CPRemoteInput.ScreenRectOf((RectTransform)target.transform).center;
			}
			if (c.Args["x"] == null || c.Args["y"] == null)
			{
				throw new ArgumentException("要给 target，或者 x 和 y（画面坐标）");
			}
			return ScreenPoint((float)c.Args["x"], (float)c.Args["y"], width);
		}

		private IEnumerator Ui(Call c)
		{
			string action = (string)c.Args["action"] ?? "list";
			int width = Width(c);
			if (action == "list")
			{
				c.Json(new JObject { ["width"] = width, ["height"] = PictureHeight(width), ["screen"] = ScreenName(), ["dialogs"] = Dialogs(), ["items"] = ScanJson(width, (string)c.Args["filter"]) });
				yield break;
			}
			CPRemoteInput input = CPRemoteInput.Instance;
			if (input == null)
			{
				throw new InvalidOperationException("输入模块没有启动");
			}
			if (OnTitle())
			{
				throw new InvalidOperationException("开始面板不是游戏界面，不能点：用 navigate to=cards 进入名片，用 account 导入导出");
			}
			float k = Screen.width / (float)width;
			Vector2 p;
			Component target;
			switch (action)
			{
			case "tap":
				p = TouchPoint(c, width, out _);
				yield return input.Tap(p);
				break;
			case "double_tap":
				p = TouchPoint(c, width, out _);
				yield return input.Tap(p, 2);
				break;
			case "long_press":
				p = TouchPoint(c, width, out _);
				yield return input.Hold(p, Mathf.Clamp((float?)c.Args["duration"] ?? 1f, 0.1f, 10f));
				break;
			case "drag":
			{
				p = TouchPoint(c, width, out _);
				Vector2 to;
				if (c.Args["to"] is JArray end && end.Count == 2)
				{
					to = ScreenPoint((float)end[0], (float)end[1], width);
				}
				else if (c.Args["dx"] != null || c.Args["dy"] != null)
				{
					to = p + new Vector2(((float?)c.Args["dx"] ?? 0f) * k, -((float?)c.Args["dy"] ?? 0f) * k);
				}
				else
				{
					throw new ArgumentException("drag 要给 to:[x,y] 或 dx/dy");
				}
				yield return input.Drag(p, to, Mathf.Clamp((float?)c.Args["duration"] ?? 0.3f, 0f, 10f), Mathf.Clamp((float?)c.Args["hold"] ?? 0f, 0f, 5f));
				break;
			}
			case "pinch":
				p = TouchPoint(c, width, out _);
				// Picture angles turn clockwise; the screen's y axis points up, so the screen angle is the opposite.
				yield return input.Pinch(p, Mathf.Max(10f, ((float?)c.Args["radius"] ?? 80f) * k), Mathf.Clamp((float?)c.Args["scale"] ?? 1f, 0.05f, 20f),
					-((float?)c.Args["angle"] ?? 0f), Mathf.Clamp((float?)c.Args["duration"] ?? 0.4f, 0f, 10f));
				break;
			case "scroll":
				p = TouchPoint(c, width, out _);
				yield return input.Wheel(p, Mathf.Clamp((float?)c.Args["amount"] ?? -3f, -50f, 50f));
				break;
			case "type":
			{
				string text = (string)c.Args["text"] ?? throw new ArgumentException("type 要给 text");
				target = null;
				if (c.Args["target"] != null || c.Args["x"] != null)
				{
					// Touch the field first, as a person would; the field opens for editing.
					p = TouchPoint(c, width, out target);
					yield return input.Tap(p);
					yield return null;
				}
				GameObject selected = UnityEngine.EventSystems.EventSystem.current != null ? UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject : null;
				TMPro.TMP_InputField tmp = (target as TMPro.TMP_InputField) ?? (selected != null ? selected.GetComponent<TMPro.TMP_InputField>() : null);
				UnityEngine.UI.InputField legacy = (target as UnityEngine.UI.InputField) ?? (selected != null ? selected.GetComponent<UnityEngine.UI.InputField>() : null);
				bool submit = (bool?)c.Args["submit"] ?? true;
				if (tmp != null)
				{
					tmp.text = text;
					if (submit)
					{
						tmp.onEndEdit.Invoke(tmp.text);
						tmp.onSubmit.Invoke(tmp.text);
						tmp.DeactivateInputField();
					}
				}
				else if (legacy != null)
				{
					legacy.text = text;
					if (submit)
					{
						legacy.onEndEdit.Invoke(legacy.text);
						legacy.DeactivateInputField();
					}
				}
				else
				{
					throw new InvalidOperationException("没有选中的输入框：给 target（输入框的编号或文字），或先 tap 它");
				}
				break;
			}
			case "back":
			{
				// The header registers its back button for the Android back key; otherwise look for one by name.
				Component back = ScreenManager.ExistsInstance ? ScreenManager.Instance.BackKeyChecker?.BackButton : null;
				if (back == null || !((MonoBehaviour)back).isActiveAndEnabled)
				{
					back = CPRemoteInput.Scan().FirstOrDefault(i => i.Target.gameObject.name.IndexOf("back", StringComparison.OrdinalIgnoreCase) >= 0)?.Target;
				}
				if (back == null)
				{
					throw new InvalidOperationException("这个画面没有返回按钮（对话框请点它自己的按钮）");
				}
				yield return input.Tap(CPRemoteInput.ScreenRectOf((RectTransform)back.transform).center);
				break;
			}
			default:
				throw new ArgumentException("不认识的 action：" + action);
			}
			float wait = Mathf.Clamp((float?)c.Args["wait"] ?? 0.5f, 0f, 10f);
			float until = Time.unscaledTime + wait;
			while (Time.unscaledTime < until)
			{
				yield return null;
			}
			var o = new JObject { ["done"] = action, ["screen"] = ScreenName(), ["dialogs"] = Dialogs() };
			if ((bool?)c.Args["shot"] ?? false)
			{
				byte[] jpg = null;
				yield return CPRemoteInput.Capture(width, null, (data, pw, ph) => jpg = data);
				if (jpg != null)
				{
					c.Image(jpg);
				}
			}
			c.Json(o);
		}

		// ------------------------------------------------------------------ navigate

		private static IEnumerator<object> WaitFor(Func<bool> done, float seconds, string what)
		{
			float end = Time.unscaledTime + seconds;
			while (!done())
			{
				if (Time.unscaledTime > end)
				{
					throw new TimeoutException($"等了 {seconds:0} 秒{what}还没好（status 看下载进度，可以再调用一次）");
				}
				yield return null;
			}
		}

		private IEnumerator Navigate(Call c)
		{
			string to = (string)c.Args["to"] ?? throw new ArgumentException("to 必填：title、cards、editor、new_card");
			bool discard = (bool?)c.Args["discard"] ?? false;
			if (to == "title")
			{
				if (!OnTitle())
				{
					LeaveEditorCheck(discard);
					CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
					IEnumerator<object> wait = WaitFor(() => OnTitle(), 60f, "开始面板");
					while (wait.MoveNext())
					{
						yield return wait.Current;
					}
				}
				c.Json(new JObject { ["screen"] = ScreenName() });
				yield break;
			}
			if (to != "cards" && to != "editor" && to != "new_card")
			{
				throw new ArgumentException("to 只能是 title、cards、editor、new_card");
			}
			// Every route goes through the card list first.
			if (OnTitle())
			{
				string why = CPBootDashboard.Current.RemoteEnter();
				if (why != null)
				{
					throw new InvalidOperationException(why);
				}
			}
			else
			{
				for (int guard = 0; guard < 4; guard++)
				{
					string screen = ScreenName();
					if (screen != "editor" && screen != "viewer" && screen != "template")
					{
						break;
					}
					if (screen == "editor")
					{
						LeaveEditorCheck(discard);
						IEnumerator<object> back = BackFromEditor();
						while (back.MoveNext())
						{
							yield return back.Current;
						}
					}
					else
					{
						ScreenManager.Instance.BackUIScreen();
					}
					IEnumerator<object> settle = WaitFor(() => !ScreenManager.Instance.IsUILayerWorking && ScreenName() != screen, 30f, "画面切换");
					while (settle.MoveNext())
					{
						yield return settle.Current;
					}
				}
			}
			IEnumerator<object> list = WaitFor(() => CardList() != null && !ScreenManager.Instance.IsUILayerWorking, 90f, "名片列表");
			while (list.MoveNext())
			{
				yield return list.Current;
			}
			ScreenLayerCustomProfileSelect select = CardList();
			if (to == "cards")
			{
				int? tab = (int?)c.Args["profile_id"];
				if (tab != null)
				{
					SelectTab(select, ProfileArg(tab.Value));
					yield return null;
				}
				c.Json(new JObject { ["screen"] = ScreenName(), ["cards_tab"] = (int)Field(select, "selectedProfileId") });
				yield break;
			}
			int profileId = ProfileArg((int?)c.Args["profile_id"] ?? (int)Field(select, "selectedProfileId"));
			List<UserCustomProfileCard> cards = CPStore.Suite.userCustomProfileCards.Where(x => x.customProfileId == profileId).OrderBy(x => x.seq).ToList();
			ScreenLayerCustomProfileCardEditor.BootArgs args;
			if (to == "editor")
			{
				int cardId = (int?)c.Args["card_id"] ?? throw new ArgumentException("editor 要给 card_id（cards action=list 查）");
				int seq = cards.FindIndex(x => x.customProfileCardId == cardId) + 1;
				if (seq <= 0)
				{
					throw new ArgumentException($"名片组 {profileId} 里没有名片 {cardId}");
				}
				args = new ScreenLayerCustomProfileCardEditor.BootArgs(profileId, cardId, seq);
			}
			else
			{
				if (cards.Count >= CPStore.MaxCardCount)
				{
					throw new InvalidOperationException($"名片组 {profileId} 已经有 {cards.Count} 张");
				}
				ProfileCardData reference;
				if (c.Args["card"] is JObject json)
				{
					reference = CardFromJson(json);
				}
				else
				{
					int template = (int?)c.Args["template"] ?? 0;
					List<ProfileTemplateLayoutData.Unit> units = CustomProfileUtility.ReadTemplateLayoutData()?.units ?? new List<ProfileTemplateLayoutData.Unit>();
					if (template < 0 || template > units.Count)
					{
						throw new ArgumentException($"template 只能是 0（空白）到 {units.Count}");
					}
					reference = template == 0 ? new ProfileCardData() : new ProfileCardData(units[template - 1].card);
				}
				int cardId = 1;
				while (cards.Any(x => x.customProfileCardId == cardId))
				{
					cardId++;
				}
				args = new ScreenLayerCustomProfileCardEditor.BootArgs(profileId, cardId, cards.Count + 1, reference);
			}
			if ((int)Field(select, "selectedProfileId") != profileId)
			{
				SelectTab(select, profileId);
				yield return null;
			}
			ScreenManager.Instance.BootArgObject = args;
			ScreenManager.Instance.PushUIScreen(MenuScreenType.CustomProfileCardEditor);
			if (to == "new_card")
			{
				ScreenManager.Instance.OnBackUIScreenOverride = null;
			}
			IEnumerator<object> open = WaitFor(() => Editor() != null && !ScreenManager.Instance.IsUILayerWorking, 120f, "编辑器");
			while (open.MoveNext())
			{
				yield return open.Current;
			}
			// The editor builds its elements after it starts; give the last ones a moment to load.
			for (int i = 0; i < 10; i++)
			{
				yield return null;
			}
			c.Json(new JObject { ["screen"] = ScreenName(), ["profile_id"] = args.ProfileId, ["card_id"] = args.CardId, ["elements"] = Editor()?.GetSortedAllValidContents().Count });
		}

		private static int ProfileArg(int profileId)
		{
			if (profileId < 1 || profileId > 10)
			{
				throw new ArgumentException("profile_id 是 1–10");
			}
			return profileId;
		}

		private static void SelectTab(ScreenLayerCustomProfileSelect select, int profileId)
		{
			Invoke(select, "OnSelectTabList", profileId - 1);
			Invoke(select, "OnUpdateTabList");
		}

		private static void LeaveEditorCheck(bool discard)
		{
			ScreenLayerCustomProfileCardEditor editor = Editor();
			if (editor != null && !discard && Dirty(editor))
			{
				throw new InvalidOperationException("编辑器里有未保存的修改：先 editor action=save，或加 discard=true 丢弃");
			}
		}

		/// <summary>
		/// The editor's back button. With unsaved changes the editor asks first; the caller has passed
		/// <see cref="LeaveEditorCheck"/>, so this answers 保存しないで戻る, as a person would.
		/// </summary>
		private static IEnumerator<object> BackFromEditor()
		{
			ScreenLayerCustomProfileCardEditor editor = Editor();
			bool asks = editor != null && Dirty(editor);
			ScreenManager.Instance.BackUIScreen();
			if (!asks)
			{
				yield break;
			}
			CustomProfileCheckSaveDialog dialog = null;
			IEnumerator<object> open = WaitFor(() => (dialog = FindObjectOfType<CustomProfileCheckSaveDialog>()) != null && dialog.CurrentState == DialogState.Show, 10f, "保存确认");
			while (open.MoveNext())
			{
				yield return open.Current;
			}
			((Sekai.UI.CustomButton)Field(dialog, "notSaveButton")).onClick.Invoke();
		}

		// ------------------------------------------------------------------ card data

		private static JObject CardJson(ProfileCardData data) => JObject.Parse(CPStore.ToJson(data));

		/// <summary>Card JSON (any subset of the lists) to the game's card; missing lists become empty.</summary>
		internal static ProfileCardData CardFromJson(JObject json)
		{
			var full = new JObject { ["version"] = (int?)json["version"] ?? ProfileCardData.DATA_VERSION };
			foreach (string list in CardLists)
			{
				JToken items = json[list];
				if (items != null && items.Type != JTokenType.Null && !(items is JArray))
				{
					throw new ArgumentException($"{list} 要是数组");
				}
				full[list] = items as JArray ?? new JArray();
			}
			foreach (JProperty p in json.Properties())
			{
				if (p.Name != "version" && !CardLists.Contains(p.Name))
				{
					throw new ArgumentException($"名片 JSON 里没有 {p.Name} 这一项；可用：{string.Join("、", CardLists)}");
				}
			}
			try
			{
				return CP.BinarySerializer.Deserialize<ProfileCardData>(CPStore.JsonToMsgpack(full.ToString(Newtonsoft.Json.Formatting.None)));
			}
			catch (Exception ex)
			{
				throw new ArgumentException("名片 JSON 读不进去（字段类型不对？）：" + ex.Message);
			}
		}

		private static void RefreshCardList()
		{
			ScreenLayerCustomProfileSelect select = CardList();
			if (select != null)
			{
				Invoke(select, "OnUpdateReorderableList", (int)Field(select, "selectedProfileId"), false);
			}
		}

		private IEnumerator Cards(Call c)
		{
			string action = (string)c.Args["action"] ?? "list";
			SuiteUser suite = CPStore.Suite ?? throw new InvalidOperationException("数据尚未同步完成，请在 status 的 ready 为 true 后再试");
			if (action != "list" && action != "get" && FindObjectOfType<ScreenLayerCustomProfileCardEditor>() != null)
			{
				throw new InvalidOperationException("编辑器打开时只能读：先 editor action=close");
			}
			switch (action)
			{
			case "list":
			{
				var profiles = new JArray();
				for (int id = 1; id <= 10; id++)
				{
					UserCustomProfile profile = suite.userCustomProfiles?.FirstOrDefault(p => p.customProfileId == id);
					List<UserCustomProfileCard> cards = suite.userCustomProfileCards.Where(x => x.customProfileId == id).OrderBy(x => x.seq).ToList();
					if (profile == null && cards.Count == 0)
					{
						continue;
					}
					profiles.Add(new JObject
					{
						["profile_id"] = id,
						["name"] = profile?.name ?? string.Empty,
						["cards"] = new JArray(cards.Select(x => new JObject
						{
							["card_id"] = x.customProfileCardId,
							["seq"] = x.seq,
							["server"] = CPServer.Of(id, x.customProfileCardId) == CPServerKind.Cn ? "cn" : "jp",
							["elements"] = x.customProfileCard?.ContentCount ?? 0
						}))
					});
				}
				c.Json(new JObject { ["active_profile"] = CustomProfileUtility.SettingProfileId, ["profiles"] = profiles });
				yield break;
			}
			case "get":
				c.Json(CardJson(FindCard(suite, c).customProfileCard ?? new ProfileCardData()));
				yield break;
			case "put":
			{
				int profileId = ProfileArg((int?)c.Args["profile_id"] ?? throw new ArgumentException("put 要给 profile_id"));
				JObject json = c.Args["card"] as JObject ?? throw new ArgumentException("put 要给 card（名片 JSON）");
				ProfileCardData data = CardFromJson(json);
				int cardId = (int?)c.Args["card_id"] ?? NextCardId(suite, profileId);
				CPServerKind server = suite.userCustomProfileCards.Any(x => x.customProfileId == profileId && x.customProfileCardId == cardId) ? CPServer.Of(profileId, cardId) : CPServer.Current;
				CPStore.SaveCard(profileId, cardId, data, null);
				CPServer.SetOf(profileId, cardId, server);
				RefreshCardList();
				c.Json(new JObject { ["profile_id"] = profileId, ["card_id"] = cardId, ["elements"] = data.ContentCount });
				yield break;
			}
			case "delete":
			{
				UserCustomProfileCard card = FindCard(suite, c);
				CPStore.DeleteCard(card.customProfileId, card.customProfileCardId);
				RefreshCardList();
				c.Text($"已删除名片组 {card.customProfileId} 的名片 {card.customProfileCardId}");
				yield break;
			}
			case "copy":
			{
				UserCustomProfileCard card = FindCard(suite, c);
				int toProfile = ProfileArg((int?)c.Args["to_profile_id"] ?? card.customProfileId);
				int cardId = NextCardId(suite, toProfile);
				ProfileCardData data = new ProfileCardData(card.customProfileCard ?? new ProfileCardData());
				CPServerKind server = CPServer.Of(card.customProfileId, card.customProfileCardId);
				CPStore.SaveCard(toProfile, cardId, data, null);
				CPServer.SetOf(toProfile, cardId, server);
				RefreshCardList();
				c.Json(new JObject { ["profile_id"] = toProfile, ["card_id"] = cardId });
				yield break;
			}
			case "convert":
			{
				UserCustomProfileCard card = FindCard(suite, c);
				if (CPServer.Of(card.customProfileId, card.customProfileCardId) == CPServer.Current)
				{
					throw new InvalidOperationException($"这张已经是{CPServer.Name(CPServer.Current)}的名片；要转到另一个服，先在开始面板用 account action=server 切换");
				}
				if (!CPServer.CnReady)
				{
					UniTask prepare = CPServer.PrepareCnAsync(null, null, CancellationToken.None).Preserve();
					while (!prepare.Status.IsCompleted())
					{
						yield return null;
					}
					prepare.GetAwaiter().GetResult();
				}
				ProfileCardData data = CPConvert.Convert(card.customProfileCard ?? new ProfileCardData(), CPServer.Current, out CPConvert.Report report);
				int cardId = NextCardId(suite, card.customProfileId);
				CPStore.SaveCard(card.customProfileId, cardId, data, null);
				RefreshCardList();
				c.Json(new JObject { ["profile_id"] = card.customProfileId, ["card_id"] = cardId, ["elements"] = data.ContentCount, ["note"] = report.ToString() });
				yield break;
			}
			case "reorder":
			{
				int profileId = ProfileArg((int?)c.Args["profile_id"] ?? throw new ArgumentException("reorder 要给 profile_id"));
				JArray order = c.Args["order"] as JArray ?? throw new ArgumentException("reorder 要给 order：[card_id, …]");
				List<int> have = suite.userCustomProfileCards.Where(x => x.customProfileId == profileId).Select(x => x.customProfileCardId).OrderBy(x => x).ToList();
				List<int> wanted = order.Select(x => (int)x).ToList();
				if (!wanted.OrderBy(x => x).SequenceEqual(have))
				{
					throw new ArgumentException($"order 要正好包含这组的全部名片：{string.Join(",", have)}");
				}
				CPStore.ReorderCards(profileId, wanted.Select((id, i) => new UserCustomProfileCardOrder { customProfileId = profileId, customProfileCardId = id, seq = i + 1 }).ToList());
				RefreshCardList();
				c.Text("已排序");
				yield break;
			}
			case "rename_profile":
			{
				int profileId = ProfileArg((int?)c.Args["profile_id"] ?? throw new ArgumentException("rename_profile 要给 profile_id"));
				CPStore.ChangeProfileName(profileId, (string)c.Args["name"] ?? throw new ArgumentException("rename_profile 要给 name"));
				RefreshCardList();
				c.Text("已改名");
				yield break;
			}
			case "set_profile":
			{
				int profileId = (int?)c.Args["profile_id"] ?? throw new ArgumentException("set_profile 要给 profile_id（0 = 不用自定义名片）");
				if (profileId != 0)
				{
					ProfileArg(profileId);
				}
				CPStore.SetProfile(profileId);
				RefreshCardList();
				c.Text(profileId == 0 ? "已改回普通名片" : $"展示名片组 {profileId}");
				yield break;
			}
			default:
				throw new ArgumentException("不认识的 action：" + action);
			}
		}

		private static UserCustomProfileCard FindCard(SuiteUser suite, Call c)
		{
			int profileId = (int?)c.Args["profile_id"] ?? throw new ArgumentException("要给 profile_id 和 card_id（cards action=list 查）");
			int cardId = (int?)c.Args["card_id"] ?? throw new ArgumentException("要给 card_id");
			return suite.userCustomProfileCards.FirstOrDefault(x => x.customProfileId == profileId && x.customProfileCardId == cardId)
				?? throw new FileNotFoundException($"名片组 {profileId} 里没有名片 {cardId}");
		}

		private static int NextCardId(SuiteUser suite, int profileId)
		{
			int id = 1;
			while (suite.userCustomProfileCards.Any(x => x.customProfileId == profileId && x.customProfileCardId == id))
			{
				id++;
			}
			return id;
		}

		// ------------------------------------------------------------------ editor

		/// <summary>The card's elements from bottom to top, with their list name, data and view.</summary>
		private static List<(ProfileContentViewBase view, string list, JObject data)> Elements(ScreenLayerCustomProfileCardEditor editor)
		{
			JObject json = CardJson(editor.BuildCardData());
			ProfileCardView view = CardView(editor);
			var result = new List<(ProfileContentViewBase view, string list, JObject data)>();
			foreach (string list in CardLists)
			{
				if (!(json[list] is JArray items))
				{
					continue;
				}
				foreach (JObject item in items.OfType<JObject>())
				{
					int layer = (int?)item["objectData"]?["layer"] ?? -1;
					result.Add((layer >= 0 ? view.GetContentFromLayer(layer) : null, list, item));
				}
			}
			result.Sort((a, b) => ((int?)a.data["objectData"]?["layer"] ?? 0).CompareTo((int?)b.data["objectData"]?["layer"] ?? 0));
			return result;
		}

		private static JObject Describe(int index, (ProfileContentViewBase view, string list, JObject data) e, ScreenLayerCustomProfileCardEditor editor, int width)
		{
			JObject od = e.data["objectData"] as JObject ?? new JObject();
			var fields = (JObject)e.data.DeepClone();
			fields.Remove("objectData");
			float rx = (float?)od["rotation"]?["x"] ?? 0f, ry = (float?)od["rotation"]?["y"] ?? 0f, rz = (float?)od["rotation"]?["z"] ?? 0f, rw = (float?)od["rotation"]?["w"] ?? 1f;
			float angle = new Quaternion(rx, ry, rz, rw).eulerAngles.z;
			if (angle > 180f)
			{
				angle -= 360f;
			}
			var o = new JObject
			{
				["index"] = index,
				["list"] = e.list,
				["type"] = e.view != null ? e.view.Type.ToString() : null,
				["fields"] = fields,
				["position"] = new JArray(Math.Round((double?)od["position"]?["x"] ?? 0, 1), Math.Round((double?)od["position"]?["y"] ?? 0, 1)),
				["scale"] = new JArray(Math.Round((double?)od["scale"]?["x"] ?? 1, 3), Math.Round((double?)od["scale"]?["y"] ?? 1, 3)),
				// The picture's y axis points down, so a counterclockwise card angle is negative on screen; report it as the
				// user sees it: positive = clockwise.
				["rotation"] = Math.Round(-angle, 1),
				["visible"] = od["visible"],
				["lock"] = od["lock"],
				["selected"] = e.view != null && editor.EditTarget == e.view
			};
			if (e.view != null)
			{
				o["rect"] = PictureRect(CPRemoteInput.ScreenRectOf(e.view.RectTransform), width);
			}
			return o;
		}

		private static (ProfileContentViewBase view, string list, JObject data) ElementAt(List<(ProfileContentViewBase view, string list, JObject data)> elements, Call c)
		{
			int index = (int?)c.Args["index"] ?? throw new ArgumentException("要给 index（editor action=elements 查）");
			if (index < 1 || index > elements.Count || elements[index - 1].view == null)
			{
				throw new ArgumentException($"没有第 {index} 个元素（共 {elements.Count} 个）");
			}
			return elements[index - 1];
		}

		private static readonly Dictionary<string, Func<JObject>> ElementDefaults = new Dictionary<string, Func<JObject>>
		{
			// The values the editor uses for a new text (menu "文字"): font 1, centred, size 24, first colour.
			["texts"] = () => new JObject { ["text"] = "", ["fontId"] = 1, ["type"] = 513, ["size"] = 24f, ["outlineSize"] = 0f, ["colorId"] = FirstColor(), ["outlineColorId"] = FirstColor(), ["lineSpacing"] = 0f },
			["shapes"] = () => new JObject { ["colorId"] = FirstColor(), ["outlineColorId"] = FirstColor(), ["alpha"] = 1f, ["outlineAlpha"] = 1f, ["outlineSize"] = 0f },
			["userInterfaceIcons"] = () => new JObject { ["colorId"] = FirstColor(), ["alpha"] = 1f },
			["honors"] = () => new JObject { ["rarity"] = 1, ["fullSize"] = false },
			["bondsHonors"] = () => new JObject { ["fullSize"] = false, ["wordId"] = 0, ["inverse"] = false, ["useUnitVirtualSinger"] = false },
			// The card type dialog starts on the full card; 0 (Invalid) has no content prefab.
			["cardMembers"] = () => new JObject { ["type"] = (int)CardMemberType.FullSizeCard, ["showMasterRank"] = false, ["useAfterSpecialTraining"] = false },
			["collections"] = () => new JObject { ["targetId"] = 0 }
		};

		private static int FirstColor() => CustomProfileUtility.DefaultTextColorData.id;

		/// <summary>The data keys of each element list (besides objectData), as the card format writes them.</summary>
		private static readonly Dictionary<string, string[]> ElementFields = new Dictionary<string, string[]>
		{
			["generals"] = new[] { "type" },
			["cardMembers"] = new[] { "id", "type", "showMasterRank", "useAfterSpecialTraining" },
			["honors"] = new[] { "id", "rarity", "fullSize", "honorBackgroundId", "honorWordId" },
			["bondsHonors"] = new[] { "id", "fullSize", "wordId", "inverse", "useUnitVirtualSinger" },
			["texts"] = new[] { "text", "fontId", "type", "colorId", "size", "outlineColorId", "outlineSize", "lineSpacing" },
			["collections"] = new[] { "id", "targetId" },
			["shapes"] = new[] { "id", "colorId", "outlineColorId", "alpha", "outlineAlpha", "outlineSize" },
			["userInterfaceIcons"] = new[] { "id", "colorId", "alpha" }
		};

		private static string[] FieldsOf(string list) => ElementFields.TryGetValue(list, out string[] f) ? f : new[] { "id" };

		/// <summary>An element from the API shape ({list, fields…, position, scale, rotation, visible, lock}) to a card item.</summary>
		private static JObject ItemFrom(JObject element, out string list, out bool hasScale)
		{
			list = (string)element["list"] ?? throw new ArgumentException("element 要有 list，例如 stamps、texts（editor elements 里的 list）");
			if (!CardLists.Contains(list))
			{
				throw new ArgumentException($"没有 {list} 这一类；可用：{string.Join("、", CardLists)}");
			}
			JObject item = ElementDefaults.TryGetValue(list, out Func<JObject> make) ? make() : new JObject();
			string[] known = FieldsOf(list);
			var shape = new HashSet<string> { "list", "fields", "position", "scale", "rotation", "visible", "lock", "objectData", "index", "rect", "selected" };
			// Fields either flat in the element or under "fields" (as editor elements reports them). "type" at the top of
			// a reported element is the element kind (a word), not the data field "type" (a number).
			var sources = new List<JObject> { element };
			if (element["fields"] is JObject nested)
			{
				sources.Add(nested);
			}
			foreach (JObject source in sources)
			{
				foreach (JProperty p in source.Properties())
				{
					if (source == element && (shape.Contains(p.Name) || p.Name == "type" && p.Value.Type == JTokenType.String))
					{
						continue;
					}
					if (!known.Contains(p.Name))
					{
						throw new ArgumentException($"{list} 没有 {p.Name} 这个字段；可用：{string.Join("、", known)}，以及 position、scale、rotation、visible、lock");
					}
					item[p.Name] = p.Value;
				}
			}
			string required = list == "generals" ? "type" : list == "texts" ? null : "id";
			if (required != null && item[required] == null)
			{
				throw new ArgumentException($"{list} 的元素要有 {required}（catalog {list} 查编号）");
			}
			if (list == "cardMembers" && (int?)item["type"] != (int)CardMemberType.ClipSizeCard && (int?)item["type"] != (int)CardMemberType.FullSizeCard)
			{
				throw new ArgumentException("cardMembers 的 type 只能是 2（整张）或 1（裁切）");
			}
			if (list == "cardMembers")
			{
				// As the member list offers it: before training only if the card has that art (not IsOnlyAfterTraining),
				// after training only once trained. The clipped card finds no picture otherwise.
				MasterCard card = CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterCard((int)item["id"]);
				UserCard owned = CP.SingletonMonoBehaviour<UserDataManager>.Instance.GetCard((int)item["id"]);
				bool after = (bool?)item["useAfterSpecialTraining"] ?? false;
				if (card != null && owned != null && (after ? !owned.DoneSpecialTraining : card.IsOnlyAfterTraining))
				{
					item["useAfterSpecialTraining"] = !after;
				}
			}
			JObject od = element["objectData"] as JObject;
			Vector2 pos = od != null ? new Vector2((float?)od["position"]?["x"] ?? 0f, (float?)od["position"]?["y"] ?? 0f) : Vec2(element["position"], Vector2.zero, "position");
			hasScale = element["scale"] != null || od?["scale"] != null;
			Vector2 scale = od?["scale"] != null ? new Vector2((float)od["scale"]["x"], (float)od["scale"]["y"]) : Vec2(element["scale"], Vector2.one, "scale");
			Quaternion rotation = od?["rotation"] != null
				? new Quaternion((float)od["rotation"]["x"], (float)od["rotation"]["y"], (float)od["rotation"]["z"], (float)od["rotation"]["w"])
				: Quaternion.Euler(0f, 0f, -((float?)element["rotation"] ?? 0f));
			item["objectData"] = new JObject
			{
				["position"] = new JObject { ["x"] = pos.x, ["y"] = pos.y, ["z"] = 0f },
				["scale"] = new JObject { ["x"] = scale.x, ["y"] = scale.y, ["z"] = 1f },
				["rotation"] = new JObject { ["x"] = rotation.x, ["y"] = rotation.y, ["z"] = rotation.z, ["w"] = rotation.w },
				["layer"] = 0,
				["lock"] = (bool?)element["lock"] ?? (bool?)od?["lock"] ?? false,
				["visible"] = (bool?)element["visible"] ?? (bool?)od?["visible"] ?? true
			};
			return item;
		}

		/// <summary>[x, y] or one number (both axes).</summary>
		private static Vector2 Vec2(JToken t, Vector2 fallback, string name)
		{
			if (t == null || t.Type == JTokenType.Null)
			{
				return fallback;
			}
			if (t.Type == JTokenType.Integer || t.Type == JTokenType.Float)
			{
				return new Vector2((float)t, (float)t);
			}
			if (t is JArray a && a.Count >= 2)
			{
				return new Vector2((float)a[0], (float)a[1]);
			}
			throw new ArgumentException($"{name} 要写成 [x,y]" + (name == "scale" ? " 或一个数" : string.Empty));
		}

		/// <summary>
		/// Builds the items with the game's own loader and places each on the card the way a selector does
		/// (ApplyToCard: create command, selection), then puts back the given scale, visibility and lock.
		/// </summary>
		private static IEnumerator<object> AddItems(ScreenLayerCustomProfileCardEditor editor, List<(string list, JObject item, bool hasScale)> items, List<ProfileContentViewBase> added)
		{
			int free = CustomProfileUtility.MaxPlaceContentCount - editor.GetSortedAllValidContents().Count;
			if (items.Count > free)
			{
				throw new InvalidOperationException($"元素超过上限：还能放 {Math.Max(0, free)} 个（上限 {CustomProfileUtility.MaxPlaceContentCount}，可在设置里改，见 account action=limits）");
			}
			// The loader returns the elements grouped by kind; the layer field carries the wanted order through it.
			var card = new JObject();
			for (int i = 0; i < items.Count; i++)
			{
				JObject item = (JObject)items[i].item.DeepClone();
				item["objectData"]["layer"] = i;
				if (!(card[items[i].list] is JArray array))
				{
					card[items[i].list] = array = new JArray();
				}
				array.Add(item);
			}
			ProfileCardData data = CardFromJson(card);
			UniTask<List<(ProfileContentViewBase content, ObjectData data)>> task = CustomProfileUtility.BuildCardObjectsAsync(
				CustomProfileUtility.GetClientUserProfileData(), data, editor.DynamicAtlasStudio, editor.DynamicAtlasStudio.AddRangeRenderInfo, false, new CancellationTokenSource());
			float end = Time.unscaledTime + 90f;
			while (task.Status == UniTaskStatus.Pending)
			{
				if (Time.unscaledTime > end)
				{
					throw new TimeoutException("素材加载超过 90 秒（status 看下载进度）");
				}
				yield return null;
			}
			List<(ProfileContentViewBase content, ObjectData data)> built = task.GetAwaiter().GetResult();
			if (built.Count < items.Count)
			{
				foreach ((ProfileContentViewBase content, ObjectData _) in built)
				{
					UnityEngine.Object.Destroy(content.gameObject);
				}
				throw new ArgumentException($"只生成了 {built.Count}/{items.Count} 个元素：编号不存在或这个账号没有该素材（catalog 查编号）");
			}
			built.Sort((a, b) => a.data.layer.CompareTo(b.data.layer));
			foreach ((ProfileContentViewBase content, ObjectData od) in built)
			{
				editor.ApplyToCard(content, od.position.ToVector3(), od.rotation.ToQuaternion());
				added.Add(content);
			}
			// ApplyToCard fits big elements into the card; keep the scale that was asked for.
			for (int i = 0; i < built.Count; i++)
			{
				ProfileContentViewBase content = built[i].content;
				ObjectData od = built[i].data;
				if (items[Mathf.Clamp(od.layer, 0, items.Count - 1)].hasScale)
				{
					content.RectTransform.localScale = od.scale.ToVector3();
					((IContentAccesable)content).CachedLocalScale = content.RectTransform.localScale;
				}
				content.Visible = od.visible;
				content.Lock = od.isLock;
			}
			editor.UpdateHierarchy();
		}

		private IEnumerator EditorTool(Call c)
		{
			string action = (string)c.Args["action"] ?? "elements";
			int width = Width(c);
			ScreenLayerCustomProfileCardEditor editor = ReadyEditor();
			switch (action)
			{
			case "elements":
			{
				List<(ProfileContentViewBase view, string list, JObject data)> elements = Elements(editor);
				Vector2 size = editor.ProfileCardRectTransform.sizeDelta;
				var items = new JArray();
				for (int i = 0; i < elements.Count; i++)
				{
					items.Add(Describe(i + 1, elements[i], editor, width));
				}
				c.Json(new JObject
				{
					["card_size"] = new JArray(Mathf.Round(size.x), Mathf.Round(size.y)),
					["card_rect"] = PictureRect(CPRemoteInput.ScreenRectOf(editor.ProfileCardRectTransform), width),
					["width"] = width,
					["elements"] = items
				});
				yield break;
			}
			case "get_json":
				c.Json(CardJson(editor.BuildCardData()));
				yield break;
			case "set_json":
			{
				JObject json = c.Args["card"] as JObject ?? throw new ArgumentException("set_json 要给 card（整张名片 JSON）");
				CardFromJson(json);
				var items = new List<(JObject item, int layer, string list)>();
				foreach (string list in CardLists)
				{
					if (json[list] is JArray array)
					{
						foreach (JObject item in array.OfType<JObject>())
						{
							items.Add((item, (int?)item["objectData"]?["layer"] ?? int.MaxValue, list));
						}
					}
				}
				var adds = items.OrderBy(x => x.layer).Select(x =>
				{
					var element = (JObject)x.item.DeepClone();
					element["list"] = x.list;
					return (x.list, ItemFrom(element, out _, out _), true);
				}).ToList();
				// One destroy command for everything that is there now, then the new ones in layer order.
				List<ProfileContentViewBase> old = editor.GetSortedAllValidContents();
				if (old.Count > 0)
				{
					editor.DeselectEditTarget();
					editor.ExecuteControlCommand(new DestroyCommand(old.Cast<IContentAccesable>().ToList()));
				}
				var added = new List<ProfileContentViewBase>();
				IEnumerator<object> add = AddItems(editor, adds, added);
				while (add.MoveNext())
				{
					yield return add.Current;
				}
				AfterEdit(editor, null);
				c.Json(new JObject { ["removed"] = old.Count, ["added"] = added.Count });
				yield break;
			}
			case "add":
			{
				JObject element = c.Args["element"] as JObject ?? throw new ArgumentException("add 要给 element");
				JObject item = ItemFrom(element, out string list, out bool hasScale);
				var added = new List<ProfileContentViewBase>();
				IEnumerator<object> add = AddItems(editor, new List<(string, JObject, bool)> { (list, item, hasScale) }, added);
				while (add.MoveNext())
				{
					yield return add.Current;
				}
				yield return null;
				List<ProfileContentViewBase> all = editor.GetSortedAllValidContents();
				c.Json(new JObject { ["index"] = all.IndexOf(added[0]) + 1, ["elements"] = all.Count });
				yield break;
			}
			case "update":
			{
				List<(ProfileContentViewBase view, string list, JObject data)> elements = Elements(editor);
				(ProfileContentViewBase view, string list, JObject data) e = ElementAt(elements, c);
				JObject changes = c.Args["changes"] as JObject ?? throw new ArgumentException("update 要给 changes，例如 {\"position\":[0,100],\"scale\":1.2}");
				ProfileContentViewBase view = e.view;
				var transformKeys = new HashSet<string> { "position", "scale", "rotation", "visible", "lock" };
				List<JProperty> content = changes.Properties().Where(p => !transformKeys.Contains(p.Name)).ToList();
				if (content.Count > 0)
				{
					// Anything but the transform: the element is rebuilt from its data (delete + add, then back to its layer).
					var element = new JObject { ["list"] = e.list, ["objectData"] = e.data["objectData"].DeepClone() };
					foreach (JProperty p in ((JObject)e.data).Properties())
					{
						if (p.Name != "objectData")
						{
							element[p.Name] = p.Value.DeepClone();
						}
					}
					foreach (JProperty p in content)
					{
						element[p.Name] = p.Value.DeepClone();
					}
					JObject item = ItemFrom(element, out string list, out _);
					int layer = view.Layer;
					editor.DeselectEditTarget();
					editor.DestroyContentInCard(view);
					var added = new List<ProfileContentViewBase>();
					IEnumerator<object> add = AddItems(editor, new List<(string, JObject, bool)> { (list, item, true) }, added);
					while (add.MoveNext())
					{
						yield return add.Current;
					}
					view = added[0];
					editor.ExecuteControlCommand(new ChangeLayerCommand(view, layer));
				}
				if (changes["position"] != null)
				{
					Vector2 p = Vec2(changes["position"], Vector2.zero, "position");
					view.RectTransform.localPosition = new Vector3(p.x, p.y, view.RectTransform.localPosition.z);
					editor.ExecuteControlCommand(new MoveCommand(view));
				}
				if (changes["scale"] != null)
				{
					Vector2 s = Vec2(changes["scale"], Vector2.one, "scale");
					view.RectTransform.localScale = LimitScale(view, s);
					editor.ExecuteControlCommand(new ScaleCommand(view));
				}
				if (changes["rotation"] != null)
				{
					view.RectTransform.rotation = editor.ProfileCardRectTransform.rotation * Quaternion.Euler(0f, 0f, -(float)changes["rotation"]);
					editor.ExecuteControlCommand(new RotationCommand(view));
				}
				if (changes["visible"] != null)
				{
					view.Visible = (bool)changes["visible"];
				}
				if (changes["lock"] != null)
				{
					view.Lock = (bool)changes["lock"];
				}
				AfterEdit(editor, view);
				yield return null;
				List<(ProfileContentViewBase view, string list, JObject data)> now = Elements(editor);
				int index = now.FindIndex(x => x.view == view);
				c.Json(index >= 0 ? Describe(index + 1, now[index], editor, width) : new JObject());
				yield break;
			}
			case "delete":
			{
				(ProfileContentViewBase view, string list, JObject data) e = ElementAt(Elements(editor), c);
				if (editor.EditTarget == e.view)
				{
					editor.DeselectEditTarget();
				}
				editor.DestroyContentInCard(e.view);
				AfterEdit(editor, null);
				c.Json(new JObject { ["elements"] = editor.GetSortedAllValidContents().Count });
				yield break;
			}
			case "duplicate":
			{
				(ProfileContentViewBase view, string list, JObject data) e = ElementAt(Elements(editor), c);
				if (!e.view.Duplicatable)
				{
					throw new InvalidOperationException("这种元素不能复制（游戏里也没有复制按钮）");
				}
				if (editor.GetSortedAllValidContents().Count >= CustomProfileUtility.MaxPlaceContentCount)
				{
					throw new InvalidOperationException("元素已达上限");
				}
				editor.DuplicateContentToCard(e.view);
				yield return null;
				List<ProfileContentViewBase> all = editor.GetSortedAllValidContents();
				c.Json(new JObject { ["index"] = editor.EditTarget != null ? all.IndexOf(editor.EditTarget) + 1 : 0, ["elements"] = all.Count });
				yield break;
			}
			case "layer":
			{
				(ProfileContentViewBase view, string list, JObject data) e = ElementAt(Elements(editor), c);
				List<ProfileContentViewBase> sorted = editor.GetSortedAllValidContents();
				int from = sorted.IndexOf(e.view);
				JToken to = c.Args["to"] ?? throw new ArgumentException("layer 要给 to：front、back、up、down 或编号");
				int target = to.Type == JTokenType.Integer ? (int)to - 1
					: (string)to == "front" ? sorted.Count - 1
					: (string)to == "back" ? 0
					: (string)to == "up" ? from + 1
					: (string)to == "down" ? from - 1
					: throw new ArgumentException("to 只能是 front、back、up、down 或编号");
				target = Mathf.Clamp(target, 0, sorted.Count - 1);
				if (target != from)
				{
					editor.ExecuteControlCommand(new ChangeLayerCommand(e.view, sorted[target].Layer));
				}
				AfterEdit(editor, e.view);
				c.Json(new JObject { ["index"] = editor.GetSortedAllValidContents().IndexOf(e.view) + 1 });
				yield break;
			}
			case "select":
			{
				(ProfileContentViewBase view, string list, JObject data) e = ElementAt(Elements(editor), c);
				editor.SelectEditTarget(e.view, false, false);
				c.Text("已选中");
				yield break;
			}
			case "deselect":
				editor.DeselectEditTarget();
				editor.ChangeStateTo(CardEditorStateType.Top);
				c.Text("已取消选中");
				yield break;
			case "undo":
			case "redo":
			{
				EditCommandController commands = Commands(editor);
				if (action == "undo" ? !commands.CanUndo : !commands.CanRedo)
				{
					throw new InvalidOperationException(action == "undo" ? "没有可撤销的操作" : "没有可重做的操作");
				}
				Invoke(editor, action == "undo" ? "OnUndo" : "OnRedo");
				c.Json(new JObject { ["can_undo"] = commands.CanUndo, ["can_redo"] = commands.CanRedo });
				yield break;
			}
			case "revert":
				Invoke(editor, "OnCheckRevertOf", true);
				c.Text("已撤销全部修改");
				yield break;
			case "save":
			{
				editor.ChangeStateTo(CardEditorStateType.Save);
				yield return null;
				IEnumerator<object> wait = WaitFor(() => !editor.IsSaving, 60f, "保存");
				while (wait.MoveNext())
				{
					yield return wait.Current;
				}
				for (int i = 0; i < 5; i++)
				{
					yield return null;
				}
				if (!editor.LatestSaveResult)
				{
					throw new InvalidOperationException("保存没有成功（status 看对话框）");
				}
				c.Json(new JObject { ["saved"] = true, ["profile_id"] = editor.BootData?.ProfileId, ["card_id"] = editor.BootData?.CardId });
				yield break;
			}
			case "close":
			{
				bool save = (bool?)c.Args["save"] ?? false;
				if (save)
				{
					Invoke(editor, "SaveAndReturnTopAsync");
				}
				else
				{
					LeaveEditorCheck((bool?)c.Args["discard"] ?? false);
					IEnumerator<object> back = BackFromEditor();
					while (back.MoveNext())
					{
						yield return back.Current;
					}
				}
				IEnumerator<object> wait = WaitFor(() => FindObjectOfType<ScreenLayerCustomProfileCardEditor>() == null && CardList() != null && !ScreenManager.Instance.IsUILayerWorking, 60f, "回到名片列表");
				while (wait.MoveNext())
				{
					yield return wait.Current;
				}
				c.Json(new JObject { ["screen"] = ScreenName() });
				yield break;
			}
			default:
				throw new ArgumentException("不认识的 action：" + action);
			}
		}

		/// <summary>
		/// The editor's pinch limits for an absolute scale: at least MinContentSize on screen, at most MaxContentScale
		/// (ClampScale itself takes a change, not a scale). A negative x keeps the element mirrored.
		/// </summary>
		private static Vector3 LimitScale(ProfileContentViewBase view, Vector2 s)
		{
			Rect rect = view.RectTransform.rect;
			float min = rect.width > 0f && rect.height > 0f ? Mathf.Max(CustomProfileUtility.MinContentSize / rect.width, CustomProfileUtility.MinContentSize / rect.height) : 0.01f;
			float max = CustomProfileUtility.MaxContentScale;
			float x = Mathf.Clamp(Mathf.Abs(s.x), min, max), y = Mathf.Clamp(Mathf.Abs(s.y), min, max);
			return new Vector3(s.x < 0f ? -x : x, y, 1f);
		}

		/// <summary>What the editor does after its own edits: refresh the counters, the hierarchy and the selection state.</summary>
		private static void AfterEdit(ScreenLayerCustomProfileCardEditor editor, ProfileContentViewBase select)
		{
			Invoke(editor, "UpdateUndoRedoStatus");
			Invoke(editor, "OnChangePlaceStatus");
			editor.UpdateHierarchy();
			if (select != null && select.IsValid)
			{
				editor.SelectEditTarget(select, false, false);
			}
			else if (editor.EditTarget == null || !editor.EditTarget.IsValid)
			{
				editor.DeselectEditTarget();
				editor.ChangeStateTo(CardEditorStateType.Top);
			}
		}

		// ------------------------------------------------------------------ render

		private IEnumerator Render(Call c)
		{
			ScreenLayerCustomProfileCardEditor editor = ReadyEditor();
			Vector2 size = editor.ProfileCardRectTransform.sizeDelta;
			int width = Mathf.Clamp((int?)c.Args["width"] ?? Mathf.RoundToInt(size.x), 64, 4096);
			var picture = new Vector2(width, Mathf.Round(width * size.y / size.x));
			global::Sekai.UI.TextureFromUIFactory factory = editor.CreateImageFactory(picture);
			Texture2D texture = null;
			try
			{
				editor.ScreenShotAsync(factory, t => texture = t).Forget();
				float end = Time.unscaledTime + 30f;
				while (texture == null)
				{
					if (Time.unscaledTime > end)
					{
						throw new TimeoutException("渲染超过 30 秒");
					}
					yield return null;
				}
			}
			finally
			{
				// The callback runs at the end of ScreenShotAsync, so the clone is gone by now.
				editor.DestroyImageFactory(ref factory);
			}
			byte[] png = texture.EncodeToPNG();
			int w = texture.width, h = texture.height;
			Destroy(texture);
			var o = new JObject { ["width"] = w, ["height"] = h };
			if ((bool?)c.Args["save"] ?? false)
			{
				o["saved_to"] = CPStore.SavePicture(png);
			}
			c.Image(png, true);
			c.Json(o);
		}

		// ------------------------------------------------------------------ catalog

		/// <summary>Public fields of simple types (numbers, text, flags, enums) as JSON.</summary>
		private static JObject Fields(object o)
		{
			var result = new JObject();
			if (o == null)
			{
				return result;
			}
			foreach (FieldInfo f in o.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public))
			{
				Type t = f.FieldType;
				if (t.IsPrimitive || t == typeof(string) || t.IsEnum)
				{
					object v = f.GetValue(o);
					if (v == null || v is string s && s.Length == 0)
					{
						continue;
					}
					result[f.Name] = t.IsEnum ? JToken.FromObject(v.ToString()) : JToken.FromObject(v);
				}
			}
			return result;
		}

		private static Dictionary<string, Func<IEnumerable<JObject>>> catalogs;

		private static Dictionary<string, Func<IEnumerable<JObject>>> Catalogs()
		{
			if (catalogs != null)
			{
				return catalogs;
			}
			MasterDataManager master() => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;
			IEnumerable<JObject> resources(Func<List<MasterResource>> get) => get().Select(r => new JObject { ["id"] = r.id, ["name"] = r.name, ["characterId"] = r.characterId, ["tag"] = r.tag });
			catalogs = new Dictionary<string, Func<IEnumerable<JObject>>>
			{
				["generals"] = () => resources(CustomProfileUtility.GetAllGeneralMasterData),
				["generalBackgrounds"] = () => resources(CustomProfileUtility.GetAllGeneralBackgroundMasterData),
				["storyBackgrounds"] = () => resources(CustomProfileUtility.GetAllStoryBackgroundMasterData),
				["standMembers"] = () => resources(CustomProfileUtility.GetAllStandMemberImageData),
				["collections"] = () => resources(CustomProfileUtility.GetAllCollectionMasterData),
				["others"] = () => resources(CustomProfileUtility.GetAllOtherMasterData),
				["shapes"] = () => resources(CustomProfileUtility.GetAllShapeMasterData),
				// Stamps are the account's own stamps (the stamp picker lists those), named by the stamp master.
				["stamps"] = () => (CP.SingletonMonoBehaviour<UserDataManager>.Instance.GetStamps() ?? new UserStamp[0])
					.Select(x => new JObject { ["id"] = x.stampId, ["name"] = master().GetMasterStamp(x.stampId)?.name }),
				["characterIcons"] = () => master().CustomProfileCharacterIconResources.Select(r => new JObject { ["id"] = r.id, ["name"] = r.name }),
				["materials"] = () => master().CustomProfileMaterialResources.Select(r => new JObject { ["id"] = r.id, ["name"] = r.name }),
				["userInterfaceIcons"] = () => master().CustomProfileUserInterfaceIconResources.Select(r => new JObject { ["id"] = r.id, ["name"] = r.name }),
				["cardMembers"] = () => CustomProfileUtility.GetAllSelectableUserCards().Select(x =>
				{
					JObject card = Fields(master().GetMasterCard(x.card.cardId));
					return new JObject { ["id"] = x.card.cardId, ["prefix"] = card["prefix"], ["characterId"] = card["characterId"], ["rarity"] = card["cardRarityType"], ["afterSpecialTraining"] = x.afterSpecialTraining };
				}),
				["honors"] = () => CustomProfileUtility.GetSelectableUserHonor().Where(v => v.MasterData != null).Select(v =>
				{
					JObject honor = Fields(v.MasterData);
					return new JObject { ["id"] = honor["id"], ["name"] = honor["name"], ["groupId"] = honor["groupId"], ["rarity"] = honor["honorRarity"] };
				}),
				// As the honor picker's bonds tab: one per bonds group (the owned honor with the highest seq), and the
				// group's owned words (wordId; the picker starts with the first by seq).
				["bondsHonors"] = () => BondsUtility.GetUserBondHonors().Values.Where(g => g.Count > 0).Select(g =>
				{
					MasterBondsHonor honor = g.OrderByDescending(x => x.masterBondsHonor.seq).First().masterBondsHonor;
					JArray words = new JArray(BondsUtility.FindMasterBondsHonorWordsHasUser(honor.bondsGroupId).OrderBy(w => w.seq)
						.Select(w => new JObject { ["id"] = w.id, ["name"] = w.name }));
					return new JObject
					{
						["id"] = honor.id, ["name"] = honor.name, ["groupId"] = honor.bondsGroupId, ["rarity"] = honor.honorRarity,
						["characters"] = new JArray(honor.gameCharacterUnitId1, honor.gameCharacterUnitId2),
						["unitVirtualSinger"] = honor.configurableUnitVirtualSinger, ["words"] = words
					};
				}),
				["fonts"] = () => master().CustomProfileFont.Values.Select(f => new JObject { ["id"] = f.id, ["name"] = f.name }),
				["colors"] = () => master().CustomProfileTextColors.Values.Select(x => new JObject { ["id"] = x.id, ["colorCode"] = x.colorCode })
			};
			return catalogs;
		}

		private IEnumerator Catalog(Call c)
		{
			if (CPStore.Suite == null || !CPCdn.IsReady)
			{
				throw new InvalidOperationException("数据尚未同步完成，请在 status 的 ready 为 true 后再试");
			}
			string category = (string)c.Args["category"];
			if (string.IsNullOrEmpty(category))
			{
				var counts = new JObject();
				foreach (KeyValuePair<string, Func<IEnumerable<JObject>>> pair in Catalogs())
				{
					try
					{
						counts[pair.Key] = pair.Value().Count();
					}
					catch (Exception ex)
					{
						counts[pair.Key] = "读取失败：" + ex.Message;
					}
				}
				c.Json(new JObject { ["categories"] = counts, ["note"] = "类别名同名片 JSON 的列表名；texts 用 fonts 和 colors 的编号，shapes/userInterfaceIcons 的颜色也用 colors" });
				yield break;
			}
			if (!Catalogs().TryGetValue(category, out Func<IEnumerable<JObject>> get))
			{
				throw new ArgumentException($"没有 {category} 这一类；可用：{string.Join("、", Catalogs().Keys)}");
			}
			string query = (string)c.Args["query"];
			IEnumerable<JObject> all = get();
			if (!string.IsNullOrEmpty(query))
			{
				all = all.Where(o => o.Properties().Any(p => p.Value.ToString().IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0));
			}
			List<JObject> list = all.ToList();
			int offset = Math.Max(0, (int?)c.Args["offset"] ?? 0);
			int limit = Mathf.Clamp((int?)c.Args["limit"] ?? 100, 1, 1000);
			c.Json(new JObject { ["category"] = category, ["total"] = list.Count, ["offset"] = offset, ["items"] = new JArray(list.Skip(offset).Take(limit)) });
		}

		// ------------------------------------------------------------------ account

		private IEnumerator Account(Call c)
		{
			string action = (string)c.Args["action"] ?? throw new ArgumentException("action 必填");
			switch (action)
			{
			case "export_cards":
				c.Json(new JObject { ["path"] = CPStore.ExportCards() });
				break;
			case "export_account":
				c.Json(new JObject { ["path"] = CPStore.ExportSuite() });
				break;
			case "import":
			{
				Directory.CreateDirectory(CPStore.ImportDir);
				string file = (string)c.Args["file"];
				if (string.IsNullOrEmpty(file))
				{
					c.Json(new JObject { ["folder"] = CPStore.ImportDir, ["files"] = new JArray(Directory.GetFiles(CPStore.ImportDir).Select(Path.GetFileName).Cast<object>().ToArray()) });
					break;
				}
				if (!OnTitle())
				{
					throw new InvalidOperationException("导入要在开始面板做：先 navigate to=title");
				}
				if (file.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
				{
					throw new ArgumentException("file 只要文件名，文件放在 " + CPStore.ImportDir);
				}
				string path = Path.Combine(CPStore.ImportDir, file);
				if (!File.Exists(path))
				{
					throw new FileNotFoundException("导入文件夹里没有 " + file);
				}
				c.Text(CPBootDashboard.Current.RemoteImport(path, (string)c.Args["server"]));
				break;
			}
			case "server":
			{
				string server = (string)c.Args["server"];
				if (server != null)
				{
					if (!OnTitle())
					{
						throw new InvalidOperationException("切换要在开始面板做：先 navigate to=title");
					}
					CPBootDashboard.Current.RemoteServer(server == "cn" ? CPServerKind.Cn : CPServerKind.Jp);
					IEnumerator<object> wait = WaitFor(() => !OnTitle() || !CPBootDashboard.Current.IsBusy, 600f, "国服资源");
					while (wait.MoveNext())
					{
						yield return wait.Current;
					}
				}
				c.Json(new JObject { ["server"] = CPServer.IsCn ? "cn" : "jp", ["status"] = OnTitle() ? CPBootDashboard.Current.StatusText : null });
				break;
			}
			case "answer":
			{
				string[] labels = CPServerPrompt.Labels ?? throw new InvalidOperationException("现在没有提问");
				int index = (int?)c.Args["index"] ?? -1;
				if (index < 0 || index >= labels.Length)
				{
					c.Json(new JObject { ["question"] = CPServerPrompt.Question, ["buttons"] = new JArray(labels) });
					break;
				}
				CPServerPrompt.Answer(index);
				c.Text("已选：" + labels[index]);
				break;
			}
			case "limits":
				if (c.Args["elements"] != null)
				{
					int elements = (int)c.Args["elements"];
					if (elements < 0 || elements > CPLimits.MaxElements)
					{
						throw new ArgumentException($"elements 是 0–{CPLimits.MaxElements}（0 = 主数据的值）");
					}
					CPLimits.ElementsOverride = elements;
				}
				if (c.Args["text"] != null)
				{
					CPLimits.TextOverride = Math.Max(-1, (int)c.Args["text"]);
				}
				CPBootDashboard.Current?.ReloadLimitInputs();
				c.Json(new JObject
				{
					["elements"] = CustomProfileUtility.MaxPlaceContentCount,
					["elements_override"] = CPLimits.ElementsOverride,
					["text"] = CPLimits.TextLength(CPLimits.GameTextLimit),
					["text_override"] = CPLimits.TextOverride
				});
				break;
			default:
				throw new ArgumentException("不认识的 action：" + action);
			}
			yield break;
		}
	}
}
