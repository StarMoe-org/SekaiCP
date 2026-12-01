using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class CardSelectGachaFilterDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CardSelectGachaFilterData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public CardSelectGachaFilterDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "FilterUnit", 0 },
				{ "FilterAttribute", 1 },
				{ "FilterAlreadyHaveChara", 2 },
				{ "FilterCostumes", 3 },
				{ "FilterTypes", 4 },
				{ "SortOrderByAsc", 5 },
				{ "SelectedCharacterIds", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FilterUnit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FilterAttribute"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FilterAlreadyHaveChara"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FilterCostumes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FilterTypes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("SortOrderByAsc"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("SelectedCharacterIds")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CardSelectGachaFilterData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterUnit>().Serialize(ref bytes, num, value.FilterUnit, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterAttribute>().Serialize(ref bytes, num, value.FilterAttribute, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CharaTicketItemFilterDialog.FilterAlreadyHave>().Serialize(ref bytes, num, value.FilterAlreadyHaveChara, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterCostumeType[]>().Serialize(ref bytes, num, value.FilterCostumes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.CardSupplyType, bool>>().Serialize(ref bytes, num, value.FilterSupplyTypes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.SortOrderByAsc);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.SelectedCharacterIds, formatterResolver);
		}

		public global::Sekai.CardSelectGachaFilterData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CardSelectGachaFilterData cardSelectGachaFilterData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				cardSelectGachaFilterData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.CardList.FilterUnit filterUnit;
				global::Sekai.CardList.FilterAttribute filterAttribute;
				global::Sekai.CharaTicketItemFilterDialog.FilterAlreadyHave filterAlreadyHaveChara;
				global::Sekai.CardList.FilterCostumeType[] filterCostumes;
				global::System.Collections.Generic.Dictionary<global::Sekai.CardSupplyType, bool> filterSupplyTypes;
				bool sortOrderByAsc;
				int[] selectedCharacterIds;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					filterUnit = global::Sekai.CardList.FilterUnit.All;
					filterAttribute = global::Sekai.CardList.FilterAttribute.All;
					filterAlreadyHaveChara = global::Sekai.CharaTicketItemFilterDialog.FilterAlreadyHave.All;
					filterCostumes = null;
					filterSupplyTypes = null;
					sortOrderByAsc = false;
					selectedCharacterIds = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 6u)
						{
							switch (value)
							{
							case 6:
								selectedCharacterIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								sortOrderByAsc = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 4:
								filterSupplyTypes = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.CardSupplyType, bool>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								filterCostumes = formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterCostumeType[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								filterAlreadyHaveChara = formatterResolver.GetFormatterWithVerify<global::Sekai.CharaTicketItemFilterDialog.FilterAlreadyHave>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								filterAttribute = formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterAttribute>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								filterUnit = formatterResolver.GetFormatterWithVerify<global::Sekai.CardList.FilterUnit>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
						}
						num6 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num3 = num6 + (num5 + num3);
						num4++;
					}
					num7 = num6 + (num5 + num3);
				}
				else
				{
					num7 = num2 + offset;
					filterUnit = global::Sekai.CardList.FilterUnit.All;
					filterAttribute = global::Sekai.CardList.FilterAttribute.All;
					filterAlreadyHaveChara = global::Sekai.CharaTicketItemFilterDialog.FilterAlreadyHave.All;
					filterCostumes = null;
					filterSupplyTypes = null;
					sortOrderByAsc = false;
					selectedCharacterIds = null;
				}
				readSize = num7 - offset;
				cardSelectGachaFilterData = new global::Sekai.CardSelectGachaFilterData();
				cardSelectGachaFilterData.FilterUnit = filterUnit;
				cardSelectGachaFilterData.FilterAttribute = filterAttribute;
				cardSelectGachaFilterData.FilterAlreadyHaveChara = filterAlreadyHaveChara;
				cardSelectGachaFilterData.FilterCostumes = filterCostumes;
				cardSelectGachaFilterData.FilterSupplyTypes = filterSupplyTypes;
				cardSelectGachaFilterData.SortOrderByAsc = sortOrderByAsc;
				cardSelectGachaFilterData.SelectedCharacterIds = selectedCharacterIds;
			}
			return cardSelectGachaFilterData;
		}
	}
}
