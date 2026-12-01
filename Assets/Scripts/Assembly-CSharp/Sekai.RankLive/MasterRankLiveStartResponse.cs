using MessagePack;

namespace Sekai.RankLive
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class MasterRankLiveStartResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("liveId")]
		public string liveId;

		[global::MessagePack.KeyAttribute("ckx")]
		public string ckx;

		[global::MessagePack.KeyAttribute("isInBreakTime")]
		public bool isInBreakTime;
	}
}
