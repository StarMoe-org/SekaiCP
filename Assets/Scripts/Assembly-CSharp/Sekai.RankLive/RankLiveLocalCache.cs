using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai.RankLive
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public sealed class RankLiveLocalCache : global::System.IDisposable
	{
		public enum ReportType
		{
			None,
			Lose,
			Harassment,
			Cheat
		}

		private static RankLiveLocalCache cache;

		[global::MessagePack.KeyAttribute("PenaltyCountBySeasonId")]
		public global::System.Collections.Generic.KeyValuePair<int, int> PenaltyCountBySeasonId;

		[global::MessagePack.KeyAttribute("LastReportType")]
		public ReportType LastReportType;

		[global::MessagePack.KeyAttribute("LiveTopReportType")]
		public ReportType LiveTopReportType;

		[global::MessagePack.KeyAttribute("PenaltyJudgeStartAt")]
		public long PenaltyJudgeStartAt;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool NoRecord => ((global::System.Collections.Generic.KeyValuePair<int, int>)PenaltyCountBySeasonId).Key == 0;

		[global::MessagePack.IgnoreMemberAttribute]
		public string ReportTypeWording => global::Sekai.RankMatchUtility.ReportTypeWording(LastReportType);

		[global::MessagePack.IgnoreMemberAttribute]
		public string LiveTopReportTypeWording => global::Sekai.RankMatchUtility.ReportTypeWording(LiveTopReportType);

		[global::MessagePack.IgnoreMemberAttribute]
		public int SeasonId => ((global::System.Collections.Generic.KeyValuePair<int, int>)PenaltyCountBySeasonId).Key;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool ExistsSeasonInfo => ((global::System.Collections.Generic.KeyValuePair<int, int>)PenaltyCountBySeasonId).Key > 0;

		public static RankLiveLocalCache LoadFromStorage()
		{
			RankLiveLocalCache rankLiveLocalCache = cache;
			if (rankLiveLocalCache == null)
			{
				RankLiveLocalCache rankLiveLocalCache2 = global::Sekai.PersistentDataUtility.Load<RankLiveLocalCache>();
				if (rankLiveLocalCache2 == null)
				{
					rankLiveLocalCache2 = new RankLiveLocalCache();
				}
				cache = rankLiveLocalCache2;
				rankLiveLocalCache = cache;
			}
			return rankLiveLocalCache;
		}

		public static void DeleteCache()
		{
			cache = null;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(RankLiveLocalCache data)
		{
			bool flag = global::Sekai.PersistentDataUtility.Save(data);
			cache = null;
		}

		public void Dispose()
		{
			FlushPenaltyInfo();
			SaveToStorage(this);
		}

		public void FlushPenaltyInfo()
		{
			global::Sekai.UserRankMatchSeason userRankMatchSeasonInSession = global::Sekai.RankMatchUtility.GetUserRankMatchSeasonInSession();
			if (userRankMatchSeasonInSession != null)
			{
				int rankMatchSeasonId = userRankMatchSeasonInSession.rankMatchSeasonId;
				int penaltyCount = userRankMatchSeasonInSession.penaltyCount;
				global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair = default;
				PenaltyCountBySeasonId = new global::System.Collections.Generic.KeyValuePair<int, int>(rankMatchSeasonId, penaltyCount);
			}
			else
			{
				PenaltyCountBySeasonId = default;
			}
		}
	}
}
