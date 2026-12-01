using CP;
using MessagePack;

namespace Sekai.RankLive
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class UserRankMatchResult
	{
		public enum LiveStatus
		{
			cleared,
			start,
			finish,
			result
		}

		[global::MessagePack.KeyAttribute("liveId")]
		public string liveId;

		[global::MessagePack.KeyAttribute("liveStatus")]
		public string liveStatus;

		[global::MessagePack.KeyAttribute("rankMatchSeasonId")]
		public int rankMatchSeasonId;

		[global::MessagePack.IgnoreMemberAttribute]
		public LiveStatus Status => global::CP.TextUtility.StringToEnum(liveStatus, LiveStatus.cleared);
	}
}
