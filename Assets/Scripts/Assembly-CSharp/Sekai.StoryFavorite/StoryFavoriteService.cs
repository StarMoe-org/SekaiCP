using System;
using CP;
using Cysharp.Threading.Tasks;

namespace Sekai.StoryFavorite
{
	public sealed class StoryFavoriteService : IStoryFavoriteService
	{
		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.StoryFavorite.FriendStoryFavoriteStatus[]> GetFriendStoryFavoriteStatusesAsync(global::Sekai.StoryType storyType)
		{
			FriendStoryFavoriteStatus[] array;
			global::Cysharp.Threading.Tasks.UniTaskStatus status;
			try
			{
				global::Cysharp.Threading.Tasks.UniTaskCompletionSource<global::Sekai.StoryFavorite.FriendStoryFavoriteStatus[]> apiAwaiter = new global::Cysharp.Threading.Tasks.UniTaskCompletionSource<global::Sekai.StoryFavorite.FriendStoryFavoriteStatus[]>();
				global::Sekai.APIExecutor.Instance.Execute(new GetFriendStoryFavoriteStatusesAPI(storyType), (global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.StoryFavorite.GetFriendStoryFavoriteStatusesResponse> x) =>
				{
					if (x.CurrentState == global::Sekai.APIState.SuccessComplete)
					{
						GetFriendStoryFavoriteStatusesResponse response = x.Response;
						apiAwaiter.TrySetResult(response.friendStoryFavoriteStatuses);
					}
				}, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Restart, showLoadingIndicator: false);
				array = await apiAwaiter.Task;
				status = apiAwaiter.Task.Status;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				array = global::System.Array.Empty<FriendStoryFavoriteStatus>();
				return array;
			}
			if (array == null || status != global::Cysharp.Threading.Tasks.UniTaskStatus.Succeeded)
			{
				array = global::System.Array.Empty<FriendStoryFavoriteStatus>();
			}
			else
			{
				return array;
			}
			return array;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.StoryFavorite.FriendStoryFavoriteComment[]> GetFriendStoryFavoriteCommentsAsync(global::Sekai.StoryType storyType, int storyId)
		{
			FriendStoryFavoriteComment[] array;
			global::Cysharp.Threading.Tasks.UniTaskStatus status;
			try
			{
				global::Cysharp.Threading.Tasks.UniTaskCompletionSource<global::Sekai.StoryFavorite.FriendStoryFavoriteComment[]> apiAwaiter = new global::Cysharp.Threading.Tasks.UniTaskCompletionSource<global::Sekai.StoryFavorite.FriendStoryFavoriteComment[]>();
				global::Sekai.APIExecutor.Instance.Execute(new GetFriendStoryFavoriteCommentsAPI(storyType, storyId), (global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.StoryFavorite.GetFriendStoryFavoriteCommentsResponse> x) =>
				{
					if (x.CurrentState == global::Sekai.APIState.SuccessComplete)
					{
						GetFriendStoryFavoriteCommentsResponse response = x.Response;
						apiAwaiter.TrySetResult(response.friendStoryFavoriteComments);
					}
				}, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Restart);
				array = await apiAwaiter.Task;
				status = apiAwaiter.Task.Status;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				array = global::System.Array.Empty<FriendStoryFavoriteComment>();
				return array;
			}
			if (array == null || status != global::Cysharp.Threading.Tasks.UniTaskStatus.Succeeded)
			{
				array = global::System.Array.Empty<FriendStoryFavoriteComment>();
			}
			else
			{
				return array;
			}
			return array;
		}

		public async global::Cysharp.Threading.Tasks.UniTask PostMyStoryFavoriteCommentsAsync(global::Sekai.StoryType storyType, int storyId, string comment, bool isSpoiler)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(comment))
				{
					comment = string.Empty;
				}
				global::Cysharp.Threading.Tasks.UniTaskCompletionSource apiAwaiter = new global::Cysharp.Threading.Tasks.UniTaskCompletionSource();
				global::Sekai.APIExecutor instance = global::Sekai.APIExecutor.Instance;
				PostMyStoryFavoriteCommentRequest postMyStoryFavoriteCommentRequest = new PostMyStoryFavoriteCommentRequest();
				postMyStoryFavoriteCommentRequest.storyType = storyType.ToString();
				postMyStoryFavoriteCommentRequest.storyId = storyId;
				postMyStoryFavoriteCommentRequest.comment = comment;
				postMyStoryFavoriteCommentRequest.isSpoiler = isSpoiler;
				instance.Execute(new PostMyStoryFavoriteCommentAPI(postMyStoryFavoriteCommentRequest), (global::Sekai.APICore<global::Sekai.StoryFavorite.PostMyStoryFavoriteCommentRequest, global::Sekai.SuiteUserCommonResponse> x) =>
				{
					global::Sekai.APIState currentState = x.CurrentState;
					global::Cysharp.Threading.Tasks.UniTaskCompletionSource uniTaskCompletionSource = apiAwaiter;
					if (currentState == global::Sekai.APIState.SuccessComplete)
					{
						uniTaskCompletionSource.TrySetResult();
					}
					else
					{
						uniTaskCompletionSource.TrySetCanceled();
					}
				}, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Restart);
				await apiAwaiter.Task;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PutMyStoryFavoriteCommentsAsync(global::Sekai.StoryType storyType, int storyId, string comment, bool isSpoiler)
		{
			try
			{
				global::Cysharp.Threading.Tasks.UniTaskCompletionSource apiAwaiter = new global::Cysharp.Threading.Tasks.UniTaskCompletionSource();
				global::Sekai.APIExecutor instance = global::Sekai.APIExecutor.Instance;
				PutMyStoryFavoriteCommentRequest putMyStoryFavoriteCommentRequest = new PutMyStoryFavoriteCommentRequest();
				putMyStoryFavoriteCommentRequest.storyType = storyType.ToString();
				putMyStoryFavoriteCommentRequest.storyId = storyId;
				putMyStoryFavoriteCommentRequest.comment = comment;
				putMyStoryFavoriteCommentRequest.isSpoiler = isSpoiler;
				instance.Execute(new PutMyStoryFavoriteCommentAPI(putMyStoryFavoriteCommentRequest), (global::Sekai.APICore<global::Sekai.StoryFavorite.PutMyStoryFavoriteCommentRequest, global::Sekai.EmptyResponse> x) =>
				{
					global::Sekai.APIState currentState = x.CurrentState;
					global::Cysharp.Threading.Tasks.UniTaskCompletionSource uniTaskCompletionSource = apiAwaiter;
					if (currentState == global::Sekai.APIState.SuccessComplete)
					{
						uniTaskCompletionSource.TrySetResult();
					}
					else
					{
						uniTaskCompletionSource.TrySetCanceled();
					}
				}, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Restart);
				await apiAwaiter.Task;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public global::Cysharp.Threading.Tasks.UniTask DeleteMyStoryFavoriteCommentAsync(global::Sekai.StoryType storyType, int storyId)
		{
			return PutMyStoryFavoriteCommentsAsync(storyType, storyId, null, isSpoiler: false);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PostStoryFavoriteCommunityReportAsync(long reportedUserId, string storyType, int storyId, global::Sekai.CommunityReportUtility.CommunityReportType[] communityReportTypeList)
		{
			global::Cysharp.Threading.Tasks.UniTaskCompletionSource apiAwaiter = new global::Cysharp.Threading.Tasks.UniTaskCompletionSource();
			global::Sekai.CommunityReportUtility.ExecuteStoryFavoriteCommunityReport(reportedUserId, storyType, storyId, communityReportTypeList, () =>
			{
				apiAwaiter.TrySetResult();
			});
			await apiAwaiter.Task;
		}

		public async global::Cysharp.Threading.Tasks.UniTask PostShareStoryFavoriteAsync(int shareNo, string storyType, int storyId)
		{
			try
			{
				global::Cysharp.Threading.Tasks.UniTaskCompletionSource apiAwaiter = new global::Cysharp.Threading.Tasks.UniTaskCompletionSource();
				global::Sekai.APIExecutor instance = global::Sekai.APIExecutor.Instance;
				PostShareStoryFavoriteRequest postShareStoryFavoriteRequest = new PostShareStoryFavoriteRequest();
				postShareStoryFavoriteRequest.shareNo = shareNo;
				postShareStoryFavoriteRequest.storyType = storyType;
				postShareStoryFavoriteRequest.storyId = storyId;
				instance.Execute(new PostShareStoryFavoriteAPI(postShareStoryFavoriteRequest), (global::Sekai.APICore<global::Sekai.StoryFavorite.PostShareStoryFavoriteRequest, global::Sekai.SuiteUserCommonResponse> x) =>
				{
					global::Sekai.APIState currentState = x.CurrentState;
					global::Cysharp.Threading.Tasks.UniTaskCompletionSource uniTaskCompletionSource = apiAwaiter;
					if (currentState == global::Sekai.APIState.SuccessComplete)
					{
						uniTaskCompletionSource.TrySetResult();
					}
					else
					{
						uniTaskCompletionSource.TrySetCanceled();
					}
				}, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Restart);
				await apiAwaiter.Task;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public bool GetDisplayStoryFavoriteCommentSettingData()
		{
			return !global::Sekai.ApplicationLocalSettings.LoadFromStorage().HideStoryFavoriteComment;
		}

		public async global::Cysharp.Threading.Tasks.UniTask DeleteShareStoryFavoriteAsync(int shareNo)
		{
			try
			{
				global::Cysharp.Threading.Tasks.UniTaskCompletionSource apiAwaiter = new global::Cysharp.Threading.Tasks.UniTaskCompletionSource();
				global::Sekai.APIExecutor instance = global::Sekai.APIExecutor.Instance;
				DeleteShareStoryFavoriteRequest deleteShareStoryFavoriteRequest = new DeleteShareStoryFavoriteRequest();
				deleteShareStoryFavoriteRequest.shareNo = shareNo;
				instance.Execute(new DeleteShareStoryFavoriteAPI(deleteShareStoryFavoriteRequest), (global::Sekai.APICore<global::Sekai.StoryFavorite.DeleteShareStoryFavoriteRequest, global::Sekai.SuiteUserCommonResponse> x) =>
				{
					global::Sekai.APIState currentState = x.CurrentState;
					global::Cysharp.Threading.Tasks.UniTaskCompletionSource uniTaskCompletionSource = apiAwaiter;
					if (currentState == global::Sekai.APIState.SuccessComplete)
					{
						uniTaskCompletionSource.TrySetResult();
					}
					else
					{
						uniTaskCompletionSource.TrySetCanceled();
					}
				}, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Restart);
				await apiAwaiter.Task;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.StoryFavorite.UserStoryComment[]> GetMyStoryFavoriteCommentsAsync()
		{
			UserStoryComment[] array;
			global::Cysharp.Threading.Tasks.UniTaskStatus status;
			try
			{
				global::Cysharp.Threading.Tasks.UniTaskCompletionSource<global::Sekai.StoryFavorite.UserStoryComment[]> apiAwaiter = new global::Cysharp.Threading.Tasks.UniTaskCompletionSource<global::Sekai.StoryFavorite.UserStoryComment[]>();
				global::Sekai.APIExecutor.Instance.Execute(new GetStoryFavoriteCommentAPI(), (global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.StoryFavorite.GetStoryFavoriteCommentResponse> x) =>
				{
					global::Sekai.APIState currentState = x.CurrentState;
					global::Cysharp.Threading.Tasks.UniTaskCompletionSource<global::Sekai.StoryFavorite.UserStoryComment[]> uniTaskCompletionSource = apiAwaiter;
					if (currentState == global::Sekai.APIState.SuccessComplete)
					{
						uniTaskCompletionSource.TrySetResult(x.Response.userStoryFavorites);
					}
					else
					{
						uniTaskCompletionSource.TrySetCanceled();
					}
				}, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Restart);
				array = await apiAwaiter.Task;
				status = apiAwaiter.Task.Status;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				array = global::System.Array.Empty<UserStoryComment>();
				return array;
			}
			if (array == null || status != global::Cysharp.Threading.Tasks.UniTaskStatus.Succeeded)
			{
				array = global::System.Array.Empty<UserStoryComment>();
			}
			else
			{
				return array;
			}
			return array;
		}
	}
}
