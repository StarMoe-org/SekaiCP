using System;
using CP;

namespace Sekai.CustomProfile
{
	public class PutUserSetProfileAPI : global::Sekai.APICaller<global::Sekai.CustomProfile.UserSetCustomProfileRequest, global::Sekai.SuiteUserCommonResponse>
	{
		private readonly UserSetCustomProfileRequest request;

		public PutUserSetProfileAPI(int? profileId)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.customProfileId = profileId;
			request = new UserSetCustomProfileRequest(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata);
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.CustomProfile.UserSetCustomProfileRequest, global::Sekai.SuiteUserCommonResponse>.OnAPIEventHandler onFinish)
		{
			if (onFinish != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onFinish);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.CustomProfile.UserSetCustomProfileRequest, global::Sekai.SuiteUserCommonResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.CustomProfile.UserSetCustomProfileRequest, global::Sekai.SuiteUserCommonResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId)}", global::Sekai.APICoreParam.Method.PUT, request, OnReceivecResponce);
		}

		private void OnReceivecResponce(global::Sekai.APICore<global::Sekai.CustomProfile.UserSetCustomProfileRequest, global::Sekai.SuiteUserCommonResponse> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
