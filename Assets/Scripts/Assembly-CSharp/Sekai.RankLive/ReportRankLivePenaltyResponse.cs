using MessagePack;

namespace Sekai.RankLive
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class ReportRankLivePenaltyResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("beforePenaltyCount")]
		public int beforePenaltyCount;

		[global::MessagePack.KeyAttribute("afterPenaltyCount")]
		public int afterPenaltyCount;

		[global::MessagePack.KeyAttribute("beforeLoseCount")]
		public int beforeLoseCount;

		[global::MessagePack.KeyAttribute("afterLoseCount")]
		public int afterLoseCount;
	}
}
