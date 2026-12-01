using System;
using CP;

namespace Sekai.StoryFavorite
{
	public sealed class GetFriendStoryFavoriteCommentsAPI : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.StoryFavorite.GetFriendStoryFavoriteCommentsResponse>
	{
		private global::Sekai.StoryType storyType;

		private int storyId;

		public GetFriendStoryFavoriteCommentsAPI(global::Sekai.StoryType storyType, int storyId)
		{
			this.storyType = storyType;
			this.storyId = storyId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.StoryFavorite.GetFriendStoryFavoriteCommentsResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.StoryFavorite.GetFriendStoryFavoriteCommentsResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.StoryFavorite.GetFriendStoryFavoriteCommentsResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId)}/story-favorite/friend/comment/{storyType}/{storyId}", global::Sekai.APICoreParam.Method.GET, global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.StoryFavorite.GetFriendStoryFavoriteCommentsResponse>.RequestEmpty, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.StoryFavorite.GetFriendStoryFavoriteCommentsResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
