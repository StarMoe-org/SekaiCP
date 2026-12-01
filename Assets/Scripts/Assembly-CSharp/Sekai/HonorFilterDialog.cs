using UnityEngine;

namespace Sekai
{
	public class HonorFilterDialog : Common2ButtonDialog
	{
		public struct FilterData
		{
			public bool BonusON { get; set; }

			public bool BonusOFF { get; set; }

			public FilterData(bool bonusON, bool bonusOFF)
			{
				this.BonusON = bonusON;
				this.BonusOFF = bonusOFF;
			}

			public bool IsChanged(FilterData target)
			{
				bool flag = BonusON;
				if (target.BonusON != flag)
				{
					return true;
				}
				bool flag2 = BonusOFF;
				return ((target.BonusOFF ? 1uL : 0uL) << 8 != 0L) ^ flag2;
			}

			public bool IsFiltering()
			{
				if (BonusON)
				{
					return !BonusOFF;
				}
				return true;
			}
		}

		[global::UnityEngine.SerializeField]
		protected UIPartsCheckBox checkBonusON;

		[global::UnityEngine.SerializeField]
		protected UIPartsCheckBox checkBonusOFF;

		public FilterData Data { get; set; }

		public void Setup(FilterData data)
		{
			UIPartsCheckBox uIPartsCheckBox = checkBonusON;
			Data = data;
			uIPartsCheckBox.Check = data.BonusON;
			checkBonusON.OnCheckValueChanged = OnChangeBonusON;
			checkBonusOFF.Check = (data.BonusOFF ? 1uL : 0uL) << 8 != 0L;
			checkBonusOFF.OnCheckValueChanged = OnChangeBonusOFF;
		}

		private void OnChangeBonusON(bool check)
		{
			FilterData filterData = Data;
			Data = new FilterData(check, (uint)((filterData.BonusON ? 1 : 0) | (int)((filterData.BonusOFF ? 1u : 0u) << 8)) > 255u);
		}

		private void OnChangeBonusOFF(bool check)
		{
			Data = new FilterData(((FilterData)Data).BonusON, check);
		}
	}
}
