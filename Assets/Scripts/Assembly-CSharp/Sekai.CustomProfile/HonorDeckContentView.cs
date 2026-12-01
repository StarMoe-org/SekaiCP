using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class HonorDeckContentView : GeneralContentViewBase
	{
		[global::System.SerializableAttribute]
		public struct HonorViewInfo
		{
			public global::Sekai.UI.CustomButton button;

			public global::UnityEngine.GameObject[] subObjs;
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.HonorSettingEntrance honorSettingEntrance;

		[global::UnityEngine.SerializeField]
		private HonorViewInfo[] honorViewInfo;

		public override void Setup(global::Sekai.GetUserProfileResponse source)
		{
			if (source.userProfile == null)
			{
				return;
			}
			global::Sekai.UserHonorMission[] userHonorMissions = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetHonorMissionMap().Values.ToArray();
			global::Sekai.UserProfileHonor[] userProfileHonors = source.userProfileHonors;
			honorSettingEntrance.Setup((userProfileHonors == null) ? new global::System.Collections.Generic.List<global::Sekai.UserProfileHonor>() : new global::System.Collections.Generic.List<global::Sekai.UserProfileHonor>(userProfileHonors), userHonorMissions);
			HonorViewInfo[] array = honorViewInfo;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				if (num >= array.Length)
				{
					return;
				}
				global::Sekai.UI.CustomButton button = array[(nint)num2].button;
				if (button is null)
				{
					break;
				}
				global::UnityEngine.GameObject[] subObjs = array[(nint)num2].subObjs;
				button.enabled = true;
				if (subObjs.Length >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						subObjs[(nint)num3].SetActive(value: true);
						if (num4 + 1 >= subObjs.Length)
						{
							break;
						}
						num3 = (uint)(num4 + 1);
						num4++;
					}
				}
				array = honorViewInfo;
				num2 = (uint)(num + 1);
				num++;
			}
			throw new global::System.NullReferenceException();
		}

		public override void Setup(global::Sekai.GetAnotherProfileResponse source)
		{
			if (source.userProfile == null)
			{
				return;
			}
			global::Sekai.UserProfileHonor[] userProfileHonors = source.userProfileHonors;
			global::Sekai.UserHonorMission[] userHonorMissions = source.userHonorMissions;
			global::Sekai.HonorSettingEntrance honorSettingEntrance;
			global::System.Collections.Generic.List<global::Sekai.UserProfileHonor> profileHonors;
			if (userProfileHonors != null)
			{
				if (global::Sekai.Utility.UserDataUtility.IsOwnBlockedUser(source.user.userId))
				{
					honorSettingEntrance = this.honorSettingEntrance;
					profileHonors = new global::System.Collections.Generic.List<global::Sekai.UserProfileHonor>();
				}
				else
				{
					honorSettingEntrance = this.honorSettingEntrance;
					profileHonors = new global::System.Collections.Generic.List<global::Sekai.UserProfileHonor>(source.userProfileHonors);
				}
			}
			else
			{
				honorSettingEntrance = this.honorSettingEntrance;
				profileHonors = new global::System.Collections.Generic.List<global::Sekai.UserProfileHonor>();
			}
			honorSettingEntrance.Setup(profileHonors, userHonorMissions);
			HonorViewInfo[] array = honorViewInfo;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				if (num >= array.Length)
				{
					return;
				}
				global::Sekai.UI.CustomButton button = array[(nint)num2].button;
				if (button is null)
				{
					break;
				}
				global::UnityEngine.GameObject[] subObjs = array[(nint)num2].subObjs;
				button.enabled = false;
				if (subObjs.Length >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						subObjs[(nint)num3].SetActive(value: false);
						if (num4 + 1 >= subObjs.Length)
						{
							break;
						}
						num3 = (uint)(num4 + 1);
						num4++;
					}
				}
				array = honorViewInfo;
				num2 = (uint)(num + 1);
				num++;
			}
			throw new global::System.NullReferenceException();
		}

		public override void Release()
		{
		}
	}
}
