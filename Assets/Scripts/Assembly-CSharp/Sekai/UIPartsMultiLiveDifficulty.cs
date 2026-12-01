using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsMultiLiveDifficulty : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsMusicDifficulty musicDifficulty;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh difficultyText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _customMusicScoreIcon;

		public void SetViewDifficulty(string difficulty, bool showIcon = false)
		{
			difficultyText.text = difficulty.ToUpper();
			if (global::System.Enum.TryParse<MusicDifficulty>(difficulty, ignoreCase: true, out var result))
			{
				musicDifficulty.Setup(result);
			}
			if (_customMusicScoreIcon != null)
			{
				_customMusicScoreIcon.gameObject.SetActive(showIcon);
			}
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
