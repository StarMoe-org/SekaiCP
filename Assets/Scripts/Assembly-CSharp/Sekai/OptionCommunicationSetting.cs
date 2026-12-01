using System;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class OptionCommunicationSetting : global::UnityEngine.MonoBehaviour
	{
		private const int STORY_FAVORITE_TOGGLE_ON_INDEX = 0;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomScrollRect scrollRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup friendRequestToggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup displayStoryFavoriteToggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton blockListButton;

		private FriendRequestStatus prevStatus;

		private bool initialized;

		public global::System.Action OnPushedListManagementButton { get; set; }

		public void Setup(ApplicationLocalSettings settings, bool enabledBlockListButton)
		{
			scrollRect.content.anchoredPosition = global::UnityEngine.Vector2.zero;
			UserConfig userConfig = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserConfig;
			FriendRequestStatus? friendRequestStatus2;
			bool flag;
			if (userConfig != null)
			{
				FriendRequestStatus friendRequestStatus = userConfig.FriendRequestStatus;
				friendRequestStatus2 = null;
				friendRequestStatus2 = friendRequestStatus;
				flag = friendRequestStatus2.HasValue;
			}
			else
			{
				friendRequestStatus2 = null;
				flag = false;
			}
			friendRequestToggle.IndexToggles.ForEach((global::Sekai.UI.CustomToggle toggle, int _) =>
			{
				toggle.enabled = true;
			});
			displayStoryFavoriteToggle.IndexToggles.ForEach((global::Sekai.UI.CustomToggle toggle, int _) =>
			{
				toggle.enabled = true;
			});
			if (flag)
			{
				prevStatus = friendRequestStatus2.Value;
				SetupObject(friendRequestToggle, friendRequestStatus2.Value, settings.HideStoryFavoriteComment);
			}
			friendRequestToggle.IndexToggles.ForEach((global::Sekai.UI.CustomToggle toggle, int _) =>
			{
				toggle.enabled = enabledBlockListButton;
			});
			blockListButton.enabled = enabledBlockListButton;
			if (blockListButton != null)
			{
				blockListButton.enabled = enabledBlockListButton;
				blockListButton.onClick.RemoveAllListeners();
				blockListButton.onClick.AddListener(OnPushedBlockListButton);
			}
			initialized = true;
		}

		public void UpdateLocalData(ApplicationLocalSettings settings)
		{
			if (initialized)
			{
				settings.HideStoryFavoriteComment = displayStoryFavoriteToggle.SelectedIndex != 0;
			}
		}

		private void SetupObject(global::Sekai.UI.CustomIndexToggleGroup toggleGroup, FriendRequestStatus status, bool isHideStoryFavoriteComment)
		{
			toggleGroup.SelectedIndex = (int)status;
			displayStoryFavoriteToggle.SelectedIndex = (isHideStoryFavoriteComment ? 1 : 0);
		}

		private void OnPushedBlockListButton()
		{
			ScreenManager.Instance.PushUIScreen(MenuScreenType.BlockList);
			OnPushedListManagementButton?.Invoke();
		}

		public FriendRequestStatus GetFriendRequestStatus()
		{
			if (initialized)
			{
				return (FriendRequestStatus)friendRequestToggle.SelectedIndex;
			}
			UserConfig userConfig = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserConfig;
			if (userConfig == null)
			{
				return FriendRequestStatus.all;
			}
			FriendRequestStatus friendRequestStatus = userConfig.FriendRequestStatus;
			FriendRequestStatus? friendRequestStatus2 = null;
			friendRequestStatus2 = friendRequestStatus;
			if (friendRequestStatus2.HasValue)
			{
				return friendRequestStatus2.Value;
			}
			return FriendRequestStatus.all;
		}
	}
}
