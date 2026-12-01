using CP;

namespace Sekai.StoryFavorite
{
	public sealed class PutMyStoryFavoriteCommentAPI : global::Sekai.APICaller<global::Sekai.StoryFavorite.PutMyStoryFavoriteCommentRequest, global::Sekai.EmptyResponse>
	{
		private readonly PutMyStoryFavoriteCommentRequest request;

		public PutMyStoryFavoriteCommentAPI(PutMyStoryFavoriteCommentRequest request)
		{
			this.request = request;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.StoryFavorite.PutMyStoryFavoriteCommentRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				AddCallback(onCallBackResponse);
			}
			return Call($"user/{(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId)}/story-favorite/comment", global::Sekai.APICoreParam.Method.PUT, request, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.StoryFavorite.PutMyStoryFavoriteCommentRequest, global::Sekai.EmptyResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
