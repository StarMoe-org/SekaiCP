using MessagePack;
[global::MessagePack.MessagePackObjectAttribute(false)]
public abstract class BufferMessage
{
	[global::MessagePack.KeyAttribute(100)]
	public int SequenceNo { get; set; }

	[global::MessagePack.KeyAttribute(101)]
	public long TargetTime { get; set; }

	public static byte[] Serialize(BufferMessage message)
	{
		return global::MessagePack.MessagePackSerializer.Serialize(message);
	}
}
