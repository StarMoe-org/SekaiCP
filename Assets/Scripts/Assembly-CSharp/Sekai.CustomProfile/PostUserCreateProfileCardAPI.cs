using System;
using CP;

namespace Sekai.CustomProfile
{
	public class PostUserCreateProfileCardAPI : global::Sekai.APICaller<global::Sekai.CustomProfile.UserSaveCustomProfileCardRequest, global::Sekai.SuiteUserCommonResponse>
	{
		private readonly int profileId;

		private readonly int cardId;

		private readonly UserSaveCustomProfileCardRequest request;

		public PostUserCreateProfileCardAPI(int profileId, int cardId, UserSaveCustomProfileCardRequest request)
		{
			this.request = request;
			this.profileId = profileId;
			this.cardId = cardId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.CustomProfile.UserSaveCustomProfileCardRequest, global::Sekai.SuiteUserCommonResponse>.OnAPIEventHandler onFinish)
		{
			if (onFinish != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onFinish);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.CustomProfile.UserSaveCustomProfileCardRequest, global::Sekai.SuiteUserCommonResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.CustomProfile.UserSaveCustomProfileCardRequest, global::Sekai.SuiteUserCommonResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId)}/custom-profile/{profileId}/custom-profile-card/{cardId}", global::Sekai.APICoreParam.Method.POST, request, OnReceivecResponce);
		}

		private void OnReceivecResponce(global::Sekai.APICore<global::Sekai.CustomProfile.UserSaveCustomProfileCardRequest, global::Sekai.SuiteUserCommonResponse> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
