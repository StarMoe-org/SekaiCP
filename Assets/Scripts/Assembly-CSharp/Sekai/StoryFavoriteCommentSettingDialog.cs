using System;
using System.Collections.Generic;
using Sekai.Extensions;
using Sekai.StoryFavorite;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class StoryFavoriteCommentSettingDialog : Common2ButtonDialog
	{
		public sealed class ViewData
		{
			public global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData cellData { get; set; }

			public string LastInputComment { get; set; }

			public bool LastIsSpoiler { get; set; }
		}

		private const string DIALOG_TITLE_WORDING_KEY = "WORD_FAVORITE_COMMENT";

		private const int NO_SPOILER_TOGGLE_INDEX = 1;

		private const int HAS_SPOILER_TOGGLE_INDEX = 0;

		[global::UnityEngine.SerializeField]
		private global::Sekai.StoryFavorite.StoryFavoriteListCell storyBannerCell;

		[global::UnityEngine.SerializeField]
		private global::Sekai.StoryFavorite.StoryFavoriteCommentInputField commentInputField;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton commentInputFieldButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup spoilerToggleGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton storyBannerButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomScrollRect inputFieldScrollRect;

		public string Comment => commentInputField.text;

		public bool IsSpoiler { get; private set; }

		public static StoryFavoriteCommentSettingDialog Create(global::System.Action onClickOK)
		{
			return ScreenManager.Instance.Show2ButtonDialog<StoryFavoriteCommentSettingDialog>(DialogType.StoryFavoriteCommentSettingDialog, "WORD_FAVORITE_COMMENT", null, "WORD_SETTING", "WORD_CANCEL", onClickOK, null, DisplayLayerType.Layer_Dialog, DialogSize.Manual, allowCloseExternal: false);
		}

		public void Setup(ViewData viewData)
		{
			storyBannerButton.interactable = false;
			storyBannerCell.Setup(viewData.cellData);
			storyBannerCell.HideOptions();
			bool lastIsSpoiler = viewData.LastIsSpoiler;
			global::Sekai.UI.CustomIndexToggleGroup customIndexToggleGroup = spoilerToggleGroup;
			IsSpoiler = lastIsSpoiler;
			customIndexToggleGroup.SetSelectedIndexWithoutNotify((lastIsSpoiler ? 1 : 0) ^ 1);
			spoilerToggleGroup.OnSelectedIndexChanged = (int index) =>
			{
				IsSpoiler = index == 0;
			};
			commentInputField.SetTextWithoutNotify(viewData.LastInputComment);
			commentInputField.onValueChanged.RemoveAllListeners();
			commentInputField.onValueChanged.AddListener((string comment) =>
			{
				positiveButton.enabled = ValidateComment(comment);
				commentInputField.SetTextWithoutNotify(UITextUtility.ChangeNonBreakingSpace(comment));
			});
			commentInputField.onEndEdit.RemoveAllListeners();
			commentInputField.onEndEdit.AddListener(OnEndEdit);
			commentInputFieldButton.RemoveAllAndAddListener(() =>
			{
				commentInputField.ActivateInputField();
			});
		}

		public void ResetVerticalNormalizedPosition()
		{
			inputFieldScrollRect.verticalNormalizedPosition = 1f;
		}

		public (string comment, bool isSpoiler) GetCommentData()
		{
			string text = commentInputField.text;
			bool item = IsSpoiler;
			(string, bool) tuple = default;
			return (comment: text, isSpoiler: item);
		}

		private void OnEndEdit(string text)
		{
			global::System.Collections.Generic.List<char> list = new global::System.Collections.Generic.List<char>();
			if (text.Length >= 1)
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				while (true)
				{
					char c = text[num];
					global::Sekai.StoryFavorite.StoryFavoriteCommentInputField storyFavoriteCommentInputField = commentInputField;
					if (storyFavoriteCommentInputField is null)
					{
						throw new global::System.NullReferenceException();
					}
					if (num2 <= 49 && num3 < storyFavoriteCommentInputField.characterLimit)
					{
						if (c == '\n' || c.ToString() == global::System.Environment.NewLine)
						{
							num2++;
						}
						list.Add(c);
						num3++;
					}
					if (num + 1 >= text.Length)
					{
						break;
					}
					num++;
				}
			}
			int count = list.Count;
			if (count >= 1)
			{
				while (list[count + -1] == '\n')
				{
					list.RemoveAt(list.Count + -1);
					count = list.Count;
					if (count < 1)
					{
						break;
					}
				}
			}
			string text2 = new string(list.ToArray());
			commentInputField.text = text2;
			positiveButton.enabled = ValidateComment(text2);
		}

		private bool ValidateComment(string comment)
		{
			if (string.IsNullOrEmpty(comment))
			{
				return true;
			}
			return commentInputField.IsValidTextAreaHeight();
		}
	}
}
