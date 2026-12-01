using System.Linq;
using Sekai.Extensions;
using Sekai.StoryFavorite;
using UnityEngine;

namespace Sekai
{
	public class StorySelectInfoView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.StoryFavorite.StoryFavoriteCommentStatisticsView commentStatisticsView;

		public global::Sekai.StoryFavorite.StoryFavoriteCommentStatisticsView CommentStatisticsView => commentStatisticsView;

		public void Initialize()
		{
			commentStatisticsView.Initialize();
		}

		public void SetupCommentStatisticsView(IMasterStory masterStory, global::Sekai.StoryFavorite.FriendStoryFavoriteStatus friendStoryFavoriteStatus)
		{
			if (new global::Sekai.StoryFavorite.StoryFavoriteService().GetDisplayStoryFavoriteCommentSettingData())
			{
				string randomPickUserName = friendStoryFavoriteStatus.favoriteFriendNames.RandomPick();
				string[] favoriteFriendNames = friendStoryFavoriteStatus.favoriteFriendNames;
				commentStatisticsView.SetFavoriteUserInformationText(randomPickUserName, favoriteFriendNames.Length);
				commentStatisticsView.SetOnClickOpenCommentDialogButton(async () =>
				{
					ScreenManager.Instance.DisableTapScreen(this);
					global::Sekai.StoryFavorite.FriendStoryFavoriteComment[] source = await new global::Sekai.StoryFavorite.StoryFavoriteService().GetFriendStoryFavoriteCommentsAsync(masterStory.StoryType, friendStoryFavoriteStatus.storyId);
					StoryFavoriteCommentListDialog.Create().Setup(new StoryFavoriteCommentListDialog.ViewData
					{
						CommentModels = source.Select((global::Sekai.StoryFavorite.FriendStoryFavoriteComment x) => new global::Sekai.StoryFavorite.StoryFavoriteCommentModel(x, masterStory.StoryType, friendStoryFavoriteStatus.storyId)).ToArray()
					});
					ScreenManager.Instance.EnableTapScreen(this);
				});
				global::Sekai.StoryFavorite.FriendStoryFavoriteStatus friendStoryFavoriteStatus2 = friendStoryFavoriteStatus;
				commentStatisticsView.SetActiveOpenCommentDialogButton(friendStoryFavoriteStatus2.isExistComment);
				commentStatisticsView.Show();
			}
			else
			{
				commentStatisticsView.Hide();
			}
		}
	}
}
