using System;
using JetBrains.Annotations;
using Sekai.CustomProfile;
using Sekai.StoryFavorite;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UserProfileView : global::UnityEngine.MonoBehaviour
	{
		public enum ViewType
		{
			Self,
			Other
		}

		public enum Page
		{
			UserInfo,
			GameData
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject root;

		[global::UnityEngine.SerializeField]
		private global::Sekai.CustomProfile.EditUserNameContentView editUserNameContent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.CustomProfile.TwitterContentView twitterContent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.CustomProfile.CommentContentView commentContent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.CustomProfile.TotalPowerContentView totalPowerContentView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.CustomProfile.DeckContentView deckContentView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.CustomProfile.ProfileClearContentView clearContentView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.StoryFavorite.StoryFavoriteContentView storyFavoriteContentView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.CustomProfile.CharacterRankAndChallengeStageContentView characterRankAndChallengeStageContentView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.CustomProfile.HonorDeckContentView honorContentView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.CustomProfile.LeaderCardContentView leaderCardContentView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton leftArrow;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton rightArrow;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] pages;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] carousels;

		private global::Sekai.CustomProfile.GeneralContentViewBase[] generalContents;

		public Page SelectPage { get; set; }

		public string Twitterid => twitterContent.Value;

		public string Comment => commentContent.Value;

		public global::UnityEngine.GameObject Root => root;

		public void SetChangedPlayerNameAction(global::System.Action<string> action)
		{
			editUserNameContent.onValueChanged = action;
		}

		public void Setup(GetUserProfileResponse profileResponse, [global::JetBrains.Annotations.NotNullAttribute] TotalPowerDataModel totalPowerData, Page selectPage = Page.UserInfo)
		{
			leftArrow.onClick.RemoveAllListeners();
			rightArrow.onClick.RemoveAllListeners();
			leftArrow.onClick.AddListener(() =>
			{
				UpdatePageView(Page.UserInfo);
			});
			rightArrow.onClick.AddListener(() =>
			{
				UpdatePageView(Page.GameData);
			});
			if (totalPowerContentView != null)
			{
				totalPowerContentView.Initialize(totalPowerData);
			}
			global::Sekai.CustomProfile.GeneralContentViewBase[] array = new global::Sekai.CustomProfile.GeneralContentViewBase[10] { editUserNameContent, twitterContent, commentContent, totalPowerContentView, deckContentView, clearContentView, storyFavoriteContentView, characterRankAndChallengeStageContentView, honorContentView, null };
			global::Sekai.CustomProfile.LeaderCardContentView leaderCardContentView = this.leaderCardContentView;
			global::Sekai.CustomProfile.GeneralContentViewBase[] array2;
			int num;
			long num2;
			if (leaderCardContentView is not null)
			{
				array[9] = leaderCardContentView;
				generalContents = array;
				array2 = generalContents;
				num = 0;
				num2 = 0L;
			}
			else
			{
				array[9] = leaderCardContentView;
				generalContents = array;
				array2 = generalContents;
				num = 0;
				num2 = 0L;
			}
			while (num < array2.Length)
			{
				array2[(nint)num2].Setup(profileResponse);
				array2 = generalContents;
				num++;
				num2++;
			}
			UpdatePageView(selectPage);
		}

		public void Setup(GetAnotherProfileResponse profileResponse, [global::JetBrains.Annotations.NotNullAttribute] TotalPowerDataModel totalPowerData)
		{
			leftArrow.onClick.RemoveAllListeners();
			rightArrow.onClick.RemoveAllListeners();
			leftArrow.onClick.AddListener(() =>
			{
				UpdatePageView(Page.UserInfo);
			});
			rightArrow.onClick.AddListener(() =>
			{
				UpdatePageView(Page.GameData);
			});
			if (totalPowerContentView != null)
			{
				totalPowerContentView.Initialize(totalPowerData);
			}
			global::Sekai.CustomProfile.GeneralContentViewBase[] array = new global::Sekai.CustomProfile.GeneralContentViewBase[10] { editUserNameContent, twitterContent, commentContent, totalPowerContentView, deckContentView, clearContentView, storyFavoriteContentView, characterRankAndChallengeStageContentView, honorContentView, null };
			global::Sekai.CustomProfile.LeaderCardContentView leaderCardContentView = this.leaderCardContentView;
			global::Sekai.CustomProfile.GeneralContentViewBase[] array2;
			int num;
			long num2;
			if (leaderCardContentView is not null)
			{
				array[9] = leaderCardContentView;
				generalContents = array;
				array2 = generalContents;
				num = 0;
				num2 = 0L;
			}
			else
			{
				array[9] = leaderCardContentView;
				generalContents = array;
				array2 = generalContents;
				num = 0;
				num2 = 0L;
			}
			while (num < array2.Length)
			{
				array2[(nint)num2].Setup(profileResponse);
				array2 = generalContents;
				num++;
				num2++;
			}
			UpdatePageView(Page.UserInfo);
		}

		public void Release()
		{
			global::Sekai.CustomProfile.GeneralContentViewBase[] array = generalContents;
			if (array != null)
			{
				int num = 0;
				long num2 = 0L;
				while (num < array.Length)
				{
					array[(nint)num2].Release();
					array = generalContents;
					num++;
					num2++;
				}
				generalContents = null;
			}
		}

		private void UpdatePageView(Page page)
		{
			SelectPage = page;
			UpdateCarousel(page);
			pages[0].SetActive(page == Page.UserInfo);
			pages[1].SetActive(page == Page.GameData);
			rightArrow.gameObject.SetActive(page == Page.UserInfo);
			leftArrow.gameObject.SetActive(page == Page.GameData);
		}

		private void UpdateCarousel(Page page)
		{
			if (carousels.Count() < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				carousels[(nint)num].SpriteName = ((page != (Page)num2) ? "carousel_h16_dbl" : "carousel_h16_pk");
				if (num2 + 1 >= carousels.Count())
				{
					break;
				}
				num++;
				num2++;
			}
		}
	}
}
