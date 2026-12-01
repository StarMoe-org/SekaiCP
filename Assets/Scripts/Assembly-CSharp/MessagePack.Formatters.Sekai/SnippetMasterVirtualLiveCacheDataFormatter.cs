using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class SnippetMasterVirtualLiveCacheDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.SnippetMasterVirtualLiveCacheData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public SnippetMasterVirtualLiveCacheDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "virtualLives", 0 },
				{ "virtualLiveSchedules", 1 },
				{ "virtualLiveBeginnerSchedules", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLives"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveSchedules"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveBeginnerSchedules")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.SnippetMasterVirtualLiveCacheData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLive>>().Serialize(ref bytes, num, value.virtualLives, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveSchedule>>().Serialize(ref bytes, num, value.virtualLiveSchedules, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveBeginnerSchedule>>().Serialize(ref bytes, num, value.virtualLiveBeginnerSchedules, formatterResolver);
		}

		public global::Sekai.SnippetMasterVirtualLiveCacheData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.SnippetMasterVirtualLiveCacheData snippetMasterVirtualLiveCacheData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				snippetMasterVirtualLiveCacheData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLive> virtualLives;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveSchedule> virtualLiveSchedules;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveBeginnerSchedule> virtualLiveBeginnerSchedules;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					virtualLives = null;
					virtualLiveSchedules = null;
					virtualLiveBeginnerSchedules = null;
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
										goto IL_0232;
									}
									virtualLives = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLive>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
								else
								{
									virtualLiveSchedules = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveSchedule>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
							}
							else
							{
								virtualLiveBeginnerSchedules = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveBeginnerSchedule>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_0232:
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
					virtualLives = null;
					virtualLiveSchedules = null;
					virtualLiveBeginnerSchedules = null;
				}
				readSize = num7 - offset;
				snippetMasterVirtualLiveCacheData = new global::Sekai.SnippetMasterVirtualLiveCacheData();
				snippetMasterVirtualLiveCacheData.virtualLives = virtualLives;
				snippetMasterVirtualLiveCacheData.virtualLiveSchedules = virtualLiveSchedules;
				snippetMasterVirtualLiveCacheData.virtualLiveBeginnerSchedules = virtualLiveBeginnerSchedules;
			}
			return snippetMasterVirtualLiveCacheData;
		}
	}
}
