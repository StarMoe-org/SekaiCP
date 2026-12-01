using System;
using System.Collections.Generic;
using System.Text;
using CP;

namespace Sekai.CustomProfile
{
	public class DeleteUserProfileCardAPI : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.SuiteUserCommonResponse>
	{
		private readonly int profileId;

		private readonly int[] customProfileCardIds;

		public DeleteUserProfileCardAPI(int profileId, int cardId)
		{
			this.profileId = profileId;
			customProfileCardIds = new int[1] { cardId };
		}

		public DeleteUserProfileCardAPI(int profileId, global::System.Collections.Generic.List<int> customProfileCardIds)
		{
			this.profileId = profileId;
			this.customProfileCardIds = customProfileCardIds.ToArray();
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUserCommonResponse>.OnAPIEventHandler onFinish)
		{
			if (onFinish != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onFinish);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUserCommonResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUserCommonResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			global::System.Text.StringBuilder stringBuilder2 = stringBuilder.AppendFormat("user/{0}/custom-profile/{1}/custom-profile-card", global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, profileId);
			int[] array = customProfileCardIds;
			if (array.Length != 0)
			{
				global::System.Text.StringBuilder stringBuilder3 = stringBuilder.AppendFormat("?customProfileCardId={0}", array[0]);
				int[] array2 = customProfileCardIds;
				long num = 9L;
				while (num + -8L < array2.Length)
				{
					global::System.Text.StringBuilder stringBuilder4 = stringBuilder.AppendFormat("&customProfileCardId={0}", array2[(nint)(num + -8L)]);
					array2 = customProfileCardIds;
					num++;
				}
			}
			else
			{
				global::CP.LogUtility.LogError("削除するカードIDが指定されていません");
			}
			return Call(stringBuilder.ToString(), global::Sekai.APICoreParam.Method.DELETE, null, OnReceivecResponce);
		}

		private void OnReceivecResponce(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUserCommonResponse> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
