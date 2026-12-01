using System;
using CP;

namespace Sekai.CustomProfile
{
	public class PutUserUpdateProfileAPI : global::Sekai.APICaller<global::Sekai.CustomProfile.UserSaveCustomProfileRequest, global::Sekai.SuiteUserCommonResponse>
	{
		private readonly int profileId;

		private readonly UserSaveCustomProfileRequest request;

		public PutUserUpdateProfileAPI(int profileId, UserSaveCustomProfileRequest request)
		{
			this.request = request;
			this.profileId = profileId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.CustomProfile.UserSaveCustomProfileRequest, global::Sekai.SuiteUserCommonResponse>.OnAPIEventHandler onFinish)
		{
			if (onFinish != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onFinish);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.CustomProfile.UserSaveCustomProfileRequest, global::Sekai.SuiteUserCommonResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.CustomProfile.UserSaveCustomProfileRequest, global::Sekai.SuiteUserCommonResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId)}/custom-profile/{profileId}", global::Sekai.APICoreParam.Method.PUT, request, OnReceivecResponce);
		}

		private void OnReceivecResponce(global::Sekai.APICore<global::Sekai.CustomProfile.UserSaveCustomProfileRequest, global::Sekai.SuiteUserCommonResponse> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
