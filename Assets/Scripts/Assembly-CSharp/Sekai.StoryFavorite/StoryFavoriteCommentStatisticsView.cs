using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.StoryFavorite
{
	public class StoryFavoriteCommentStatisticsView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton openCommentDialogButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton subOpenCommentDialogButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh favoriteUserInformationText;

		public void Initialize()
		{
			openCommentDialogButton.gameObject.SetActive(value: true);
			subOpenCommentDialogButton.gameObject.SetActive(value: true);
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		public void SetActiveOpenCommentDialogButton(bool active)
		{
			openCommentDialogButton.gameObject.SetActive(active);
			subOpenCommentDialogButton.interactable = active;
		}

		public void SetOnClickOpenCommentDialogButton(global::System.Action action)
		{
			openCommentDialogButton.RemoveAllAndAddListener(action);
			subOpenCommentDialogButton.RemoveAllAndAddListener(action);
		}

		public void SetFavoriteUserInformationText(string randomPickUserName, int commentedUserCount)
		{
			favoriteUserInformationText.text = GetFavoriteUserInformationText(randomPickUserName, commentedUserCount);
			static string GetFavoriteUserInformationText(string text, int num)
			{
				if (num == 1)
				{
					object[] array = new object[1];
					if (text == null)
					{
						array[0] = text;
						return global::Sekai.WordingManager.GetFormat("MSG_FAVORITE_COMMENT_INFORMATION_SINGLE", array);
					}
					if (text is object)
					{
						array[0] = text;
						return global::Sekai.WordingManager.GetFormat("MSG_FAVORITE_COMMENT_INFORMATION_SINGLE", array);
					}
					throw new global::System.ArrayTypeMismatchException();
				}
				object[] array2 = new object[2];
				if (text != null && !(text is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array2[0] = text;
				object obj2 = num + -1;
				if (obj2 != null)
				{
					if (!(obj2 is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array2[1] = obj2;
					return global::Sekai.WordingManager.GetFormat("MSG_FAVORITE_COMMENT_INFORMATION", array2);
				}
				array2[1] = obj2;
				return global::Sekai.WordingManager.GetFormat("MSG_FAVORITE_COMMENT_INFORMATION", array2);
			}
		}
	}
}
