using UnityEngine;

namespace Sekai.CPEditor
{
	/// <summary>
	/// Card editor limits set on the start panel instead of the game's own values: how many elements a card may hold
	/// (master config custom_profile_max_place_content_count) and how many characters a text element takes (the text
	/// input's characterLimit in the prefab). Read live, so a change applies the next time the editor asks.
	/// </summary>
	public static class CPLimits
	{
		private const string PrefElements = "CP_LIMIT_ELEMENTS";
		private const string PrefText = "CP_LIMIT_TEXT";

		/// <summary>Highest element limit the panel accepts; every element is a live view in the editor.</summary>
		public const int MaxElements = 999;
		public const int MaxText = 9999;
		/// <summary>The text input's limit in the game's prefab, shown on the panel.</summary>
		public const int GameTextLimit = 60;

		/// <summary>0 = the master data value.</summary>
		public static int ElementsOverride
		{
			get => Mathf.Clamp(PlayerPrefs.GetInt(PrefElements, 0), 0, MaxElements);
			set
			{
				PlayerPrefs.SetInt(PrefElements, Mathf.Clamp(value, 0, MaxElements));
				PlayerPrefs.Save();
			}
		}

		/// <summary>-1 = the game's value, 0 = no limit, otherwise the character count.</summary>
		public static int TextOverride
		{
			get => Mathf.Clamp(PlayerPrefs.GetInt(PrefText, -1), -1, MaxText);
			set
			{
				PlayerPrefs.SetInt(PrefText, Mathf.Clamp(value, -1, MaxText));
				PlayerPrefs.Save();
			}
		}

		public static int Elements(int masterValue)
		{
			int value = ElementsOverride;
			return value > 0 ? value : masterValue;
		}

		/// <summary>The characterLimit for a text input whose prefab value is <paramref name="gameValue"/> (0 = none).</summary>
		public static int TextLength(int gameValue)
		{
			int value = TextOverride;
			return value >= 0 ? value : gameValue;
		}
	}
}
