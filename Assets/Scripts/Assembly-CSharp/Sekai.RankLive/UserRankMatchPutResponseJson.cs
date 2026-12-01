using CP;
using MessagePack;

namespace Sekai.RankLive
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class UserRankMatchPutResponseJson
	{
		[global::MessagePack.KeyAttribute("rankMatchTierChangeType")]
		public string rankMatchTierChangeType;

		[global::MessagePack.KeyAttribute("beforeRankMatchTierId")]
		public int beforeRankMatchTierId;

		[global::MessagePack.KeyAttribute("afterRankMatchTierId")]
		public int afterRankMatchTierId;

		[global::MessagePack.KeyAttribute("beforeTierPoint")]
		public int beforeTierPoint;

		[global::MessagePack.KeyAttribute("afterTierPoint")]
		public int afterTierPoint;

		[global::MessagePack.IgnoreMemberAttribute]
		public RankMatchTierChangeType TierChangeType => global::CP.TextUtility.StringToEnum(rankMatchTierChangeType, RankMatchTierChangeType.stay);
	}
}
