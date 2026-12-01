using MessagePack;

namespace Sekai.RankLive
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class RankLivePlacementAPIResponse
	{
		[global::MessagePack.KeyAttribute("userRankMatchSeason")]
		public global::Sekai.UserRankMatchSeason userRankMatchSeason;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;
	}
}
