using System;
using CP;

namespace Sekai
{
	public class CustomProfileCollectionGachaExecuteAPI : APICaller<CustomProfileCollectionGachaExecuteRequest, CustomProfileCollectionGachaExecuteResponse>
	{
		private readonly string customProfileGachaId;

		private readonly string customProfileGachaBehaviourId;

		private CustomProfileCollectionGachaExecuteRequest request;

		public CustomProfileCollectionGachaExecuteAPI(int customProfileGachaId, int customProfileGachaBehaviourId, int virtualLiveId)
		{
			this.customProfileGachaId = ((int)customProfileGachaId).ToString();
			this.customProfileGachaBehaviourId = ((int)customProfileGachaBehaviourId).ToString();
			request = new CustomProfileCollectionGachaExecuteRequest(virtualLiveId);
		}

		public override string Execute(APICore<CustomProfileCollectionGachaExecuteRequest, CustomProfileCollectionGachaExecuteResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is APICore<CustomProfileCollectionGachaExecuteRequest, CustomProfileCollectionGachaExecuteResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is APICore<CustomProfileCollectionGachaExecuteRequest, CustomProfileCollectionGachaExecuteResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			string[] array = new string[6]
			{
				"user/",
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userRegistration.userId.ToString(),
				"/custom-profile-gacha/",
				null,
				null,
				null
			};
			int num = array.Length;
			array[3] = customProfileGachaId;
			array[4] = "/custom-profile-gacha-behavior/";
			array[5] = customProfileGachaBehaviourId;
			return Call(string.Concat(array), APICoreParam.Method.PUT, request, OnFinish);
		}

		private void OnFinish(APICore<CustomProfileCollectionGachaExecuteRequest, CustomProfileCollectionGachaExecuteResponse> apiCore)
		{
			if (apiCore.Result.State == APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
