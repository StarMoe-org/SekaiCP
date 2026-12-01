using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class CardSelectGachaFilterData
	{
		[global::MessagePack.KeyAttribute("FilterUnit")]
		public CardList.FilterUnit FilterUnit;

		[global::MessagePack.KeyAttribute("FilterAttribute")]
		public CardList.FilterAttribute FilterAttribute;

		[global::MessagePack.KeyAttribute("FilterAlreadyHaveChara")]
		public CharaTicketItemFilterDialog.FilterAlreadyHave FilterAlreadyHaveChara;

		[global::MessagePack.KeyAttribute("FilterCostumes")]
		public CardList.FilterCostumeType[] FilterCostumes = EnumUtility.GetValues<CardList.FilterCostumeType>();

		[global::MessagePack.KeyAttribute("FilterTypes")]
		public global::System.Collections.Generic.Dictionary<global::Sekai.CardSupplyType, bool> FilterSupplyTypes = new global::System.Collections.Generic.Dictionary<global::Sekai.CardSupplyType, bool>();

		[global::MessagePack.KeyAttribute("SortOrderByAsc")]
		public bool SortOrderByAsc;

		[global::MessagePack.KeyAttribute("SelectedCharacterIds")]
		public int[] SelectedCharacterIds;

		[global::MessagePack.IgnoreMemberAttribute]
		public int[] FilterTargetCharacterIds { get; private set; }

		public CardSelectGachaFilterData()
		{
			FilterSupplyTypes = new global::System.Collections.Generic.Dictionary<global::Sekai.CardSupplyType, bool>
			{
				{
					CardSupplyType.bloom_festival_limited,
					true
				},
				{
					CardSupplyType.unit_event_limited,
					true
				},
				{
					CardSupplyType.colorful_festival_limited,
					true
				},
				{
					CardSupplyType.term_limited,
					true
				},
				{
					CardSupplyType.normal,
					true
				}
			};
			SelectedCharacterIds = new int[0];
		}

		public bool IsFiltered()
		{
			if (FilterUnit == CardList.FilterUnit.All)
			{
				if (FilterAttribute != CardList.FilterAttribute.All)
				{
					return true;
				}
				if (FilterAlreadyHaveChara != CharaTicketItemFilterDialog.FilterAlreadyHave.All)
				{
					return true;
				}
				if (FilterSupplyTypes.Values.Any((bool isChecked) => !isChecked))
				{
					return true;
				}
				CardList.FilterCostumeType[] filterCostumes = FilterCostumes;
				if (filterCostumes == null)
				{
					throw new global::System.NullReferenceException();
				}
				CardList.FilterCostumeType[] values = EnumUtility.GetValues<CardList.FilterCostumeType>();
				if (filterCostumes.Length != values.Length)
				{
					return true;
				}
				int[] array = FilterTargetCharacterIds;
				if (array != null)
				{
					int num = array.Length;
					if (num == 0)
					{
						return false;
					}
					if (SelectedCharacterIds.Length == num)
					{
						return false;
					}
					return true;
				}
				return false;
			}
			return true;
		}

		public void EnableSupplType(CardSupplyType supplyType)
		{
			if (FilterSupplyTypes.ContainsKey(supplyType))
			{
				FilterSupplyTypes[supplyType] = true;
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"不正な提供種別です > {supplyType}");
			}
		}

		public void DisableSupplType(CardSupplyType supplyType)
		{
			if (FilterSupplyTypes.ContainsKey(supplyType))
			{
				FilterSupplyTypes[supplyType] = false;
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"不正な提供種別です > {supplyType}");
			}
		}

		public void SetFilterTargetCharacterIds(int[] characterIds)
		{
			FilterTargetCharacterIds = characterIds;
		}

		public CardSelectGachaFilterData Copy()
		{
			CardSelectGachaFilterData cardSelectGachaFilterData = new CardSelectGachaFilterData();
			CardList.FilterUnit filterUnit = FilterUnit;
			CardList.FilterAttribute filterAttribute = FilterAttribute;
			cardSelectGachaFilterData.FilterUnit = filterUnit;
			cardSelectGachaFilterData.FilterAttribute = filterAttribute;
			cardSelectGachaFilterData.FilterAlreadyHaveChara = FilterAlreadyHaveChara;
			cardSelectGachaFilterData.SortOrderByAsc = SortOrderByAsc;
			CardList.FilterCostumeType[] array = FilterCostumes?.ToArray();
			if (array == null)
			{
				array = cardSelectGachaFilterData.FilterCostumes;
			}
			cardSelectGachaFilterData.FilterCostumes = array;
			int[] array2 = SelectedCharacterIds?.ToArray();
			if (array2 == null)
			{
				array2 = cardSelectGachaFilterData.SelectedCharacterIds;
			}
			cardSelectGachaFilterData.SelectedCharacterIds = array2;
			global::System.Collections.Generic.Dictionary<global::Sekai.CardSupplyType, bool> filterSupplyTypes = FilterSupplyTypes;
			if (filterSupplyTypes == null)
			{
				filterSupplyTypes = cardSelectGachaFilterData.FilterSupplyTypes;
			}
			cardSelectGachaFilterData.FilterSupplyTypes = new global::System.Collections.Generic.Dictionary<global::Sekai.CardSupplyType, bool>(filterSupplyTypes);
			int[] array3 = FilterTargetCharacterIds?.ToArray();
			if (array3 == null)
			{
				array3 = new int[0];
			}
			cardSelectGachaFilterData.FilterTargetCharacterIds = array3;
			return cardSelectGachaFilterData;
		}
	}
}
