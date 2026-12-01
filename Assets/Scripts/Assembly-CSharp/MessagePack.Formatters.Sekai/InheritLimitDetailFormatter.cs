using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class InheritLimitDetailFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.InheritLimitDetail>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public InheritLimitDetailFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "eventId", 0 },
				{ "endAt", 1 },
				{ "count", 2 },
				{ "isWorldBloomChapter", 3 },
				{ "restrictRank", 4 },
				{ "gameCharacterId", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("endAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("count"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isWorldBloomChapter"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("restrictRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.InheritLimitDetail value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.eventId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.endAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.count);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isWorldBloomChapter);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.restrictRank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.gameCharacterId, formatterResolver);
		}

		public global::Sekai.InheritLimitDetail Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.InheritLimitDetail inheritLimitDetail;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				inheritLimitDetail = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int? gameCharacterId;
				long restrictRank;
				bool isWorldBloomChapter;
				int count;
				long endAt;
				int eventId;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					gameCharacterId = null;
					restrictRank = 0L;
					isWorldBloomChapter = false;
					count = 0;
					endAt = 0L;
					eventId = 0;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 5u)
						{
							switch (value)
							{
							case 5:
								gameCharacterId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								restrictRank = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 3:
								isWorldBloomChapter = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 2:
								count = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 1:
								endAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							default:
								eventId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					gameCharacterId = null;
					restrictRank = 0L;
					isWorldBloomChapter = false;
					count = 0;
					endAt = 0L;
					eventId = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				inheritLimitDetail = new global::Sekai.InheritLimitDetail();
				inheritLimitDetail.eventId = eventId;
				inheritLimitDetail.endAt = endAt;
				inheritLimitDetail.count = count;
				inheritLimitDetail.isWorldBloomChapter = isWorldBloomChapter;
				inheritLimitDetail.restrictRank = restrictRank;
				inheritLimitDetail.gameCharacterId = gameCharacterId;
			}
			return inheritLimitDetail;
		}
	}
}
