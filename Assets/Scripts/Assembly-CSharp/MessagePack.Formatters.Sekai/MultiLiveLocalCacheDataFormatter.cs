using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MultiLiveLocalCacheDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MultiLiveLocalCacheData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MultiLiveLocalCacheDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "IsPlaying", 0 },
				{ "LiveId", 1 },
				{ "PenaltyJudgeStartAt", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsPlaying"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("LiveId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("PenaltyJudgeStartAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MultiLiveLocalCacheData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.IsPlaying);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.LiveId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.PenaltyJudgeStartAt);
		}

		public global::Sekai.MultiLiveLocalCacheData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MultiLiveLocalCacheData multiLiveLocalCacheData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				multiLiveLocalCacheData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				bool isPlaying;
				string liveId;
				long penaltyJudgeStartAt;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					isPlaying = false;
					liveId = null;
					penaltyJudgeStartAt = 0L;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
						}
						else
						{
							if (value != 2)
							{
								if (value != 1)
								{
									if (value != 0)
									{
										readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
										goto IL_0214;
									}
									isPlaying = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								}
								else
								{
									liveId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
							}
							else
							{
								penaltyJudgeStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
							}
						}
						IL_0214:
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
					isPlaying = false;
					liveId = null;
					penaltyJudgeStartAt = 0L;
				}
				readSize = num7 - offset;
				multiLiveLocalCacheData = new global::Sekai.MultiLiveLocalCacheData();
				multiLiveLocalCacheData.IsPlaying = isPlaying;
				multiLiveLocalCacheData.LiveId = liveId;
				multiLiveLocalCacheData.PenaltyJudgeStartAt = penaltyJudgeStartAt;
			}
			return multiLiveLocalCacheData;
		}
	}
}
