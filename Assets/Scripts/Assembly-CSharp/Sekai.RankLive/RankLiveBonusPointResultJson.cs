using MessagePack;

namespace Sekai.RankLive
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class RankLiveBonusPointResultJson
	{
		[global::MessagePack.KeyAttribute("achieveRankMatchBonusPointConditionIds")]
		public int[] achieveRankMatchBonusPointConditionIds;

		[global::MessagePack.KeyAttribute("beforeBonusPoint")]
		public int beforeBonusPoint;

		[global::MessagePack.KeyAttribute("afterBonusPoint")]
		public int afterBonusPoint;

		[global::MessagePack.KeyAttribute("addTierPoint")]
		public int addTierPoint;
	}
}
