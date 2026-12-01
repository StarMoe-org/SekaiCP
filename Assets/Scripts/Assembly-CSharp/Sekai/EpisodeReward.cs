using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class EpisodeReward
	{
		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;
	}
}
