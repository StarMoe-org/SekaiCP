using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai
{
	public sealed class SnippetMasterGachaCacheDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.SnippetMasterGachaCacheData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public SnippetMasterGachaCacheDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "gachas", 0 },
				{ "gachaBonuses", 1 },
				{ "gachaBonusPoints", 2 },
				{ "gachaExtras", 3 },
				{ "giftGachaExchanges", 4 },
				{ "gachaTabs", 5 },
				{ "gachaBonusItemReceivableRewards", 6 },
				{ "gachaBonusRewardItemGroups", 7 },
				{ "gachaFreebieGroups", 8 },
				{ "gachaCharacterBonuses", 9 },
				{ "rateChoiceGachaWishes", 10 }
			};
			____stringByteKeys = new byte[11][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaBonusPoints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaExtras"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("giftGachaExchanges"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaBonusItemReceivableRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaBonusRewardItemGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaFreebieGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCharacterBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rateChoiceGachaWishes")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.SnippetMasterGachaCacheData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 11) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGacha>>().Serialize(ref bytes, num, value.gachas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaBonus>>().Serialize(ref bytes, num, value.gachaBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaBonusPoint>>().Serialize(ref bytes, num, value.gachaBonusPoints, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaExtra>>().Serialize(ref bytes, num, value.gachaExtras, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGiftGachaExchange>>().Serialize(ref bytes, num, value.giftGachaExchanges, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaTabParent>>().Serialize(ref bytes, num, value.gachaTabs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup>>().Serialize(ref bytes, num, value.gachaBonusItemReceivableRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterGachaBonusRewardItemGroup>>().Serialize(ref bytes, num, value.gachaBonusRewardItemGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaFreebieGroup>>().Serialize(ref bytes, num, value.gachaFreebieGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCharacterBonus>>().Serialize(ref bytes, num, value.gachaCharacterBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterRateChoiceGachaWish>>().Serialize(ref bytes, num, value.rateChoiceGachaWishes, formatterResolver);
		}

		public global::Sekai.SnippetMasterGachaCacheData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.SnippetMasterGachaCacheData snippetMasterGachaCacheData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				snippetMasterGachaCacheData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGacha> gachas;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaBonus> gachaBonuses;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaBonusPoint> gachaBonusPoints;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaExtra> gachaExtras;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGiftGachaExchange> giftGachaExchanges;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaTabParent> gachaTabs;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup> gachaBonusItemReceivableRewards;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterGachaBonusRewardItemGroup> gachaBonusRewardItemGroups;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaFreebieGroup> gachaFreebieGroups;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCharacterBonus> gachaCharacterBonuses;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterRateChoiceGachaWish> rateChoiceGachaWishes;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					gachas = null;
					gachaBonuses = null;
					gachaBonusPoints = null;
					gachaExtras = null;
					giftGachaExchanges = null;
					gachaTabs = null;
					gachaBonusItemReceivableRewards = null;
					gachaBonusRewardItemGroups = null;
					gachaFreebieGroups = null;
					gachaCharacterBonuses = null;
					rateChoiceGachaWishes = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 10u)
						{
							switch (value)
							{
							case 10:
								rateChoiceGachaWishes = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterRateChoiceGachaWish>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								gachaCharacterBonuses = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCharacterBonus>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								gachaFreebieGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaFreebieGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								gachaBonusRewardItemGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterGachaBonusRewardItemGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								gachaBonusItemReceivableRewards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								gachaTabs = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaTabParent>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								giftGachaExchanges = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGiftGachaExchange>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								gachaExtras = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaExtra>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								gachaBonusPoints = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaBonusPoint>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								gachaBonuses = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaBonus>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								gachas = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGacha>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					gachas = null;
					gachaBonuses = null;
					gachaBonusPoints = null;
					gachaExtras = null;
					giftGachaExchanges = null;
					gachaTabs = null;
					gachaBonusItemReceivableRewards = null;
					gachaBonusRewardItemGroups = null;
					gachaFreebieGroups = null;
					gachaCharacterBonuses = null;
					rateChoiceGachaWishes = null;
				}
				readSize = num7 - offset;
				snippetMasterGachaCacheData = new global::Sekai.SnippetMasterGachaCacheData();
				snippetMasterGachaCacheData.gachas = gachas;
				snippetMasterGachaCacheData.gachaBonuses = gachaBonuses;
				snippetMasterGachaCacheData.gachaBonusPoints = gachaBonusPoints;
				snippetMasterGachaCacheData.gachaExtras = gachaExtras;
				snippetMasterGachaCacheData.giftGachaExchanges = giftGachaExchanges;
				snippetMasterGachaCacheData.gachaTabs = gachaTabs;
				snippetMasterGachaCacheData.gachaBonusItemReceivableRewards = gachaBonusItemReceivableRewards;
				snippetMasterGachaCacheData.gachaBonusRewardItemGroups = gachaBonusRewardItemGroups;
				snippetMasterGachaCacheData.gachaFreebieGroups = gachaFreebieGroups;
				snippetMasterGachaCacheData.gachaCharacterBonuses = gachaCharacterBonuses;
				snippetMasterGachaCacheData.rateChoiceGachaWishes = rateChoiceGachaWishes;
			}
			return snippetMasterGachaCacheData;
		}
	}
}
