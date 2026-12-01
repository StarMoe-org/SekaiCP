using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class InheritLimitDetail
	{
		[global::MessagePack.KeyAttribute("eventId")]
		public int eventId;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.KeyAttribute("count")]
		public int count;

		[global::MessagePack.KeyAttribute("isWorldBloomChapter")]
		public bool isWorldBloomChapter;

		[global::MessagePack.KeyAttribute("restrictRank")]
		public long restrictRank;

		[global::MessagePack.KeyAttribute("gameCharacterId")]
		public int? gameCharacterId;
	}
}
