using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class StampMissionSelectCardLocalCacheDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.StampMissionSelectCardLocalCacheData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public StampMissionSelectCardLocalCacheDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "campain", 0 },
				{ "selectedCardIds", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("campain"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("selectedCardIds")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.StampMissionSelectCardLocalCacheData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPanelMissionCampaign>().Serialize(ref bytes, num, value.campain, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserPanelMissionSheet>>().Serialize(ref bytes, num, value.selectedCards, formatterResolver);
		}

		public global::Sekai.StampMissionSelectCardLocalCacheData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.StampMissionSelectCardLocalCacheData stampMissionSelectCardLocalCacheData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				stampMissionSelectCardLocalCacheData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.UserPanelMissionCampaign campain;
				global::System.Collections.Generic.List<global::Sekai.UserPanelMissionSheet> selectedCards;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					campain = null;
					selectedCards = null;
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
							if (value != 1)
							{
								if (value != 0)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									goto IL_01d9;
								}
								campain = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPanelMissionCampaign>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
							else
							{
								selectedCards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserPanelMissionSheet>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_01d9:
						num6 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num3 = num6 + (num5 + num3);
						num4++;
						continue;
					}
					num7 = num6 + (num5 + num3);
				}
				else
				{
					num7 = num2 + offset;
					campain = null;
					selectedCards = null;
				}
				readSize = num7 - offset;
				stampMissionSelectCardLocalCacheData = new global::Sekai.StampMissionSelectCardLocalCacheData();
				stampMissionSelectCardLocalCacheData.campain = campain;
				stampMissionSelectCardLocalCacheData.selectedCards = selectedCards;
			}
			return stampMissionSelectCardLocalCacheData;
		}
	}
}
