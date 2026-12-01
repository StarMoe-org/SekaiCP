using System;
using UnityEngine;

namespace Sekai
{
	public class UIPartsHonorSettingHonorFrame : UIPartsHonorSettingCellBase<UIPartsHonorSettingHonorFrame>
	{
		public MasterHonor honor;

		public UserHonor userHonor;

		public HonorRarity Rarity
		{
			get
			{
				if (honor.Rarity.HasValue)
				{
					return honor.Rarity.Value;
				}
				int level = userHonor?.level ?? 1;
				MasterHonorLevel masterHonorLevel = honor.levels.FirstOrDefault((MasterHonorLevel x) => x.level == level);
				if (masterHonorLevel == null)
				{
					MasterHonorLevel[] levels = honor.levels;
					int num = levels.Length;
					if (num == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					masterHonorLevel = levels[num + -1];
				}
				return masterHonorLevel.HonorRarity;
			}
		}

		public void Setup(MasterHonor honor, UserHonor userHonor, bool isLock, HonorSlot honorSlot)
		{
			this.honor = honor;
			this.userHonor = userHonor;
			SetupCommon(isLock, honorSlot);
		}

		protected override void ShowReleaseInfoDialog()
		{
			ScreenManager.Instance.ShowSubWindowDialog<HonorReleaseInfoSubWindowDialog>(null, null, allowCloseExternal: true, DialogType.HonorReleaseInfoSubWindowDialog).Setup(honor, userHonor?.level ?? 1);
		}

		public override void SetSlot(HonorSlot slotType)
		{
			contentRect.sizeDelta = HonorUtility.GetSlotSize(slotType);
			frameImage.SpriteName = HonorUtility.GetFrameSpriteName(Rarity, slotType);
		}

		public override void SetScale(UIPartsHonorImage.Size sizeType)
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
