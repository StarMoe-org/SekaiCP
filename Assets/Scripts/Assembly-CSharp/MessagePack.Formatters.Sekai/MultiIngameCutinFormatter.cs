using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MultiIngameCutinFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MultiIngameCutin>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MultiIngameCutinFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userId1", 0 },
				{ "cardId1", 1 },
				{ "userId2", 2 },
				{ "cardId2", 3 },
				{ "ingameCutinCharacterId", 4 },
				{ "seq", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardId1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardId2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameCutinCharacterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MultiIngameCutin value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId1);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.cardId1);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId2);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.cardId2);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.ingameCutinCharacterId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
		}

		public global::Sekai.MultiIngameCutin Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MultiIngameCutin multiIngameCutin;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				multiIngameCutin = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long userId;
				int cardId;
				long userId2;
				int cardId2;
				int ingameCutinCharacterId;
				int seq;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					userId = 0L;
					cardId = 0;
					userId2 = 0L;
					cardId2 = 0;
					ingameCutinCharacterId = 0;
					seq = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 5u)
						{
							switch (value)
							{
							case 5:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 4:
								ingameCutinCharacterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								cardId2 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								userId2 = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4 + num3, out readSize);
								break;
							case 1:
								cardId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								userId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4 + num3, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						num5 = readSize;
						if (num == 1)
						{
							break;
						}
						num3 = num5 + (num4 + num3);
						num += -1;
					}
					num6 = num5 + (num4 + num3);
				}
				else
				{
					num6 = num2 + offset;
					userId = 0L;
					cardId = 0;
					userId2 = 0L;
					cardId2 = 0;
					ingameCutinCharacterId = 0;
					seq = 0;
				}
				readSize = num6 - offset;
				multiIngameCutin = new global::Sekai.MultiIngameCutin();
				multiIngameCutin.userId1 = userId;
				multiIngameCutin.cardId1 = cardId;
				multiIngameCutin.userId2 = userId2;
				multiIngameCutin.cardId2 = cardId2;
				multiIngameCutin.ingameCutinCharacterId = ingameCutinCharacterId;
				multiIngameCutin.seq = seq;
			}
			return multiIngameCutin;
		}
	}
}
