using System;
using CP;

namespace Sekai.StoryFavorite
{
	public sealed class GetFriendStoryFavoriteStatusesAPI : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.StoryFavorite.GetFriendStoryFavoriteStatusesResponse>
	{
		private global::Sekai.StoryType storyType;

		public GetFriendStoryFavoriteStatusesAPI(global::Sekai.StoryType storyType)
		{
			this.storyType = storyType;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.StoryFavorite.GetFriendStoryFavoriteStatusesResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.StoryFavorite.GetFriendStoryFavoriteStatusesResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.StoryFavorite.GetFriendStoryFavoriteStatusesResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId)}/story-favorite/friend/status/{storyType}", global::Sekai.APICoreParam.Method.GET, global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.StoryFavorite.GetFriendStoryFavoriteStatusesResponse>.RequestEmpty, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.StoryFavorite.GetFriendStoryFavoriteStatusesResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
