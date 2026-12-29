using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using ReSekai;
using Sekai.CustomProfile;
using G = ReSekai.ReSekaiGui;

namespace Sekai.CPEditor
{
	/// <summary>
	/// A question over whatever screen is shown (the game's own dialogs have no simplified Chinese). The last button is
	/// the main one; Escape picks the first.
	/// </summary>
	internal sealed class CPServerPrompt : MonoBehaviour
	{
		internal struct Choice
		{
			public string Label;
			public Action Action;
		}

		private static CPServerPrompt current;

		private string title, body;
		private Choice[] choices;

		private static int closedFrame = -1;

		/// <summary>Also in the frame the answer came, so that its Escape does nothing else.</summary>
		public static bool Open => current != null || closedFrame == Time.frameCount;

		/// <summary>Opens a card; one made for the other server only after asking whether to convert it.</summary>
		public static async UniTaskVoid OpenCard(int profileId, int cardId, Action open, Action<ProfileCardData> openNew)
		{
			CPServerKind from = CPServer.Of(profileId, cardId), to = CPServer.Current;
			if (!CPServer.Available || from == to)
			{
				open();
				return;
			}
			var cancel = new Choice { Label = "取消" };
			var asIs = new Choice { Label = "直接打开", Action = open };
			string title = $"这是{CPServer.Name(from)}名片，当前为{CPServer.Name(to)}模式";
			if (!CPServer.CnReady)
			{
				// A CN card in JP mode: its fonts are needed to see where things are.
				string error = null;
				using (var cts = new CancellationTokenSource())
				{
					Show(title, "正在准备国服资源…", new Choice { Label = "取消", Action = cts.Cancel });
					try
					{
						await CPServer.PrepareCnAsync(text => { if (current != null) current.body = text; }, null, cts.Token);
					}
					catch (OperationCanceledException)
					{
						return;
					}
					catch (Exception ex)
					{
						Debug.LogException(ex);
						error = ReSekaiErrors.Describe(ex);
					}
				}
				Close();
				if (error != null)
				{
					Show(title, "转换需要国服资源，但资源准备失败：" + error, cancel, asIs);
					return;
				}
			}
			ProfileCardData card = CustomProfileUtility.GetCardData(profileId, cardId);
			int missing = CPConvert.CountMissing(card, to);
			string body = $"两个服务器的字体不同，直接打开会导致文字位置错乱。转换将按{CPServer.Name(to)}字体重新排版，并另存为一张新名片，原名片保持不变。"
				+ (missing > 0 ? $"\n\n其中 {missing} 个素材{CPServer.Name(to)}没有，转换后将被移除。" : string.Empty);
			Show(title, body, cancel, asIs, new Choice
			{
				Label = $"转换为{CPServer.Name(to)}名片",
				Action = () =>
				{
					ProfileCardData converted = CPConvert.Convert(card, to, out CPConvert.Report report);
					if (report.Fonts == 0 && report.Characters.Count == 0) openNew(converted);
					else Show("转换完成", "以下内容请自行检查：" + report, new Choice { Label = "确定", Action = () => openNew(converted) });
				}
			});
		}

		public static void Show(string title, string body, params Choice[] choices)
		{
			Close();
			current = new GameObject(nameof(CPServerPrompt)).AddComponent<CPServerPrompt>();
			current.title = title;
			current.body = body;
			current.choices = choices;
			GUIUtility.keyboardControl = 0;
			// Takes the taps that would reach the game's screen.
			current.gameObject.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
			current.GetComponent<Canvas>().sortingOrder = short.MaxValue;
			current.gameObject.AddComponent<GraphicRaycaster>();
			current.gameObject.AddComponent<Image>().color = Color.clear;
		}

		/// <summary>For the remote control: what is asked, and answering it.</summary>
		public static string Question => current != null ? current.title + "\n" + current.body : null;

		public static string[] Labels => current != null ? Array.ConvertAll(current.choices, x => x.Label) : null;

		public static void Answer(int index)
		{
			if (current == null) return;
			Action action = current.choices[index].Action;
			Close();
			action?.Invoke();
		}

		private static void Close()
		{
			if (current == null) return;
			Destroy(current.gameObject);
			current = null;
			closedFrame = Time.frameCount;
		}

		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.Escape) && current == this) Answer(0);
		}

		private void OnGUI()
		{
			if (current != this) return;
			GUI.depth = -900;
			G.Begin();
			G.Fill(G.Full, G.ModalScrim);
			Rect area = G.Area;
			float w = Mathf.Min(520f, area.width - 32f);
			float text = G.ParagraphHeight(body, 14, w - 52f);
			float h = 26f + 26f + 10f + text + 24f + 44f + 24f;
			Rect box = new Rect(area.center.x - w / 2f, area.center.y - h / 2f, w, h);
			G.FloatingPanel(box);
			G.Line(new Rect(box.x + 26f, box.y + 26f, w - 52f, 26f), title, 17, G.TextColor, true);
			G.Paragraph(new Rect(box.x + 26f, box.y + 62f, w - 52f, text), body, 14, G.TextDim);
			var row = new G.Row(box.x + 24f, box.xMax - 24f, box.yMax - 24f - 44f, 44f, 10f);
			int answer = -1;
			for (int i = choices.Length - 1; i >= 0; i--)
			{
				bool main = i == choices.Length - 1;
				float bw = Mathf.Max(80f, G.ButtonWidth(choices[i].Label, ReSekaiIcon.None, 14, 44f, null, ReSekaiIcon.None, null, true, 18f));
				if (G.Button(row.FromRight(Mathf.Min(bw, row.Free)), choices[i].Label, ReSekaiIcon.None, main ? G.Look.Accent : G.Look.Panel, false, null, null, 14, ReSekaiIcon.None, null, !main)) answer = i;
			}
			// Nothing behind the question reacts.
			if (Event.current.isMouse || Event.current.type == EventType.ScrollWheel) Event.current.Use();
			G.End();
			if (answer >= 0) Answer(answer);
		}
	}
}
