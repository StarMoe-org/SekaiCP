using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class EventExchangeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.EventExchange>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public EventExchangeFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "eventExchangeSummaryId", 1 },
				{ "gameCharacterId", 2 },
				{ "seq", 3 },
				{ "resourceBoxId", 4 },
				{ "exchangeLimit", 5 },
				{ "eventExchangeCost", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventExchangeSummaryId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceBoxId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("exchangeLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventExchangeCost")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.EventExchange value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.eventExchangeSummaryId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.gameCharacterId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceBoxId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.exchangeLimit);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.EventExchangeCost>().Serialize(ref bytes, num, value.eventExchangeCost, formatterResolver);
		}

		public global::Sekai.EventExchange Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.EventExchange eventExchange;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				eventExchange = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.EventExchangeCost eventExchangeCost;
				int exchangeLimit;
				int resourceBoxId;
				int seq;
				int eventExchangeSummaryId;
				int id;
				int? gameCharacterId;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					eventExchangeCost = null;
					exchangeLimit = 0;
					resourceBoxId = 0;
					seq = 0;
					eventExchangeSummaryId = 0;
					id = 0;
					gameCharacterId = null;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 6u)
						{
							switch (value)
							{
							case 6:
								eventExchangeCost = formatterResolver.GetFormatterWithVerify<global::Sekai.EventExchangeCost>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 5:
								exchangeLimit = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 4:
								resourceBoxId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 3:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 2:
								gameCharacterId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 1:
								eventExchangeSummaryId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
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
					eventExchangeCost = null;
					exchangeLimit = 0;
					resourceBoxId = 0;
					seq = 0;
					eventExchangeSummaryId = 0;
					id = 0;
					gameCharacterId = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				eventExchange = new global::Sekai.EventExchange();
				eventExchange.gameCharacterId = gameCharacterId;
				eventExchange.id = id;
				eventExchange.eventExchangeSummaryId = eventExchangeSummaryId;
				eventExchange.seq = seq;
				eventExchange.resourceBoxId = resourceBoxId;
				eventExchange.exchangeLimit = exchangeLimit;
				eventExchange.eventExchangeCost = eventExchangeCost;
			}
			return eventExchange;
		}
	}
}
