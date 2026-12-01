using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class CollectionGachaSortFilterSettingDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CollectionGachaSortFilterSettingData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public CollectionGachaSortFilterSettingDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "sortOrderBy", 0 },
				{ "PublishedFilteredType", 1 },
				{ "PublishedAd", 2 },
				{ "UnCheckedCharacterIds", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("sortOrderBy"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("PublishedFilteredType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("PublishedAd"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("UnCheckedCharacterIds")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CollectionGachaSortFilterSettingData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SortOrderBy>().Serialize(ref bytes, num, value.SortOrderBy, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.PublishedFilteredData.FilteredType>().Serialize(ref bytes, num, value.PublishedFilteredType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.PublishedAd);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.UnCheckedCharacterIds, formatterResolver);
		}

		public global::Sekai.CollectionGachaSortFilterSettingData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CollectionGachaSortFilterSettingData collectionGachaSortFilterSettingData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				collectionGachaSortFilterSettingData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.SortOrderBy sortOrderBy;
				global::Sekai.PublishedFilteredData.FilteredType publishedFilteredType;
				int publishedAd;
				int[] unCheckedCharacterIds;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					sortOrderBy = global::Sekai.SortOrderBy.Asc;
					publishedFilteredType = global::Sekai.PublishedFilteredData.FilteredType.All;
					publishedAd = 0;
					unCheckedCharacterIds = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								unCheckedCharacterIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								publishedAd = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								publishedFilteredType = formatterResolver.GetFormatterWithVerify<global::Sekai.PublishedFilteredData.FilteredType>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								sortOrderBy = formatterResolver.GetFormatterWithVerify<global::Sekai.SortOrderBy>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					sortOrderBy = global::Sekai.SortOrderBy.Asc;
					publishedFilteredType = global::Sekai.PublishedFilteredData.FilteredType.All;
					publishedAd = 0;
					unCheckedCharacterIds = null;
				}
				readSize = num7 - offset;
				collectionGachaSortFilterSettingData = new global::Sekai.CollectionGachaSortFilterSettingData();
				collectionGachaSortFilterSettingData.SortOrderBy = sortOrderBy;
				collectionGachaSortFilterSettingData.PublishedFilteredType = publishedFilteredType;
				collectionGachaSortFilterSettingData.PublishedAd = publishedAd;
				collectionGachaSortFilterSettingData.UnCheckedCharacterIds = unCheckedCharacterIds;
			}
			return collectionGachaSortFilterSettingData;
		}
	}
}
