using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using CP.API;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.Api;
using Sekai.ApiData;

namespace Sekai.Service
{
	public sealed class CustomMusicScorePublishedSearchAuthorService : ServiceBase
	{
		private readonly long _authorId;

		private bool _isAuthorNotFound;

		[global::JetBrains.Annotations.NotNullAttribute]
		private global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> _result;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::Sekai.UserFriendProfile _authorProfile;

		public CustomMusicScorePublishedSearchAuthorService(long authorId)
		{
			_authorId = authorId;
			_isAuthorNotFound = false;
			_result = (global::Sekai.ApiData.UserCustomMusicScorePublishedResponse[])global::System.Linq.Enumerable.Empty<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>();
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserCustomMusicScorePublishedListAuthorResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				_result = apiCore.Response.userCustomMusicScorePublishedList;
				_authorProfile = apiCore.Response.userCustomMusicScoreAuthorProfile;
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
		}

		private void OnInterruption()
		{
		}

		private global::Sekai.APIErrorHandleActionAssign OverrideAPIErrorChangeHandler(global::CP.UnityWebRequestClient httpInfo, global::Sekai.ClientErrorInfomation clientErrorInfo)
		{
			if (clientErrorInfo.Response.ErrorCode == "user_not_found")
			{
				_isAuthorNotFound = true;
				status = Status.Error;
				return new global::Sekai.APIErrorHandleActionAssign(string.Empty, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			}
			return null;
		}
	}
}
