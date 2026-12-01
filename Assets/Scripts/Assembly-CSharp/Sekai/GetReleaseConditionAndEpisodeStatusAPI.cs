using System;
using CP;
using MessagePack;

namespace Sekai
{
	public sealed class GetReleaseConditionAndEpisodeStatusAPI : APICaller<EmptyRequest, GetReleaseConditionAndEpisodeStatusAPI.Response>
	{
		[global::MessagePack.MessagePackObjectAttribute(false)]
		public class Response
		{
			[global::MessagePack.KeyAttribute("userReleaseConditions")]
			public UserReleaseCondition[] userReleaseConditions;

			[global::MessagePack.KeyAttribute("userEventEpisodeStatuses")]
			public UserEventEpisodeStatus[] userEventEpisodeStatuses;
		}

		public override string Execute(APICore<EmptyRequest, Response>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is APICore<EmptyRequest, Response>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is APICore<EmptyRequest, Response>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call("suite/user/" + global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId + "?isForceAllReload=false&name=user_release_condition,userEventEpisodeStatuses", APICoreParam.Method.GET, APICaller<EmptyRequest, Response>.RequestEmpty, OnCallBack);
		}

		private void OnCallBack(APICore<EmptyRequest, Response> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
