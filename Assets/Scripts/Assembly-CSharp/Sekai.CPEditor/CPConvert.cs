using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using CP;
using Sekai.CustomProfile;
using TMPro;
using UnityEngine;

namespace Sekai.CPEditor
{
	/// <summary>
	/// Makes a card for one server look the same on the other. The two clients have other fonts under the same names, so
	/// every text is laid out with both, and its size, width and position are changed until the ink is where it was.
	/// Exact for texts of one symbol (what text art is made of); a sentence only keeps its place. Items the other server
	/// has not got are taken out.
	/// </summary>
	internal static class CPConvert
	{
		internal sealed class Report
		{
			public CPServerKind To;
			/// <summary>Items the other server has not got.</summary>
			public int Missing;
			/// <summary>Texts in a font the other server has not got.</summary>
			public int Fonts;
			/// <summary>Characters the other server's fonts have not got.</summary>
			public readonly SortedSet<string> Characters = new SortedSet<string>(StringComparer.Ordinal);

			public override string ToString()
			{
				var parts = new List<string>();
				string to = CPServer.Name(To);
				if (Missing > 0) parts.Add($"已移除 {Missing} 个{to}没有的素材");
				if (Fonts > 0) parts.Add($"{Fonts} 段文字所用的字体{to}没有，已改用 1 号字体");
				if (Characters.Count > 0) parts.Add($"{to}字体缺少以下文字：" + string.Join(" ", Characters));
				return string.Join("；", parts);
			}
		}

		/// <summary>How many of the card's items the server has not got.</summary>
		public static int CountMissing(ProfileCardData card, CPServerKind to)
		{
			var report = new Report();
			MapItems(Clone(card), to, report);
			return report.Missing;
		}

		public static ProfileCardData Convert(ProfileCardData card, CPServerKind to, out Report report)
		{
			ProfileCardData result = Clone(card);
			report = new Report { To = to };
			MapItems(result, to, report);
			if (result.texts.Count > 0)
			{
				using (var layout = new Layout())
				{
					foreach (TextData text in result.texts) ConvertText(text, to, layout, report);
				}
			}
			return result;
		}

		private static ProfileCardData Clone(ProfileCardData card) =>
			new ProfileCardData(BinarySerializer.Deserialize<ProfileCardData>(BinarySerializer.Serialize(card)));

		// ------------------------------------------------------------------ items

		private static void MapItems(ProfileCardData card, CPServerKind to, Report report)
		{
			Map(card.generals, ResourceType.player_info, x => x.playerInfoResourceId, (x, id) => x.playerInfoResourceId = id);
			Map(card.generalBackgrounds, ResourceType.general_background, x => x.id, (x, id) => x.id = id);
			Map(card.storyBackgrounds, ResourceType.story_background, x => x.id, (x, id) => x.id = id);
			Map(card.standMembers, ResourceType.member_standing_picture, x => x.id, (x, id) => x.id = id);
			Map(card.collections, ResourceType.collection, x => x.id, (x, id) => x.id = id);
			Map(card.others, ResourceType.etc, x => x.id, (x, id) => x.id = id);
			Map(card.shapes, ResourceType.shape, x => x.id, (x, id) => x.id = id);
			MasterDataManager master = SingletonMonoBehaviour<MasterDataManager>.Instance;
			bool cn = to == CPServerKind.Cn;
			Keep(card.cardMembers, x => cn ? CPServer.CnHas("cards", x.id) : master.GetMasterCardMap().ContainsKey(x.id));
			Keep(card.honors, x => cn ? CPServer.CnHas("honors", x.id) : master.GetMasterHonorMap().ContainsKey(x.id));
			Keep(card.stamps, x => cn ? CPServer.CnHas("stamps", x.id) : master.GetMasterStampMap().ContainsKey(x.id));
			Keep(card.characterIcons, x => !cn);
			Keep(card.materials, x => !cn);
			Keep(card.userInterfaceIcons, x => !cn);

			void Map<T>(List<T> list, ResourceType type, Func<T, int> get, Action<T, int> set)
			{
				Keep(list, x =>
				{
					int? id = CPServer.MapResource(type, get(x), to);
					if (id != null) set(x, id.Value);
					return id != null;
				});
			}

			void Keep<T>(List<T> list, Func<T, bool> keep)
			{
				report.Missing += list.RemoveAll(x => !keep(x));
			}
		}

		// ------------------------------------------------------------------ texts

		private const float MinFactor = 0.5f, MaxFactor = 2f;
		private static readonly Regex SizeTag = new Regex(@"<size=""?(\d*\.?\d+)(px|%|em)?""?>", RegexOptions.IgnoreCase);
		private static readonly Regex ScaleTag = new Regex(@"<scale=""?(\d*\.?\d+)""?>", RegexOptions.IgnoreCase);
		private static readonly Regex ShapeTag = new Regex(@"</?(scale|rotate)(?:=""?(-?\d*\.?\d+)""?)?>", RegexOptions.IgnoreCase);
		private static readonly Regex SpaceTag = new Regex(@"<cspace=""?(-?\d*\.?\d+)(?:px)?""?>", RegexOptions.IgnoreCase);

		private static void ConvertText(TextData text, CPServerKind to, Layout layout, Report report)
		{
			CPServerKind from = to == CPServerKind.Cn ? CPServerKind.Jp : CPServerKind.Cn;
			Dictionary<int, MasterFont> all = SingletonMonoBehaviour<MasterDataManager>.Instance.AllCustomProfileFonts;
			if (!all.TryGetValue(text.fontId, out MasterFont fromFont) && !all.TryGetValue(1, out fromFont)) return;
			MasterFont toFont = fromFont;
			if (to == CPServerKind.Cn && !CPServer.CnHas("customProfileTextFonts", fromFont.id))
			{
				if (!all.TryGetValue(1, out toFont)) return;
				text.fontId = toFont.id;
				report.Fonts++;
			}
			TMP_FontAsset fontA = CPServer.LoadFont(from, fromFont.fontName), fontB = CPServer.LoadFont(to, toFont.fontName);
			if (fontA == null || fontB == null) return;

			List<Ink> a = layout.Measure(fontA, text);
			if (a.Count == 0) return;
			bool missing = false;
			foreach (char c in a.Select(x => x.Character).Distinct())
			{
				if (fontA.HasCharacter(c, true, true) && !fontB.HasCharacter(c, true, true))
				{
					report.Characters.Add(c.ToString());
					missing = true;
				}
			}

			bool one = a.All(x => x.Character == a[0].Character);
			if (!missing && (one || a.All(x => !char.IsLetterOrDigit(x.Character))))
			{
				ObjectData o = text.objectData;
				Vector3 place = InCard(o, Bounds(a).center);
				if (a.Count == 1 && TurnElement(text)) a = layout.Measure(fontA, text);
				Fit(text, a, layout, fontB, one);
				o.position = new Float3(o.position.ToVector3() + place - InCard(o, Bounds(layout.Measure(fontB, text)).center));
			}
			else
			{
				// A sentence: the letters themselves differ, so only its edge (or middle) stays where it was.
				Rect was = Bounds(a), now = Bounds(layout.Measure(fontB, text));
				int align = text.type & 0xFF;
				Move(text.objectData, new Vector2(align == (int)HorizontalAlignmentOptions.Center ? was.center.x - now.center.x
					: align == (int)HorizontalAlignmentOptions.Right ? was.xMax - now.xMax : was.xMin - now.xMin, 0f));
			}
		}

		/// <summary>
		/// A &lt;rotate&gt; tag undoes the &lt;scale&gt; before it, so nothing can make such a character wider: the element is
		/// turned instead of it. False when the text has no such tag.
		/// </summary>
		private static bool TurnElement(TextData text)
		{
			ObjectData o = text.objectData;
			// Turned before it is stretched is not turned after.
			if (Mathf.Abs(o.scale.x - o.scale.y) > 0.001f) return false;
			int visible = FirstVisible(text.text);
			Match last = ShapeTag.Matches(text.text).Cast<Match>().LastOrDefault(m => m.Index < visible);
			if (last == null || !last.Groups[2].Success || !last.Value.StartsWith("<rotate", StringComparison.OrdinalIgnoreCase)) return false;
			float angle = float.Parse(last.Groups[2].Value, CultureInfo.InvariantCulture);
			text.text = ShapeTag.Replace(text.text, "");
			o.rotation = new Float4(o.rotation.ToQuaternion() * Quaternion.Euler(0f, 0f, angle));
			return true;
		}

		/// <summary>Changes the size, the width and the letter spacing so that the text is as big with the font as it was.</summary>
		private static void Fit(TextData text, List<Ink> a, Layout layout, TMP_FontAsset font, bool oneCharacter)
		{
			List<Ink> b = layout.Measure(font, text);
			if (b.Count != a.Count) return;
			Rect was = oneCharacter ? a[0].Box : Bounds(a), now = oneCharacter ? b[0].Box : Bounds(b);
			if (was.width < 0.01f || was.height < 0.01f || now.width < 0.01f || now.height < 0.01f) return;
			float size = Mathf.Clamp(was.height / now.height, MinFactor, MaxFactor);
			float width = Mathf.Clamp(was.width / now.width / size, MinFactor, MaxFactor);
			string source = text.text;
			float sourceSize = text.size;
			for (int digits = 4; digits >= 2; digits--)
			{
				text.text = source;
				text.size = sourceSize;
				Scale(text, size, width, digits);
				if (oneCharacter && a.Count > 1) KeepPitch(text, a, layout.Measure(font, text), digits);
				// The game's own limit for a text; only fewer digits can help.
				if (text.text.Length <= Math.Max(CPLimits.GameTextLimit, source.Length)) return;
			}
		}

		private static void Scale(TextData text, float size, float width, int digits)
		{
			if (Mathf.Abs(size - 1f) > 0.002f)
			{
				Match first = SizeTag.Match(text.text);
				bool sized = first.Success && first.Index < FirstVisible(text.text);
				float whole = text.size * size;
				// Within what the game's size slider allows, or else as a tag.
				bool slider = !sized && whole >= CustomProfileUtility.MinTextFontSize && whole <= CustomProfileUtility.MaxTextFontSize;
				// A size in % or em is a part of the slider's.
				text.text = SizeTag.Replace(text.text, m => slider && m.Groups[2].Success && m.Groups[2].Value.ToLowerInvariant() != "px"
					? m.Value : $"<size={Number(Value(m) * size, digits)}{m.Groups[2].Value}>");
				if (slider) text.size = whole;
				else if (!sized) text.text = $"<size={Number(whole, digits)}>" + text.text;
			}
			if (Mathf.Abs(width - 1f) > 0.002f)
			{
				text.text = ScaleTag.IsMatch(text.text)
					? ScaleTag.Replace(text.text, m => $"<scale={Number(Value(m) * width, digits)}>")
					: $"<scale={Number(width, digits)}>" + text.text;
			}
		}

		/// <summary>The same step from one character to the next on a line.</summary>
		private static void KeepPitch(TextData text, List<Ink> a, List<Ink> b, int digits)
		{
			if (b.Count != a.Count || a[0].Line != a[1].Line) return;
			float change = a[1].Box.center.x - a[0].Box.center.x - (b[1].Box.center.x - b[0].Box.center.x);
			if (Mathf.Abs(change) < 0.05f) return;
			text.text = SpaceTag.IsMatch(text.text)
				? SpaceTag.Replace(text.text, m => $"<cspace={Number(Value(m) + change, digits)}>")
				: $"<cspace={Number(change, digits)}>" + text.text;
		}

		private static float Value(Match m) => float.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);

		private static string Number(float value, int digits)
		{
			string s = ((double)value).ToString("G" + digits, CultureInfo.InvariantCulture);
			// G switches to exponents for numbers with more digits than asked for.
			if (s.IndexOf('E') >= 0) s = value.ToString(Mathf.Abs(value) >= 1f ? "0" : "0.####", CultureInfo.InvariantCulture);
			return s.StartsWith("0.") ? s.Substring(1) : s.StartsWith("-0.") ? "-" + s.Substring(2) : s;
		}

		/// <summary>Where the first character that is neither a tag nor a space is.</summary>
		private static int FirstVisible(string s)
		{
			for (int i = 0; i < s.Length; i++)
			{
				int end = s[i] == '<' ? s.IndexOf('>', i) : -1;
				if (end > i) i = end;
				else if (!char.IsWhiteSpace(s[i])) return i;
			}
			return s.Length;
		}

		/// <summary>Where a point of an element's own (scaled, turned) space is, seen from the element's position.</summary>
		private static Vector3 InCard(ObjectData o, Vector2 point) => o.rotation.ToQuaternion() * Vector3.Scale(o.scale.ToVector3(), point);

		/// <summary>Moves an element by a step in its own space.</summary>
		private static void Move(ObjectData o, Vector2 step)
		{
			Vector3 position = o.position.ToVector3() + InCard(o, step);
			o.position = new Float3(position);
		}

		private static Rect Bounds(List<Ink> inks)
		{
			if (inks.Count == 0) return default;
			Rect r = inks[0].Box;
			foreach (Ink ink in inks)
			{
				r = Rect.MinMaxRect(Mathf.Min(r.xMin, ink.Box.xMin), Mathf.Min(r.yMin, ink.Box.yMin), Mathf.Max(r.xMax, ink.Box.xMax), Mathf.Max(r.yMax, ink.Box.yMax));
			}
			return r;
		}

		/// <summary>What one character of a text covers, in the element's space (origin at its middle, y up).</summary>
		private struct Ink
		{
			public char Character;
			public int Line;
			public Rect Box;
		}

		/// <summary>The game's text element, out of sight, to lay texts out with.</summary>
		private sealed class Layout : IDisposable
		{
			private readonly GameObject root;
			private readonly TextMeshProUGUI mesh;

			public Layout()
			{
				root = new GameObject("CPConvert", typeof(Canvas));
				// Inactive, so that the view does not set itself up with a copy of the text per font.
				root.SetActive(false);
				TextContentView view = UnityEngine.Object.Instantiate(UnityEngine.Resources.Load<TextContentView>("CustomProfile/ContentView/TextContentView"), root.transform);
				mesh = view.GetComponentInChildren<TextMeshProUGUI>(true);
				mesh.transform.SetParent(root.transform, false);
				UnityEngine.Object.DestroyImmediate(view.gameObject);
				mesh.gameObject.SetActive(true);
				root.SetActive(true);
			}

			public void Dispose()
			{
				UnityEngine.Object.DestroyImmediate(root);
			}

			public List<Ink> Measure(TMP_FontAsset font, TextData text)
			{
				mesh.font = font;
				mesh.fontSize = text.size;
				mesh.alignment = text.AligmentType;
				mesh.lineSpacing = text.lineSpacing * (font.faceInfo.scale * CustomProfileUtility.TextLineSpacingFactor);
				mesh.text = text.text;
				// As TextContentView.LateUpdate does.
				mesh.rectTransform.sizeDelta = new Vector2(mesh.preferredWidth + 64f, mesh.preferredHeight + 64f);
				mesh.ForceMeshUpdate(true, true);
				var result = new List<Ink>();
				TMP_TextInfo info = mesh.textInfo;
				for (int i = 0; i < info.characterCount; i++)
				{
					TMP_CharacterInfo c = info.characterInfo[i];
					if (!c.isVisible || c.elementType != TMP_TextElementType.Character || c.textElement?.glyph == null) continue;
					// The quad is the glyph plus the same padding on all sides.
					Vector2 right = (c.bottomRight - c.bottomLeft) / 2f, up = (c.topLeft - c.bottomLeft) / 2f;
					float w = c.textElement.glyph.metrics.width, h = c.textElement.glyph.metrics.height;
					float quad = up.magnitude * 2f / c.scale;
					if (quad <= 0f || h <= 0f) continue;
					right *= w / (w + quad - h);
					up *= h / quad;
					Vector2 middle = (c.bottomLeft + c.topRight) / 2f;
					var half = new Vector2(Mathf.Abs(right.x) + Mathf.Abs(up.x), Mathf.Abs(right.y) + Mathf.Abs(up.y));
					result.Add(new Ink { Character = c.character, Line = c.lineNumber, Box = new Rect(middle - half, half * 2f) });
				}
				return result;
			}
		}
	}
}
