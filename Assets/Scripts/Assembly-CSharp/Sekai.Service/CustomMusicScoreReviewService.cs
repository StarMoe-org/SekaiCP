using CP;
using CP.API;
using Cysharp.Threading.Tasks;
using Sekai.Api;

namespace Sekai.Service
{
	public sealed class CustomMusicScoreReviewService : ServiceBase
	{
		private bool _isAlreadyReviewed;

		private bool _isNotFound;

		private bool _isDeleted;

		private bool _isBanned;

		private string _userCustomMusicScoreId;

		private global::Sekai.APIErrorHandleActionAssign OverrideAPIErrorChangeHandler(global::CP.UnityWebRequestClient httpInfo, global::Sekai.ClientErrorInfomation clientErrorInfo)
		{
			switch (clientErrorInfo.Response.ErrorCode)
			{
			case "custom_music_score_already_reviewed":
				_isAlreadyReviewed = true;
				status = Status.Error;
				return new global::Sekai.APIErrorHandleActionAssign(string.Empty, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			case "custom_music_score_not_found":
				_isNotFound = true;
				status = Status.Error;
				return new global::Sekai.APIErrorHandleActionAssign(string.Empty, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			case "custom_music_score_deleted":
				_isDeleted = true;
				status = Status.Error;
				return new global::Sekai.APIErrorHandleActionAssign(string.Empty, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			case "custom_music_score_banned":
				_isBanned = true;
				status = Status.Error;
				return new global::Sekai.APIErrorHandleActionAssign(string.Empty, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			default:
				return null;
			}
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUser> apiCore)
		{
			Status status;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
			base.status = status;
		}

		private void OnInterruption()
		{
			status = Status.Error;
		}
	}
}
