using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugStoryReadOperation
	{
		[global::MessagePack.KeyAttribute("storyId")]
		public int storyId;

		[global::MessagePack.KeyAttribute("noSkip")]
		public bool noSkip;

		[global::MessagePack.KeyAttribute("operationType")]
		public string operationType;

		[global::MessagePack.KeyAttribute("episodeNo")]
		public int episodeNo;
	}
}
