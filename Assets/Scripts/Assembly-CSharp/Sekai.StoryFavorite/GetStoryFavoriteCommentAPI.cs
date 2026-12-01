using CP;

namespace Sekai.StoryFavorite
{
	public sealed class GetStoryFavoriteCommentAPI : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.StoryFavorite.GetStoryFavoriteCommentResponse>
	{
		private readonly global::Sekai.EmptyRequest request;

		public GetStoryFavoriteCommentAPI()
		{
			request = new global::Sekai.EmptyRequest();
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.StoryFavorite.GetStoryFavoriteCommentResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				AddCallback(onCallBackResponse);
			}
			return Call($"user/{(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId)}/story-favorite/comment", global::Sekai.APICoreParam.Method.GET, request, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.StoryFavorite.GetStoryFavoriteCommentResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
