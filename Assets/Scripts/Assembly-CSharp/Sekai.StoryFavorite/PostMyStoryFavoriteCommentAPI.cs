using CP;

namespace Sekai.StoryFavorite
{
	public sealed class PostMyStoryFavoriteCommentAPI : global::Sekai.APICaller<global::Sekai.StoryFavorite.PostMyStoryFavoriteCommentRequest, global::Sekai.SuiteUserCommonResponse>
	{
		private readonly PostMyStoryFavoriteCommentRequest request;

		public PostMyStoryFavoriteCommentAPI(PostMyStoryFavoriteCommentRequest request)
		{
			this.request = request;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.StoryFavorite.PostMyStoryFavoriteCommentRequest, global::Sekai.SuiteUserCommonResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				AddCallback(onCallBackResponse);
			}
			return Call($"user/{(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId)}/story-favorite/comment", global::Sekai.APICoreParam.Method.POST, request, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.StoryFavorite.PostMyStoryFavoriteCommentRequest, global::Sekai.SuiteUserCommonResponse> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
