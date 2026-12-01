using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class StreamingLiveLocalCacheDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.StreamingLiveLocalCacheData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.StreamingLiveLocalCacheData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 2);
			int num2 = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num + offset, value.EnterCutsceneReadIds, formatterResolver);
			return num2 + num + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num2 + (num + offset), value.ExitCutsceneReadIds, formatterResolver);
		}

		public global::Sekai.StreamingLiveLocalCacheData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.StreamingLiveLocalCacheData streamingLiveLocalCacheData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				streamingLiveLocalCacheData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::System.Collections.Generic.List<int> enterCutsceneReadIds;
				global::System.Collections.Generic.List<int> exitCutsceneReadIds;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					enterCutsceneReadIds = null;
					exitCutsceneReadIds = null;
					int num5;
					while (true)
					{
						switch (num3)
						{
						case 0:
							enterCutsceneReadIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num4, formatterResolver, out readSize);
							break;
						default:
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
							break;
						case 1:
							exitCutsceneReadIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num4, formatterResolver, out readSize);
							break;
						}
						num5 = readSize;
						if (num3 + 1 == num)
						{
							break;
						}
						num3++;
						num4 = num5 + num4;
					}
					num6 = num5 + num4;
				}
				else
				{
					num6 = num2 + offset;
					enterCutsceneReadIds = null;
					exitCutsceneReadIds = null;
				}
				readSize = num6 - offset;
				streamingLiveLocalCacheData = new global::Sekai.StreamingLiveLocalCacheData();
				streamingLiveLocalCacheData.EnterCutsceneReadIds = enterCutsceneReadIds;
				streamingLiveLocalCacheData.ExitCutsceneReadIds = exitCutsceneReadIds;
			}
			return streamingLiveLocalCacheData;
		}
	}
}
