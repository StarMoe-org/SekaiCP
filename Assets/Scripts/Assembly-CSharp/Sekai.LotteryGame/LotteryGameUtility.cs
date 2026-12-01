using System;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;

namespace Sekai.LotteryGame
{
	public static class LotteryGameUtility
	{
		public static float PlayShakeSESpeed => 10f;

		public static float PlayShakeSEIntervalTimeSec => 0.3f;

		public static global::System.Collections.Generic.List<global::Sekai.LotteryGame.UserOmikuji> GetUserOmikujis(int groupId)
		{
			global::System.Collections.Generic.List<global::Sekai.LotteryGame.UserOmikuji> list = new global::System.Collections.Generic.List<global::Sekai.LotteryGame.UserOmikuji>(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.omikujis.Length);
			UserOmikuji[] omikujis = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.omikujis;
			int num = 4;
			long num2 = 4L;
			while (num + -4 < omikujis.Length)
			{
				UserOmikuji[] omikujis2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.omikujis;
				if ((uint)(num + -4) >= (uint)omikujis2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (omikujis2[(nint)(num2 + -4L)].omikujiGroupId == groupId)
				{
					UserOmikuji[] omikujis3 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.omikujis;
					if ((uint)(num + -4) >= (uint)omikujis3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
					list.Add(omikujis3[(nint)(num2 + -4L)]);
				}
				omikujis = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.omikujis;
				num++;
				num2++;
			}
			return list;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask RunGameAsync(MasterOmikujiGroup omikujiGroup, MasterOmikujiCost cost)
		{
			global::Sekai.APICore<global::Sekai.LotteryGame.RequestOmikuji, global::Sekai.LotteryGame.ResponseOmikuji> apiCore = null;
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => apiCore == null);
			global::Sekai.APICore<global::Sekai.LotteryGame.RequestOmikuji, global::Sekai.LotteryGame.ResponseOmikuji> aPICore = apiCore;
			if (aPICore.Response != null)
			{
				MasterOmikuji masterOmikuji = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterOmikuji(apiCore.Response.omikujiId);
				global::Sekai.ScreenManager.Instance.AddScreen(global::Sekai.MenuScreenType.LotteryGame);
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.LotteryGame));
			}
			else
			{
				global::Sekai.ClientErrorResponse response = aPICore.Result.ClientErrorInfo.Response;
				global::CP.LogUtility.LogError(response.ErrorCode + " " + response.ErrorMessage);
			}
		}

		public static void ShowProvisionDialog(MasterOmikujiGroup group)
		{
		}

		public static MasterOmikuji GetMasterOmikujOf(int omikujiId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterOmikuji(omikujiId);
		}

		public static MasterOmikujiGroup GetMasterOmikujiGroupOf(int groupId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterOmikujiGroup(groupId);
		}

		public static global::System.Collections.Generic.List<global::Sekai.LotteryGame.MasterOmikujiCost> GetMasterCostsOf(int groupId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterOmikujiCosts(groupId);
		}

		public static global::System.Collections.Generic.List<global::Sekai.LotteryGame.MasterOmikujiReward> GetMasterRewardOf(int groupId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.getMasterOmikujiRewards(groupId);
		}
	}
}
