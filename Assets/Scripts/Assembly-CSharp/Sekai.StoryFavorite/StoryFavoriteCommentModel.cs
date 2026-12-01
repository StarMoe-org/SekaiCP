namespace Sekai.StoryFavorite
{
	public sealed class StoryFavoriteCommentModel
	{
		public long UserId { get; }

		public string UserName { get; }

		public global::Sekai.StoryType StoryType { get; }

		public int StoryId { get; }

		public string Comment { get; }

		public bool IsSpoiler { get; }

		public StoryFavoriteCommentModel(FriendStoryFavoriteComment friendStoryFavoriteComment, global::Sekai.StoryType storyType, int storyId)
		{
			UserId = friendStoryFavoriteComment.friendUserId;
			UserName = friendStoryFavoriteComment.friendName;
			StoryType = storyType;
			StoryId = storyId;
			Comment = friendStoryFavoriteComment.comment;
			IsSpoiler = friendStoryFavoriteComment.isSpoiler;
		}
	}
}
