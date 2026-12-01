using System;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class HonorSettingEntrance : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform mainRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject mainEmpty;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform sub1Root;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject sub1Empty;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform sub2Root;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject sub2Empty;

		private global::System.Collections.Generic.List<global::Sekai.IUIPartsHonor> honors;

		public global::System.Action<global::Sekai.HonorSlot> OnClickHonor { get; set; }

		public void Setup(global::System.Collections.Generic.List<global::Sekai.UserProfileHonor> profileHonors, UserHonorMission[] userHonorMissions)
		{
			try
			{
				global::System.Collections.Generic.List<global::Sekai.IUIPartsHonor> list = honors;
				if (list != null)
				{
					for (int num = 0; num < list.Count; num++)
					{
						list[num].Release();
						list = honors;
					}
					honors = null;
				}
				global::Sekai.UI.CustomButton component = mainRoot.GetComponent<global::Sekai.UI.CustomButton>();
				component.onClick.RemoveAllListeners();
				component.onClick.AddListener(OnClickMain);
				global::Sekai.UI.CustomButton component2 = sub1Root.GetComponent<global::Sekai.UI.CustomButton>();
				component2.onClick.RemoveAllListeners();
				component2.onClick.AddListener(OnClickSub1);
				global::Sekai.UI.CustomButton component3 = sub2Root.GetComponent<global::Sekai.UI.CustomButton>();
				component3.onClick.RemoveAllListeners();
				component3.onClick.AddListener(OnClickSub2);
				profileHonors.Sort((UserProfileHonor a, UserProfileHonor b) => a.seq - b.seq);
				global::UnityEngine.RectTransform[] array = new global::UnityEngine.RectTransform[3] { mainRoot, sub1Root, sub2Root };
				global::UnityEngine.GameObject[] array2 = new global::UnityEngine.GameObject[3] { mainEmpty, sub1Empty, sub2Empty };
				global::Sekai.UI.CustomButton[] array3 = new global::Sekai.UI.CustomButton[3] { component, component2, component3 };
				honors = new global::System.Collections.Generic.List<global::Sekai.IUIPartsHonor>(array.Length);
				if (profileHonors.Count >= 1)
				{
					int num2 = 0;
					while (true)
					{
						int seq = profileHonors[num2].seq;
						IUIPartsHonor honor = HonorUtility.Instantiate(missionProgress: HonorUtility.TryFindUserHonorMissionProgress(profileHonors[num2], userHonorMissions), profileHonor: profileHonors[num2], transform: array[seq + -1], slot: (seq == 1) ? HonorSlot.main : HonorSlot.sub1);
						array3[seq + -1].OnLongPressEvent = () =>
						{
							this.OnLongPressHonor(honor);
						};
						array3[seq + -1].EnableLongPress = true;
						array2[seq + -1].SetActive(value: false);
						honors.Add(honor);
						if (num2 + 1 >= profileHonors.Count)
						{
							break;
						}
						num2++;
					}
				}
				int uiIndex = 0;
				if (array3.Length < 1)
				{
					return;
				}
				int num3;
				do
				{
					if (profileHonors.Find((UserProfileHonor x) => x.seq + -1 == uiIndex) == null)
					{
						array2[uiIndex].SetActive(value: true);
						global::Sekai.UI.CustomButton customButton = array3[uiIndex];
						customButton.EnableLongPress = false;
						customButton.OnLongPressEvent = null;
					}
					num3 = uiIndex;
					uiIndex = num3 + 1;
				}
				while (num3 + 1 < array3.Length);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void OnClickMain()
		{
			OnClickHonor?.Invoke(HonorSlot.main);
			TransitionSettingScreen(HonorSlot.main);
		}

		private void OnClickSub1()
		{
			OnClickHonor?.Invoke(HonorSlot.sub1);
			TransitionSettingScreen(HonorSlot.sub1);
		}

		private void OnClickSub2()
		{
			OnClickHonor?.Invoke(HonorSlot.sub2);
			TransitionSettingScreen(HonorSlot.sub2);
		}

		private void OnLongPressHonor(IUIPartsHonor honor)
		{
			HonorReleaseInfoSubWindowDialog honorReleaseInfoSubWindowDialog = ScreenManager.Instance.ShowSubWindowDialog<HonorReleaseInfoSubWindowDialog>(null, null, allowCloseExternal: true, DialogType.HonorReleaseInfoSubWindowDialog);
			switch (honor.Type)
			{
			case HonorType.normal:
				honorReleaseInfoSubWindowDialog.Setup(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(honor.Id), global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetHonor(honor.Id).level);
				break;
			case HonorType.bonds:
				honorReleaseInfoSubWindowDialog.Setup(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondsHonor(honor.Id), global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetBondHonor(honor.Id).level);
				break;
			}
		}

		private void TransitionSettingScreen(HonorSlot slot)
		{
			ScreenManager.Instance.PushUIScreen(MenuScreenType.HonorSetting);
		}

		public void Unload()
		{
			global::System.Collections.Generic.List<global::Sekai.IUIPartsHonor> list = honors;
			for (int num = 0; num < list.Count; num++)
			{
				list[num].Release();
				list = honors;
			}
			int count = list.Count;
			list.Clear();
		}
	}
}
