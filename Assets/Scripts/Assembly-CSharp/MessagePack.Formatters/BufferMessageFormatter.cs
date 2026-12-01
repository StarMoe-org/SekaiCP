using System;
using System.Collections.Generic;
using MessagePack.Internal;

namespace MessagePack.Formatters
{
	public sealed class BufferMessageFormatter : IMessagePackFormatter
	{
		private readonly global::System.Collections.Generic.Dictionary<global::System.RuntimeTypeHandle, global::System.Collections.Generic.KeyValuePair<int, int>> typeToKeyAndJumpMap;

		private readonly global::System.Collections.Generic.Dictionary<int, int> keyToJumpMap;

		public BufferMessageFormatter()
		{
			global::System.Collections.Generic.Dictionary<global::System.RuntimeTypeHandle, global::System.Collections.Generic.KeyValuePair<int, int>> dictionary = new global::System.Collections.Generic.Dictionary<global::System.RuntimeTypeHandle, global::System.Collections.Generic.KeyValuePair<int, int>>(2, global::MessagePack.Internal.RuntimeTypeHandleEqualityComparer.Default);
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair = default;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair2 = default;
			typeToKeyAndJumpMap = dictionary;
			keyToJumpMap = new global::System.Collections.Generic.Dictionary<int, int>(2)
			{
				{ 0, 0 },
				{ 1, 1 }
			};
		}

		public int Serialize(ref byte[] bytes, int offset, BufferMessage value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				if (!typeToKeyAndJumpMap.TryGetValue(value.GetType().TypeHandle, out var value2))
				{
					return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
				}
				int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 2);
				int num2 = global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num + offset, value2.Key);
				int num3;
				if (value2.Value != 1)
				{
					if (value2.Value != 0)
					{
						num3 = num2 + (num + offset);
					}
					else
					{
					}
				}
				else
				{
				}
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}
	}
}
