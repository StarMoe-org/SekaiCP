using CP;
using MessagePack;

namespace Sekai.RankLive
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class RankLiveResultResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("isPlacement")]
		public bool isPlacement;

		[global::MessagePack.KeyAttribute("achieveRankMatchPlacementIds")]
		public int[] achieveRankMatchPlacementIds;

		[global::MessagePack.KeyAttribute("rankMatchResultType")]
		public string rankMatchResultType;

		[global::MessagePack.KeyAttribute("isOwnPenalty")]
		public bool isOwnPenalty;

		[global::MessagePack.KeyAttribute("isOpponentPenalty")]
		public bool isOpponentPenalty;

		[global::MessagePack.KeyAttribute("ownTechnicalScore")]
		public int ownTechnicalScore;

		[global::MessagePack.KeyAttribute("opponentTechnicalScore")]
		public int opponentTechnicalScore;

		[global::MessagePack.KeyAttribute("ownIngameResult")]
		public IngameResultJson ownIngameResult;

		[global::MessagePack.KeyAttribute("opponentIngameResult")]
		public IngameResultJson opponentIngameResult;

		[global::MessagePack.KeyAttribute("rankMatchTierResult")]
		public UserRankMatchPutResponseJson rankMatchTierResult;

		[global::MessagePack.KeyAttribute("bonusPointTierResult")]
		public UserRankMatchPutResponseJson bonusPointTierResult;

		[global::MessagePack.KeyAttribute("bonusPointResult")]
		public RankLiveBonusPointResultJson bonusPointResult;

		[global::MessagePack.KeyAttribute("opponentUserProfileHonors")]
		public global::Sekai.UserProfileHonor[] opponentUserProfileHonor;

		[global::MessagePack.KeyAttribute("userExpResult")]
		public global::Sekai.UpdateExpResult userExpResult;

		[global::MessagePack.KeyAttribute("deckCardExpResults")]
		public global::Sekai.DeckCardUpdateExpResult[] deckCardExpResults;

		[global::MessagePack.KeyAttribute("unitExpResults")]
		public global::Sekai.UnitUpdateExpResult[] unitExpResults;

		[global::MessagePack.KeyAttribute("bondsUpdateExpResults")]
		public global::Sekai.UserBondsUpdateExpResult[] bondsUpdateExpResults;

		[global::MessagePack.KeyAttribute("userDeck")]
		public global::Sekai.UserDeck userDeck;

		[global::MessagePack.KeyAttribute("userMusicAchievements")]
		public global::Sekai.UserMusicAchievement[] userMusicAchievements;

		[global::MessagePack.KeyAttribute("scoreRankRewards")]
		public global::Sekai.UserResource[] scoreRankRewards;

		[global::MessagePack.KeyAttribute("playerRankRewards")]
		public global::Sekai.UserResource[] playerRankRewards;

		[global::MessagePack.KeyAttribute("limitedTermScoreRankRewards")]
		public global::Sekai.LimitedTermScoreRankRewardResult[] limitedTermScoreRankRewards;

		[global::MessagePack.KeyAttribute("musicAchievementRewards")]
		public global::Sekai.UserResource[] musicAchievementRewards;

		[global::MessagePack.KeyAttribute("boost")]
		public global::Sekai.MasterBoost boost;

		[global::MessagePack.KeyAttribute("beforeEventPoint")]
		public int beforeEventPoint;

		[global::MessagePack.KeyAttribute("afterEventPoint")]
		public int afterEventPoint;

		[global::MessagePack.KeyAttribute("beforeEventItemQuantity")]
		public int beforeEventItemQuantity;

		[global::MessagePack.KeyAttribute("afterEventItemQuantity")]
		public int afterEventItemQuantity;

		[global::MessagePack.KeyAttribute("beforeWorldBloomChapterPoint")]
		public int beforeWorldBloomChapterPoint;

		[global::MessagePack.KeyAttribute("afterWorldBloomChapterPoint")]
		public int afterWorldBloomChapterPoint;

		[global::MessagePack.KeyAttribute("worldBloomChapterNo")]
		public int? worldBloomChapterNo;

		[global::MessagePack.KeyAttribute("highScoreFlg")]
		public bool highScoreFlg;

		[global::MessagePack.KeyAttribute("ownFullComboFlg")]
		public bool ownFullComboFlg;

		[global::MessagePack.KeyAttribute("ownFullPerfectFlg")]
		public bool ownFullPerfectFlg;

		[global::MessagePack.KeyAttribute("opponentFullComboFlg")]
		public bool opponentFullComboFlg;

		[global::MessagePack.KeyAttribute("opponentFullPerfectFlg")]
		public bool opponentFullPerfectFlg;

		[global::MessagePack.KeyAttribute("scoreRank")]
		public string scoreRank;

		[global::MessagePack.KeyAttribute("userEventDeviceTransferRestrict")]
		public global::Sekai.UserRestrictInfo userEventDeviceTransferRestrict;

		[global::MessagePack.KeyAttribute("userLivePoint")]
		public global::Sekai.UserLivePoint userLivePoint;

		[global::MessagePack.KeyAttribute("opponentUserHonorMissions")]
		public global::Sekai.UserHonorMission[] opponentUserHonorMissions;

		[global::MessagePack.KeyAttribute("isEventMaintenance")]
		public bool isEventMaintenance;

		[global::MessagePack.KeyAttribute("isInBreakTime")]
		public bool isInBreakTime;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.ScoreRankType ScoreRank => global::CP.TextUtility.StringToEnum(scoreRank, global::Sekai.ScoreRankType.rank_d);

		[global::MessagePack.IgnoreMemberAttribute]
		public ResultType Result => global::CP.TextUtility.StringToEnum(rankMatchResultType, ResultType.win);

		public override string ToString()
		{
			return $"Result: {Result}, ownScore: {ownTechnicalScore}, opponentScore: {opponentTechnicalScore}";
		}
	}
}
