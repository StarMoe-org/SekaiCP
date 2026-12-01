using System.Collections.Generic;
using MessagePack;

namespace Sekai.RankLive
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class ReportRankLivePenaltyRequest
	{
		[global::MessagePack.KeyAttribute("disconnectMatchingCount")]
		public int disconnectMatchingCount;

		[global::MessagePack.KeyAttribute("disconnectLiveIds")]
		public global::System.Collections.Generic.List<string> disconnectLiveIds;

		[global::MessagePack.KeyAttribute("penaltyJudgeStartAt")]
		public long penaltyJudgeStartAt;
	}
}
