using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugEventStoryReadOperation
	{
		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("noSkip")]
		public bool noSkip;

		[global::MessagePack.KeyAttribute("operationType")]
		public string operationType;
	}
}
