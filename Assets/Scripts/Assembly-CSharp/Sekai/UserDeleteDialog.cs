using System;
using System.Collections.Generic;
using CP;
using JetBrains.Annotations;
using Sekai.Mysekai;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UserDeleteDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh playerIDText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh playerNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh rankText;

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox checkBox;

		public void Setup()
		{
			positiveButton.CoverImage.gameObject.SetActive(value: true);
			positiveButton.interactable = false;
			checkBox.OnCheckValueChanged = (bool isOn) =>
			{
				global::UnityEngine.GameObject gameObject = positiveButton.CoverImage.gameObject;
				if (gameObject is null)
				{
					throw new global::System.NullReferenceException();
				}
				gameObject.SetActive(!isOn);
				positiveButton.interactable = isOn;
			};
			onClickOK = CheckLinkPlatform;
			playerNameText.text = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.name;
			rankText.text = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.rank.ToString();
			playerIDText.text = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.userId.ToString();
		}

		private void CheckLinkPlatform()
		{
		}

		private void DeleteCache()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.DeleteMasterCache();
			global::System.Collections.Generic.List<global::System.Type> list = new global::System.Collections.Generic.List<global::System.Type>();
			list.Add(typeof(LimitedTitleLocalCacheData));
			PersistentDataUtility.DeleteAllDataWithIgnore(list);
			ApplicationLocalSettings.DeleteCache();
			ACLocalCacheData.DeleteCache();
			MultiLiveLocalCacheData.DeleteCache();
			MusicSettingDataList.DeleteCache();
			ReadHistoryData.DeleteCache();
			UsageHistoryData.DeleteCache();
			StreamingLiveLocalCacheData.DeleteCache();
			global::Sekai.Mysekai.MysekaiRecordSettingDataList.DeleteCache();
			UserMvDeckData.DeleteCache();
			StampViewLocalSetting.DeleteCache();
			MVOnlyDeckCacheData.DeleteCache();
			StampMissionRuleSlideLocalCacheData.DeleteCache();
			DeckCardOrderLocalSettings.DeleteCache();
			global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Delete();
		}

		private void ShowFailedAccountDeleteDialog()
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_ERROR", "MSG_API_CLIENT_ERROR", "WORD_OK", null, DisplayLayerType.Layer_Overlay);
		}
	}
}
