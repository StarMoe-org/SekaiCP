using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.LotteryGame;

namespace MessagePack.Formatters.Sekai.LotteryGame
{
	public sealed class MasterOmikujiFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.LotteryGame.MasterOmikuji>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterOmikujiFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "omikujiGroupId", 1 },
				{ "unit", 2 },
				{ "fortuneType", 3 },
				{ "summary", 4 },
				{ "title1", 5 },
				{ "description1", 6 },
				{ "title2", 7 },
				{ "description2", 8 },
				{ "title3", 9 },
				{ "description3", 10 },
				{ "unitAssetbundleName", 11 },
				{ "fortuneAssetbundleName", 12 },
				{ "omikujiCoverAssetbundleName", 13 },
				{ "unitFilePath", 14 },
				{ "fortuneFilePath", 15 },
				{ "omikujiCoverFilePath", 16 }
			};
			____stringByteKeys = new byte[17][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujiGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fortuneType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("summary"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("title1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("description1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("title2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("description2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("title3"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("description3"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unitAssetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fortuneAssetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujiCoverAssetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unitFilePath"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fortuneFilePath"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujiCoverFilePath")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.LotteryGame.MasterOmikuji value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 17) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.omikujiGroupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.unit, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.fortuneType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.summary, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.title1, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.description1, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.title2, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.description2, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.title3, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.description3, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.unitAssetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.fortuneAssetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.omikujiCoverAssetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.unitFilePath, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.fortuneFilePath, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.omikujiCoverFilePath, formatterResolver);
		}

		public global::Sekai.LotteryGame.MasterOmikuji Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.LotteryGame.MasterOmikuji masterOmikuji;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterOmikuji = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int omikujiGroupId;
				string unit;
				string fortuneType;
				string summary;
				string title;
				string description;
				string title2;
				string description2;
				string title3;
				string description3;
				string unitAssetbundleName;
				string fortuneAssetbundleName;
				string omikujiCoverAssetbundleName;
				string unitFilePath;
				string fortuneFilePath;
				string omikujiCoverFilePath;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					omikujiGroupId = 0;
					unit = null;
					fortuneType = null;
					summary = null;
					title = null;
					description = null;
					title2 = null;
					description2 = null;
					title3 = null;
					description3 = null;
					unitAssetbundleName = null;
					fortuneAssetbundleName = null;
					omikujiCoverAssetbundleName = null;
					unitFilePath = null;
					fortuneFilePath = null;
					omikujiCoverFilePath = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 16u)
						{
							switch (value)
							{
							case 16:
								omikujiCoverFilePath = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 15:
								fortuneFilePath = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 14:
								unitFilePath = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 13:
								omikujiCoverAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 12:
								fortuneAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 11:
								unitAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 10:
								description3 = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								title3 = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								description2 = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								title2 = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								description = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								title = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								summary = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								fortuneType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								unit = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								omikujiGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					id = 0;
					omikujiGroupId = 0;
					unit = null;
					fortuneType = null;
					summary = null;
					title = null;
					description = null;
					title2 = null;
					description2 = null;
					title3 = null;
					description3 = null;
					unitAssetbundleName = null;
					fortuneAssetbundleName = null;
					omikujiCoverAssetbundleName = null;
					unitFilePath = null;
					fortuneFilePath = null;
					omikujiCoverFilePath = null;
				}
				readSize = num7 - offset;
				masterOmikuji = new global::Sekai.LotteryGame.MasterOmikuji();
				masterOmikuji.id = id;
				masterOmikuji.omikujiGroupId = omikujiGroupId;
				masterOmikuji.unit = unit;
				masterOmikuji.fortuneType = fortuneType;
				masterOmikuji.summary = summary;
				masterOmikuji.title1 = title;
				masterOmikuji.description1 = description;
				masterOmikuji.title2 = title2;
				masterOmikuji.description2 = description2;
				masterOmikuji.title3 = title3;
				masterOmikuji.description3 = description3;
				masterOmikuji.unitAssetbundleName = unitAssetbundleName;
				masterOmikuji.fortuneAssetbundleName = fortuneAssetbundleName;
				masterOmikuji.omikujiCoverAssetbundleName = omikujiCoverAssetbundleName;
				masterOmikuji.unitFilePath = unitFilePath;
				masterOmikuji.fortuneFilePath = fortuneFilePath;
				masterOmikuji.omikujiCoverFilePath = omikujiCoverFilePath;
			}
			return masterOmikuji;
		}
	}
}
