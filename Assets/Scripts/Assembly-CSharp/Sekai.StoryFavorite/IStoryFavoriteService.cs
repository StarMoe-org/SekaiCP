using Cysharp.Threading.Tasks;

namespace Sekai.StoryFavorite
{
	public interface IStoryFavoriteService
	{
		global::Cysharp.Threading.Tasks.UniTask<global::Sekai.StoryFavorite.FriendStoryFavoriteStatus[]> GetFriendStoryFavoriteStatusesAsync(global::Sekai.StoryType storyType);

		global::Cysharp.Threading.Tasks.UniTask<global::Sekai.StoryFavorite.FriendStoryFavoriteComment[]> GetFriendStoryFavoriteCommentsAsync(global::Sekai.StoryType storyType, int storyId);

		global::Cysharp.Threading.Tasks.UniTask PostMyStoryFavoriteCommentsAsync(global::Sekai.StoryType storyType, int storyId, string comment, bool isSpoiler);

		global::Cysharp.Threading.Tasks.UniTask PutMyStoryFavoriteCommentsAsync(global::Sekai.StoryType storyType, int storyId, string comment, bool isSpoiler);

		global::Cysharp.Threading.Tasks.UniTask DeleteMyStoryFavoriteCommentAsync(global::Sekai.StoryType storyType, int storyId);

		global::Cysharp.Threading.Tasks.UniTask PostStoryFavoriteCommunityReportAsync(long reportedUserId, string storyType, int storyId, global::Sekai.CommunityReportUtility.CommunityReportType[] communityReportTypeList);

		global::Cysharp.Threading.Tasks.UniTask PostShareStoryFavoriteAsync(int shareNo, string storyType, int storyId);

		global::Cysharp.Threading.Tasks.UniTask DeleteShareStoryFavoriteAsync(int shareNo);

		bool GetDisplayStoryFavoriteCommentSettingData();
	}
}
