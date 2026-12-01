using CP;

namespace Sekai.StoryFavorite
{
	public sealed class PostShareStoryFavoriteAPI : global::Sekai.APICaller<global::Sekai.StoryFavorite.PostShareStoryFavoriteRequest, global::Sekai.SuiteUserCommonResponse>
	{
		private readonly PostShareStoryFavoriteRequest request;

		public PostShareStoryFavoriteAPI(PostShareStoryFavoriteRequest request)
		{
			this.request = request;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.StoryFavorite.PostShareStoryFavoriteRequest, global::Sekai.SuiteUserCommonResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				AddCallback(onCallBackResponse);
			}
			long userId = global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId;
			return Call($"user/{userId}/story-favorite/{request.shareNo}/{request.storyType}/{request.storyId}", global::Sekai.APICoreParam.Method.POST, request, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.StoryFavorite.PostShareStoryFavoriteRequest, global::Sekai.SuiteUserCommonResponse> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
