using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MusicVideoFilterKeyFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MusicVideoFilterKey>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MusicVideoFilterKey value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.MusicVideoFilterKey Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.MusicVideoFilterKey)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
