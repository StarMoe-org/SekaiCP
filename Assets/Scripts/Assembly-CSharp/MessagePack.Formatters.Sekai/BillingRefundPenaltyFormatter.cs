using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class BillingRefundPenaltyFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.BillingRefundPenalty>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public BillingRefundPenaltyFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "penaltyCount", 0 },
				{ "penaltyEndAt", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("penaltyCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("penaltyEndAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.BillingRefundPenalty value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.penaltyCount);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteUInt64(ref bytes, num, value.penaltyEndAt);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.BillingRefundPenalty Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.BillingRefundPenalty billingRefundPenalty;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				billingRefundPenalty = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int penaltyCount;
				ulong penaltyEndAt;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					penaltyCount = 0;
					penaltyEndAt = 0uL;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						else
						{
							if (value != 0)
							{
								global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
								if (value != 1)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
									goto IL_01c2;
								}
								penaltyEndAt = global::MessagePack.MessagePackBinary.ReadUInt64(bytes, num4 + num3, out readSize);
							}
							else
							{
								penaltyCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
							}
						}
						IL_01c2:
						num5 = readSize;
						if (num == 1)
						{
							break;
						}
						num3 = num5 + (num4 + num3);
						num += -1;
						continue;
					}
					num6 = num5 + (num4 + num3);
				}
				else
				{
					num6 = num2 + offset;
					penaltyCount = 0;
					penaltyEndAt = 0uL;
				}
				readSize = num6 - offset;
				billingRefundPenalty = new global::Sekai.BillingRefundPenalty();
				billingRefundPenalty.penaltyCount = penaltyCount;
				billingRefundPenalty.penaltyEndAt = penaltyEndAt;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)billingRefundPenalty).OnAfterDeserialize();
			}
			return billingRefundPenalty;
		}
	}
}
