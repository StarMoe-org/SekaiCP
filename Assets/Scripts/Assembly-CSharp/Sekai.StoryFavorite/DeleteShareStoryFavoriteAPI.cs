using CP;

namespace Sekai.StoryFavorite
{
	public sealed class DeleteShareStoryFavoriteAPI : global::Sekai.APICaller<global::Sekai.StoryFavorite.DeleteShareStoryFavoriteRequest, global::Sekai.SuiteUserCommonResponse>
	{
		private readonly DeleteShareStoryFavoriteRequest request;

		public DeleteShareStoryFavoriteAPI(DeleteShareStoryFavoriteRequest request)
		{
			this.request = request;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.StoryFavorite.DeleteShareStoryFavoriteRequest, global::Sekai.SuiteUserCommonResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				AddCallback(onCallBackResponse);
			}
			return Call($"user/{(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId)}/story-favorite/{request.shareNo}", global::Sekai.APICoreParam.Method.DELETE, request, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.StoryFavorite.DeleteShareStoryFavoriteRequest, global::Sekai.SuiteUserCommonResponse> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
