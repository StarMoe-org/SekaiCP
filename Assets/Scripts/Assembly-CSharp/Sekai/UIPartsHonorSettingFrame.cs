using System;
using System.Collections;
using CP;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai
{
	public class UIPartsHonorSettingFrame : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage background;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform contentRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage frameImage;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject currentObject;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject lockObject;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton button;

		private HonorUtility.ViewData data;

		private global::System.Collections.IEnumerator loadHandle;

		public MasterBondsHonor bondsHonor;

		public bool IsLock
		{
			get
			{
				return lockObject.activeSelf;
			}
			private set
			{
				lockObject.SetActive(value);
				global::Sekai.UI.CustomImage customImage = background;
				if (value)
				{
					customImage.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.disable_a50);
					frameImage.color = ColorUtility.FONT_COLOR_DISABLE;
				}
				else
				{
					customImage.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.base_empty1);
					frameImage.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.base_wh);
				}
			}
		}

		public bool IsSelected
		{
			get
			{
				return currentObject.activeSelf;
			}
			set
			{
				currentObject.SetActive(value);
			}
		}

		public global::System.Action<global::Sekai.UIPartsHonorSettingFrame> OnClick { get; set; }

		public void Setup(MasterBondsHonor bondsHonor, bool isLock, HonorSlot honorSlot)
		{
			this.bondsHonor = bondsHonor;
			SetSlot(honorSlot);
			SetScale(UIPartsHonorImage.Size.L);
			button.onClick.RemoveAllListeners();
			button.onClick.AddListener(OnClickCell);
			IsLock = isLock;
			bool activeSelf = lockObject.activeSelf;
			global::Sekai.UI.CustomButton customButton = button;
			if (activeSelf)
			{
				customButton.EnableLongPress = false;
			}
			else
			{
				customButton.EnableLongPress = true;
				customButton.OnLongPressEvent = OnLongPress;
			}
			currentObject.SetActive(value: false);
		}

		private void OnLongPress()
		{
			bool activeSelf = lockObject.activeSelf;
			HonorReleaseInfoSubWindowDialog honorReleaseInfoSubWindowDialog = ScreenManager.Instance.ShowSubWindowDialog<HonorReleaseInfoSubWindowDialog>(null, null, allowCloseExternal: true, DialogType.HonorReleaseInfoSubWindowDialog);
			MasterBondsHonor master;
			int level;
			if (activeSelf)
			{
				master = bondsHonor;
				level = 1;
			}
			else
			{
				UserBondsHonor bondHonor = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetBondHonor(bondsHonor.id);
				master = bondsHonor;
				level = bondHonor.level;
			}
			honorReleaseInfoSubWindowDialog.Setup(master, level);
		}

		private void OnClickCell()
		{
			if (lockObject.activeSelf)
			{
				ScreenManager.Instance.ShowSubWindowDialog<HonorReleaseInfoSubWindowDialog>(null, null, allowCloseExternal: true, DialogType.HonorReleaseInfoSubWindowDialog).Setup(bondsHonor, 1);
			}
			else
			{
				OnClick?.Invoke(this);
			}
		}

		public void SetSlot(HonorSlot slotType)
		{
			contentRect.sizeDelta = HonorUtility.GetSlotSize(slotType);
			MasterBondsHonor masterBondsHonor = bondsHonor;
			frameImage.SpriteName = HonorUtility.GetFrameSpriteName(masterBondsHonor.Rarity, slotType);
		}

		public void SetScale(UIPartsHonorImage.Size sizeType)
		{
			global::UnityEngine.RectTransform rectTransform = contentRect;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			float scaleFactorValue = HonorUtility.GetScaleFactorValue(sizeType);
			rectTransform.localScale = new global::UnityEngine.Vector3
			{
				x = x * scaleFactorValue,
				y = y * scaleFactorValue,
				z = z * scaleFactorValue
			};
		}
	}
}
