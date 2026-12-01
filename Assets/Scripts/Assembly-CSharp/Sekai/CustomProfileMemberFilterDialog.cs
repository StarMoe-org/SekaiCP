using System.Collections.Generic;
using UnityEngine;

namespace Sekai
{
	public class CustomProfileMemberFilterDialog : CharacterFilterDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _rarityFilterRoot;

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox[] _rarityTypeCheckBoxes;

		public void SetFilterRarityTypes(CardRarityFilterType[] rarity)
		{
			_rarityFilterRoot.SetActive(value: true);
			int i = 0;
			UIPartsCheckBox[] rarityTypeCheckBoxes = _rarityTypeCheckBoxes;
			int num = 0;
			long num2 = 0L;
			while (num < rarityTypeCheckBoxes.Length)
			{
				rarityTypeCheckBoxes[(nint)num2].Check = rarity.Any((CardRarityFilterType type) => i == (int)type);
				int num3 = i;
				i = num3 + 1;
				rarityTypeCheckBoxes = _rarityTypeCheckBoxes;
				num = num3 + 1;
				num2 = (uint)(num3 + 1);
			}
		}

		public CardRarityFilterType[] GetFilterRarityTypes()
		{
			global::System.Collections.Generic.List<global::Sekai.CardRarityFilterType> list = new global::System.Collections.Generic.List<global::Sekai.CardRarityFilterType>();
			UIPartsCheckBox[] rarityTypeCheckBoxes = _rarityTypeCheckBoxes;
			int num = 0;
			long num2 = 0L;
			while (num < rarityTypeCheckBoxes.Length)
			{
				if (rarityTypeCheckBoxes[(nint)num2].Check)
				{
					list.Add((CardRarityFilterType)num);
					rarityTypeCheckBoxes = _rarityTypeCheckBoxes;
				}
				num++;
				num2++;
			}
			return list.ToArray();
		}

		public void SetActiveRarityFilter(bool active)
		{
			_rarityFilterRoot.SetActive(active);
		}
	}
}
