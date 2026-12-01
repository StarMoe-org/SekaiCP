using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class EventStoryArchiveFilterDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.EventStoryArchiveFilterData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public EventStoryArchiveFilterDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "storyType", 0 },
				{ "storyReadStatus", 1 },
				{ "virtualLiveJoinStatus", 2 },
				{ "checkedCharacterIds", 3 },
				{ "sortOrderBy", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("storyType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("storyReadStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveJoinStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("checkedCharacterIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("sortOrderBy")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.EventStoryArchiveFilterData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.storyType);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.storyReadStatus);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLiveJoinStatus);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.checkedCharacterIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.SortOrderBy>().Serialize(ref bytes, num, value.sortOrderBy, formatterResolver);
		}

		public global::Sekai.EventStoryArchiveFilterData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.EventStoryArchiveFilterData eventStoryArchiveFilterData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				eventStoryArchiveFilterData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int storyType;
				int storyReadStatus;
				int virtualLiveJoinStatus;
				int[] checkedCharacterIds;
				global::Sekai.SortOrderBy sortOrderBy;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					storyType = 0;
					storyReadStatus = 0;
					virtualLiveJoinStatus = 0;
					checkedCharacterIds = null;
					sortOrderBy = global::Sekai.SortOrderBy.Asc;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								sortOrderBy = formatterResolver.GetFormatterWithVerify<global::Sekai.SortOrderBy>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								checkedCharacterIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								virtualLiveJoinStatus = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								storyReadStatus = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								storyType = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					storyType = 0;
					storyReadStatus = 0;
					virtualLiveJoinStatus = 0;
					checkedCharacterIds = null;
					sortOrderBy = global::Sekai.SortOrderBy.Asc;
				}
				readSize = num7 - offset;
				eventStoryArchiveFilterData = new global::Sekai.EventStoryArchiveFilterData();
				eventStoryArchiveFilterData.storyType = storyType;
				eventStoryArchiveFilterData.storyReadStatus = storyReadStatus;
				eventStoryArchiveFilterData.virtualLiveJoinStatus = virtualLiveJoinStatus;
				eventStoryArchiveFilterData.checkedCharacterIds = checkedCharacterIds;
				eventStoryArchiveFilterData.sortOrderBy = sortOrderBy;
			}
			return eventStoryArchiveFilterData;
		}
	}
}
