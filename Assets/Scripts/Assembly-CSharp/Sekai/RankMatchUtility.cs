using System.Runtime.CompilerServices;
using System.Diagnostics;
using System.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using CP.API;
using Cysharp.Threading.Tasks;
using JWT;
using Sekai.Extensions;
using Sekai.RankLive;

namespace Sekai
{
	public static class RankMatchUtility
	{
		public enum SeasonJoinStatusType
		{
			NotJoined,
			Placement,
			Joined
		}

		public static bool AlreadyReleased
		{
			get
			{
				MasterRankMatchSeason masterRankMatchSeason = GetMasterRankMatchSeasonInSession();
				if (masterRankMatchSeason == null)
				{
					masterRankMatchSeason = GetMasterRankMatchSeasonImmediatelyBefore();
				}
				return masterRankMatchSeason != null;
			}
		}

		public static MasterRankMatchPenalty GetMasterRankMatchPenalty(int penaltyCount)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPenalty>.ValueCollection.Enumerator enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchPenaltyAll.Values.GetEnumerator();
			while (true)
			{
				try
				{
					if (enumerator.MoveNext())
					{
						if (enumerator.Current == null)
						{
							throw new global::System.NullReferenceException();
						}
						goto IL_00a7;
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						break;
					}
					throw;
				}
				enumerator.Dispose();
				break;
				IL_00a7:
				if (enumerator.Current.count != penaltyCount)
				{
					continue;
				}
				((global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPenalty>.ValueCollection.Enumerator)enumerator).Dispose();
				return enumerator.Current;
			}
			global::CP.LogUtility.LogError($"{penaltyCount}に該当するMasterRankMatchPenaltyが見つかりません");
			return null;
		}

		public static MasterRankMatchPlacement GetMasterRankMatchPlacement(MasterRankMatchPlacement.RankMatchPlacementConditionType type)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchPlacementAll.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterRankMatchPlacement> pair) => pair.Value.PlacementConditionType == type).Value;
		}

		public static MasterRankMatchPlacement GetMasterRankMatchPlacement(MasterRankMatchPlacement.RankMatchTierBehaviorType type)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchPlacementAll.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterRankMatchPlacement> pair) => pair.Value.TierBehaviorType == type).Value;
		}

		public static MasterRankMatchBonusPointCondition GetMasterRankMatchBonusPointCondition(int id)
		{
			MasterRankMatchBonusPointCondition value;
			return (!global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchBonusPointConditionAll.TryGetValue(id, out value)) ? null : value;
		}

		public static MasterRankMatchBonusPointCondition GetMasterRankMatchBonusPointCondition(MasterRankMatchBonusPointCondition.RankMatchCalcType type)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchBonusPointConditionAll.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterRankMatchBonusPointCondition> pair) => pair.Value.CalcType == type).Value;
		}

		public static MasterRankMatchBonusPointCondition GetMasterRankMatchBonusPointCondition(MasterRankMatchBonusPointCondition.RankMatchBonusPointConditionType type)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchBonusPointConditionAll.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterRankMatchBonusPointCondition> pair) => pair.Value.BonusPointConditionType == type).Value;
		}

		public static MasterRankMatchClass GetMasterRankMatchClass(MasterRankMatchTier tier)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchClass(tier.rankMatchClassId);
		}

		public static MasterRankMatchGrade GetMasterRankMatchGrade(MasterRankMatchTier tier)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchGrade(tier.rankMatchGradeId);
		}

		public static global::System.Collections.Generic.List<global::Sekai.MasterRankMatchClass> GetRankMatchClassesOf(MasterRankMatchGrade grade)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterRankMatchClass> list = new global::System.Collections.Generic.List<global::Sekai.MasterRankMatchClass>(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchTierAll.Count);
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterRankMatchTier> item in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchTierAll)
			{
				if (grade.id == item.Value.rankMatchGradeId)
				{
					list.Add(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchClassAll[item.Value.rankMatchClassId]);
				}
			}
			list.Sort((MasterRankMatchClass a, MasterRankMatchClass b) => a.id - b.id);
			return list;
		}

		public static MasterRankMatchGrade GetMasterRankMatchGrade(int gradeId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchGrade(gradeId);
		}

		public static MasterRankMatchTier GetMasterRankMatchTier(int tierId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchTier(tierId);
		}

		public static MasterReleaseCondition GetMasterReleaseCondition(MasterRankMatchSeason season)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(season.releaseConditionId);
		}

		public static int GetUserRankMatchSeasonBonusPoint(MasterRankMatchSeason season)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userRankMatchSeason.FirstOrDefault((UserRankMatchSeason one) =>
			{
				MasterRankMatchSeason masterRankMatchSeason = season;
				return one.rankMatchSeasonId == masterRankMatchSeason.id;
			})?.bonusPoint ?? 0;
		}

		public static int GetUserRankMatchSeasonBonusPoint(int rankMatchSeasonId)
		{
			UserRankMatchSeason[] userRankMatchSeason = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userRankMatchSeason;
			if (userRankMatchSeason != null)
			{
				return userRankMatchSeason.FirstOrDefault((UserRankMatchSeason one) => one.rankMatchSeasonId == rankMatchSeasonId)?.bonusPoint ?? 0;
			}
			return 0;
		}

		public static MasterRankMatchTierBonusPoint GetMasterRankMatchTierBonusPoint(int tierId)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterRankMatchTierBonusPoints == null)
			{
				return null;
			}
			MasterRankMatchTierBonusPoint value;
			return (!global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterRankMatchTierBonusPoints.TryGetValue(tierId, out value)) ? null : value;
		}

		public static bool TryGetUserRankMatchSeason(MasterRankMatchSeason season, out UserRankMatchSeason userRankMatchSeason)
		{
			if (season != null)
			{
				return TryGetUserRankMatchSeason(season.id, out userRankMatchSeason);
			}
			userRankMatchSeason = null;
			return false;
		}

		public static bool TryGetUserRankMatchSeason(int seasonId, out UserRankMatchSeason userRankMatchSeason)
		{
			userRankMatchSeason = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userRankMatchSeason.FirstOrDefault((UserRankMatchSeason one) => one.rankMatchSeasonId == seasonId);
			return userRankMatchSeason != null;
		}

		public static bool IsBestGrade(MasterRankMatchGrade grade)
		{
			if (grade != null)
			{
				return grade.id >= global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchGradeAll.Count;
			}
			return false;
		}

		public static bool IsBestGrade(MasterRankMatchTier tier)
		{
			if (tier != null)
			{
				return GetMasterRankMatchGrade(tier.rankMatchGradeId).id >= global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchGradeAll.Count;
			}
			return false;
		}

		public static int DecideMusicDifficultyId(int myTier, int opponentTier, MasterRankMatchSeason season, bool isPlacement)
		{
			MasterRankMatchTier masterRankMatchTierByTier = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchTierByTier(myTier);
			MasterRankMatchTier masterRankMatchTierByTier2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchTierByTier(opponentTier);
			if (masterRankMatchTierByTier == null)
			{
				return 0;
			}
			if (masterRankMatchTierByTier2 == null)
			{
				return 0;
			}
			int[] array = SelectPlayableMusicDifficultyIds(GetMasterPlayableLevels(season.id, masterRankMatchTierByTier.id), GetMasterPlayableLevels(season.id, masterRankMatchTierByTier2.id), isPlacement).ToArray();
			if (array.Length != 0)
			{
				return array.RandomPick();
			}
			global::CP.LogUtility.LogError("プレイ対象楽曲の選出結果がnullです. Tell Your Worldで対処");
			return 4;
		}

		public static MasterRankMatchSeasonTierMusicPlayLevels GetMasterPlayableLevels(int seasonId, int tierId)
		{
			MasterRankMatchSeasonTierMusicPlayLevels masterRankMatchSeasonTierPlayLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchSeasonTierPlayLevel(seasonId, tierId);
			if (masterRankMatchSeasonTierPlayLevel == null)
			{
				global::CP.LogUtility.LogError($"(seasonId, tierId): ({seasonId}, {tierId})でプレイ可能な難易度範囲データが見つかりません");
			}
			return masterRankMatchSeasonTierPlayLevel;
		}

		private static global::System.Collections.Generic.IEnumerable<int> SelectPlayableMusicDifficultyIds(MasterRankMatchSeasonTierMusicPlayLevels myPlayableLevel, MasterRankMatchSeasonTierMusicPlayLevels opponentPlayableLevel, bool isPlacement)
		{
			int fromPlayLevel = myPlayableLevel.fromPlayLevel;
			int toPlayLevel = myPlayableLevel.toPlayLevel;
			int fromPlayLevel2 = opponentPlayableLevel.fromPlayLevel;
			int toPlayLevel2 = opponentPlayableLevel.toPlayLevel;
			int fromPlayLevelForAppend = myPlayableLevel.fromPlayLevelForAppend;
			int toPlayLevelForAppend = myPlayableLevel.toPlayLevelForAppend;
			int fromPlayLevelForAppend2 = opponentPlayableLevel.fromPlayLevelForAppend;
			int toPlayLevelForAppend2 = opponentPlayableLevel.toPlayLevelForAppend;
			return SelectPlayableMusicDifficultyIds((fromPlayLevel <= fromPlayLevel2) ? fromPlayLevel2 : fromPlayLevel, (toPlayLevel >= toPlayLevel2) ? toPlayLevel2 : toPlayLevel, (fromPlayLevelForAppend <= fromPlayLevelForAppend2) ? fromPlayLevelForAppend2 : fromPlayLevelForAppend, (toPlayLevelForAppend >= toPlayLevelForAppend2) ? toPlayLevelForAppend2 : toPlayLevelForAppend, isPlacement);
		}

		public static global::System.Collections.Generic.IEnumerable<global::Sekai.MasterMusicDifficultyValueModel> SelectPlayableMusicDifficulties(MasterRankMatchSeasonTierMusicPlayLevels playLevels, bool isPlacement)
		{
			return SelectPlayableMusicDifficulties(playLevels.fromPlayLevel, playLevels.toPlayLevel, playLevels.fromPlayLevelForAppend, playLevels.toPlayLevelForAppend, isPlacement);
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CSelectPlayableMusicDifficulties_003Ed__26))]
		private static global::System.Collections.Generic.IEnumerable<global::Sekai.MasterMusicDifficultyValueModel> SelectPlayableMusicDifficulties(int fromPlayLevel, int toPlayLevel, int fromPlayLevelForAppend, int toPlayLevelForAppend, bool isPlacement)
		{
			_003CSelectPlayableMusicDifficulties_003Ed__26 obj = new _003CSelectPlayableMusicDifficulties_003Ed__26(-2);
			obj._003C_003E3__fromPlayLevel = fromPlayLevel;
			obj._003C_003E3__toPlayLevel = toPlayLevel;
			obj._003C_003E3__fromPlayLevelForAppend = fromPlayLevelForAppend;
			obj._003C_003E3__toPlayLevelForAppend = toPlayLevelForAppend;
			obj._003C_003E3__isPlacement = isPlacement;
			return obj;
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CSelectPlayableMusicDifficultyIds_003Ed__27))]
		private static global::System.Collections.Generic.IEnumerable<int> SelectPlayableMusicDifficultyIds(int fromPlayLevel, int toPlayLevel, int fromPlayLevelForAppend, int toPlayLevelForAppend, bool isPlacement)
		{
			_003CSelectPlayableMusicDifficultyIds_003Ed__27 obj = new _003CSelectPlayableMusicDifficultyIds_003Ed__27(-2);
			obj._003C_003E3__fromPlayLevel = fromPlayLevel;
			obj._003C_003E3__toPlayLevel = toPlayLevel;
			obj._003C_003E3__fromPlayLevelForAppend = fromPlayLevelForAppend;
			obj._003C_003E3__toPlayLevelForAppend = toPlayLevelForAppend;
			obj._003C_003E3__isPlacement = isPlacement;
			return obj;
		}

		private static bool GetDifficultyByPlayLevel(in MasterMusicDifficultyValueModel difficulty, int fromLevel, int toLevel, long currentTime)
		{
			MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(difficulty.MusicId);
			if (masterMusicAll != null)
			{
				if (!MusicUtility.IsValidRandomPickMusic(masterMusicAll, currentTime))
				{
					return false;
				}
				int playLevel = difficulty.PlayLevel;
				return playLevel >= fromLevel && playLevel <= toLevel;
			}
			return false;
		}

		public static int GetMyTier(int seasonId)
		{
			UserRankMatchSeason userRankMatchSeason = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userRankMatchSeason.FirstOrDefault((UserRankMatchSeason i) => i.rankMatchSeasonId == seasonId);
			if (userRankMatchSeason != null)
			{
				MasterRankMatchTier masterRankMatchTier = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchTier(userRankMatchSeason.rankMatchTierId);
				if (masterRankMatchTier != null)
				{
					return masterRankMatchTier.tier;
				}
				global::CP.LogUtility.LogError($"シーズン{seasonId}のTier{userRankMatchSeason.rankMatchTierId}に紐づくマスタが見つかりません. Tier0を返します");
				return 0;
			}
			global::CP.LogUtility.LogError($"シーズン{seasonId}に該当するユーザデータが存在しません. Tier0を返します");
			return 0;
		}

		public static MasterRankMatchTier GetMyMasterRankMatchTier(int seasonId)
		{
			UserRankMatchSeason[] userRankMatchSeason = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userRankMatchSeason;
			MasterRankMatchTier masterRankMatchTier;
			if (userRankMatchSeason != null)
			{
				UserRankMatchSeason userRankMatchSeason2 = userRankMatchSeason.FirstOrDefault((UserRankMatchSeason i) => i.rankMatchSeasonId == seasonId);
				string formatMessage;
				if (userRankMatchSeason2 != null)
				{
					masterRankMatchTier = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchTier(userRankMatchSeason2.rankMatchTierId);
					if (masterRankMatchTier != null)
					{
						return masterRankMatchTier;
					}
					formatMessage = $"シーズン{seasonId}のTier{userRankMatchSeason2.rankMatchTierId}に紐づくマスタが見つかりません. ";
				}
				else
				{
					formatMessage = $"シーズン{seasonId}に該当するユーザデータが存在しません.";
				}
				global::CP.LogUtility.LogError(formatMessage);
				masterRankMatchTier = null;
			}
			else
			{
				global::CP.LogUtility.LogError("UserDataManager.Instance.userRankMatchSeason is null");
				masterRankMatchTier = null;
			}
			return masterRankMatchTier;
		}

		public static MasterRankMatchSeason GetMasterRankMatchSeasonInSession()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason> getMasterRankMatchSeasonAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchSeasonAll;
			if (getMasterRankMatchSeasonAll != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason>.Enumerator enumerator = getMasterRankMatchSeasonAll.GetEnumerator();
				while (true)
				{
					long currentTimestamp;
					try
					{
						if (enumerator.MoveNext())
						{
							currentTimestamp = TimeUtility.GetCurrentTimestamp();
							if (enumerator.Current.Value == null)
							{
								throw new global::System.NullReferenceException();
							}
							goto IL_00c8;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00c8:
					if (enumerator.Current.Value.startAt > currentTimestamp || currentTimestamp >= enumerator.Current.Value.closedAt)
					{
						continue;
					}
					((global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason>.Enumerator)enumerator).Dispose();
					return enumerator.Current.Value;
				}
			}
			return null;
		}

		public static MasterRankMatchSeason GetMasterRankMatchSeasonLast()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason> getMasterRankMatchSeasonAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchSeasonAll;
			MasterRankMatchSeason masterRankMatchSeason;
			if (getMasterRankMatchSeasonAll != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason>.ValueCollection.Enumerator enumerator = getMasterRankMatchSeasonAll.Values.GetEnumerator();
				masterRankMatchSeason = null;
				long num = 0L;
				try
				{
					while (enumerator.MoveNext())
					{
						MasterRankMatchSeason current = enumerator.Current;
						long currentTimestamp = TimeUtility.GetCurrentTimestamp();
						long startAt = current.startAt;
						MasterRankMatchSeason masterRankMatchSeason2 = ((startAt > currentTimestamp || num >= startAt) ? masterRankMatchSeason : current);
						num = ((startAt > currentTimestamp || num >= startAt) ? num : startAt);
						masterRankMatchSeason = masterRankMatchSeason2;
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			else
			{
				masterRankMatchSeason = null;
			}
			return masterRankMatchSeason;
		}

		public static MasterRankMatchSeason GetMasterRankMatchSeason(int seasonId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchSeason(seasonId);
		}

		public static MasterRankMatchSeason GetMasterRankMatchSeasonImmediatelyBefore()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason> getMasterRankMatchSeasonAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchSeasonAll;
			MasterRankMatchSeason masterRankMatchSeason;
			if (getMasterRankMatchSeasonAll != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason>.Enumerator enumerator = getMasterRankMatchSeasonAll.GetEnumerator();
				masterRankMatchSeason = null;
				try
				{
					while (enumerator.MoveNext())
					{
						global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterRankMatchSeason> current = enumerator.Current;
						long currentTimestamp = TimeUtility.GetCurrentTimestamp();
						if (current.Value == null)
						{
							throw new global::System.NullReferenceException();
						}
						masterRankMatchSeason = ((current.Value.startAt <= currentTimestamp) ? current.Value : masterRankMatchSeason);
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			else
			{
				masterRankMatchSeason = null;
			}
			return masterRankMatchSeason;
		}

		public static bool TryGetPlayableTimeOf(long currentAt, MasterRankMatchSeason season, out MasterRankMatchSeasonPlayableTime playableTime)
		{
			playableTime = null;
			if (season != null)
			{
				MasterRankMatchSeasonPlayableTime[] rankMatchSeasonPlayableTime = season.rankMatchSeasonPlayableTime;
				int num = CalcTimestampToTotalSeconds(currentAt);
				if (rankMatchSeasonPlayableTime.Length >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						if (rankMatchSeasonPlayableTime[(nint)num2].EndTimeData.TotalSeconds <= num)
						{
							if (num3 + 1 >= rankMatchSeasonPlayableTime.Length)
							{
								break;
							}
							num2 = (uint)(num3 + 1);
							num3++;
							continue;
						}
						playableTime = rankMatchSeasonPlayableTime[(nint)num2];
						break;
					}
				}
				MasterRankMatchSeasonPlayableTime masterRankMatchSeasonPlayableTime = playableTime;
				if (masterRankMatchSeasonPlayableTime == null)
				{
					if (rankMatchSeasonPlayableTime.Length == 0)
					{
						return null != null;
					}
					playableTime = rankMatchSeasonPlayableTime[0];
					return playableTime != null;
				}
				return masterRankMatchSeasonPlayableTime != null;
			}
			return false;
		}

		public static int CalcTimestampToTotalSeconds(long currentAt)
		{
			global::System.DateTime dateTime = TimeUtility.TimestampToDateTime(currentAt);
			int hour = dateTime.Hour;
			int masterConfigToInt = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("date_change_hour");
			int minute = dateTime.Minute;
			int second = dateTime.Second;
			return ((hour >= masterConfigToInt) ? hour : (hour + 24)) * 3600 + minute * 60 + second;
		}

		public static bool PlayableTimeWithIn(long currentAt, MasterRankMatchSeasonPlayableTime playableTime)
		{
			if (playableTime != null)
			{
				global::System.DateTime dateTime = TimeUtility.TimestampToDateTime(currentAt);
				int num = CalcTimestampToTotalSeconds(currentAt);
				if (playableTime.StartTimeData.TotalSeconds > num)
				{
					return false;
				}
				return playableTime.EndTimeData.TotalSeconds > num;
			}
			return true;
		}

		public static bool IsCurrentlyPlayableInSession()
		{
			MasterRankMatchSeason masterRankMatchSeasonInSession = GetMasterRankMatchSeasonInSession();
			if (masterRankMatchSeasonInSession != null)
			{
				return IsAnyPlayable(masterRankMatchSeasonInSession.id);
			}
			return false;
		}

		public static bool IsAnyPlayable(int seasonId)
		{
			MasterRankMatchSeason masterRankMatchSeason = GetMasterRankMatchSeason(seasonId);
			bool flag;
			if (GetEventState(masterRankMatchSeason) == EventUtility.EventState.Playable)
			{
				double totalSeconds = TimeUtility.GetCurrentTime().TimeOfDay.TotalSeconds;
				MasterRankMatchSeasonPlayableTime[] rankMatchSeasonPlayableTime = masterRankMatchSeason.rankMatchSeasonPlayableTime;
				if (rankMatchSeasonPlayableTime.Length < 1)
				{
					flag = false;
				}
				else
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						MasterRankMatchSeasonPlayableTime masterRankMatchSeasonPlayableTime = rankMatchSeasonPlayableTime[(nint)num];
						long totalSeconds2 = masterRankMatchSeasonPlayableTime.StartTimeData.TotalSeconds;
						long totalSeconds3 = masterRankMatchSeasonPlayableTime.EndTimeData.TotalSeconds;
						long checkAt;
						if (totalSeconds == double.PositiveInfinity)
						{
							checkAt = long.MinValue;
						}
						else
						{
							double num3 = totalSeconds;
							checkAt = ((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue)));
						}
						flag = TimeUtility.IsWithinTime(checkAt, totalSeconds2, totalSeconds3);
						if (flag || num2 + 1 >= rankMatchSeasonPlayableTime.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		public static UserRankMatchSeason GetUserRankMatchSeasonInSession()
		{
			UserRankMatchSeason[] userRankMatchSeason = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userRankMatchSeason;
			UserRankMatchSeason userRankMatchSeason2;
			if (userRankMatchSeason != null)
			{
				if (userRankMatchSeason.Length < 1)
				{
					userRankMatchSeason2 = null;
				}
				else
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						userRankMatchSeason2 = userRankMatchSeason[(nint)num];
						long currentTimestamp = TimeUtility.GetCurrentTimestamp();
						MasterRankMatchSeason masterRankMatchSeason = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchSeason(userRankMatchSeason2.rankMatchSeasonId);
						if (masterRankMatchSeason.startAt <= currentTimestamp && currentTimestamp < masterRankMatchSeason.closedAt)
						{
							break;
						}
						if (num2 + 1 < userRankMatchSeason.Length)
						{
							num++;
							num2++;
							continue;
						}
						userRankMatchSeason2 = null;
						break;
					}
				}
			}
			else
			{
				userRankMatchSeason2 = null;
			}
			return userRankMatchSeason2;
		}

		public static UserRankMatchSeason GetUserRankMatchSeasonLast()
		{
			UserRankMatchSeason[] userRankMatchSeason = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userRankMatchSeason;
			if (userRankMatchSeason != null)
			{
				if (userRankMatchSeason.Length < 1)
				{
					return null;
				}
				long num = 0L;
				int num2 = 0;
				long num3 = 0L;
				UserRankMatchSeason userRankMatchSeason2 = null;
				UserRankMatchSeason userRankMatchSeason3;
				long currentTimestamp;
				long startAt;
				while (true)
				{
					userRankMatchSeason3 = userRankMatchSeason[(nint)num];
					currentTimestamp = TimeUtility.GetCurrentTimestamp();
					startAt = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchSeason(userRankMatchSeason3.rankMatchSeasonId).startAt;
					if (num2 + 1 >= userRankMatchSeason.Length)
					{
						break;
					}
					long num4 = num + 1L;
					int num5 = num2 + 1;
					long num6 = ((startAt > currentTimestamp || num3 >= startAt) ? num3 : startAt);
					userRankMatchSeason2 = ((startAt > currentTimestamp || num3 >= startAt) ? userRankMatchSeason2 : userRankMatchSeason3);
					num3 = num6;
					num2 = num5;
					num = num4;
				}
				return (startAt > currentTimestamp || num3 >= startAt) ? userRankMatchSeason2 : userRankMatchSeason3;
			}
			return null;
		}

		public static UserRankMatchSeason[] GetUserRankMatchSeasonNotInSession()
		{
			UserRankMatchSeason[] userRankMatchSeason = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userRankMatchSeason;
			global::System.Collections.Generic.List<global::Sekai.UserRankMatchSeason> list = new global::System.Collections.Generic.List<global::Sekai.UserRankMatchSeason>();
			if (userRankMatchSeason != null)
			{
				MasterRankMatchSeason masterRankMatchSeasonLast = GetMasterRankMatchSeasonLast();
				if (userRankMatchSeason.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						UserRankMatchSeason userRankMatchSeason2 = userRankMatchSeason[(nint)num];
						MasterRankMatchSeason masterRankMatchSeason = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchSeason(userRankMatchSeason2.rankMatchSeasonId);
						if (!TimeUtility.IsWithinCurrentTime(masterRankMatchSeason.startAt, masterRankMatchSeason.closedAt))
						{
							int remainRequiredMatchingCountFinishPlacement = GetRemainRequiredMatchingCountFinishPlacement(userRankMatchSeason2);
							if (masterRankMatchSeasonLast != masterRankMatchSeason && remainRequiredMatchingCountFinishPlacement <= 0 && masterRankMatchSeason.isDisplayResult)
							{
								list.Add(userRankMatchSeason2);
							}
						}
						if (num2 + 1 >= userRankMatchSeason.Length)
						{
							break;
						}
						num++;
						num2++;
					}
				}
				return list.ToArray();
			}
			return null;
		}

		public static int GetUserRankMatchSeasonBonusPointInSession()
		{
			UserRankMatchSeason[] userRankMatchSeason = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userRankMatchSeason;
			if (userRankMatchSeason != null)
			{
				if (userRankMatchSeason.Length < 1)
				{
					return 0;
				}
				long num = 0L;
				int num2 = 0;
				UserRankMatchSeason userRankMatchSeason2;
				while (true)
				{
					userRankMatchSeason2 = userRankMatchSeason[(nint)num];
					MasterRankMatchSeason masterRankMatchSeason = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchSeason(userRankMatchSeason2.rankMatchSeasonId);
					if (TimeUtility.IsWithinCurrentTime(masterRankMatchSeason.startAt, masterRankMatchSeason.closedAt))
					{
						break;
					}
					if (num2 + 1 < userRankMatchSeason.Length)
					{
						num++;
						num2++;
						continue;
					}
					return 0;
				}
				return userRankMatchSeason2.bonusPoint;
			}
			return 0;
		}

		public static SeasonJoinStatusType GetSeasonJoinStatusOf(MasterRankMatchSeason masterSeason)
		{
			if (TryGetUserRankMatchSeason(masterSeason, out var userRankMatchSeason))
			{
				if (GetEventState(masterSeason) != EventUtility.EventState.Playable)
				{
					if (userRankMatchSeason.playCount < 1)
					{
						return SeasonJoinStatusType.NotJoined;
					}
					if (GetRemainRequiredMatchingCountFinishPlacement(userRankMatchSeason) > 0)
					{
						return SeasonJoinStatusType.NotJoined;
					}
				}
				if (GetEventState(masterSeason) == EventUtility.EventState.Playable)
				{
					if (GetRemainRequiredMatchingCountFinishPlacement(userRankMatchSeason) <= 0)
					{
						return SeasonJoinStatusType.Joined;
					}
					return SeasonJoinStatusType.Placement;
				}
				return SeasonJoinStatusType.Joined;
			}
			return SeasonJoinStatusType.NotJoined;
		}

		public static SeasonJoinStatusType GetSeasonJoinStatusOf(MasterRankMatchSeason masterSeason, UserRankMatchSeason userSeason)
		{
			if (userSeason != null)
			{
				if (userSeason.playCount <= 0 && GetEventState(masterSeason) != EventUtility.EventState.Playable)
				{
					return SeasonJoinStatusType.NotJoined;
				}
				if (GetEventState(masterSeason) == EventUtility.EventState.Playable)
				{
					if (GetRemainRequiredMatchingCountFinishPlacement(userSeason) <= 0)
					{
						return SeasonJoinStatusType.Joined;
					}
					return SeasonJoinStatusType.Placement;
				}
				return SeasonJoinStatusType.Joined;
			}
			return SeasonJoinStatusType.NotJoined;
		}

		public static global::System.DateTime GetPlayableEndTimeOf(MasterRankMatchSeason season)
		{
			return season?.AggregateTime ?? default(global::System.DateTime);
		}

		public static int GetRemainRequiredMatchingCountFinishPlacement(UserRankMatchSeason userSeason)
		{
			if (userSeason != null)
			{
				int masterConfigToInt = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("rank_match_placement_play_count");
				int winCount = userSeason.winCount;
				int? num = null;
				num = winCount;
				int loseCount = userSeason.loseCount;
				int? num2 = null;
				num2 = loseCount;
				bool flag;
				int num3;
				if (!num.HasValue)
				{
					flag = false;
					num3 = 0;
				}
				else if (!num2.HasValue)
				{
					flag = false;
					num3 = 0;
				}
				else
				{
					int? num4 = null;
					num4 = num.GetValueOrDefault() + num2.GetValueOrDefault();
					bool hasValue = num4.HasValue;
					num3 = num4.GetValueOrDefault();
					flag = hasValue;
				}
				int drawCount = userSeason.drawCount;
				int? num5 = null;
				num5 = drawCount;
				int num6;
				if (!flag)
				{
					num6 = 0;
				}
				else if (!num5.HasValue)
				{
					num6 = 0;
				}
				else
				{
					int? num7 = null;
					num6 = new int?(num5.GetValueOrDefault() + num3).GetValueOrDefault();
				}
				return masterConfigToInt - num6;
			}
			return 0;
		}

		public static EventUtility.EventState GetEventState(MasterRankMatchSeason master)
		{
			if (master != null)
			{
				long currentTimestamp = TimeUtility.GetCurrentTimestamp();
				long startAt = master.startAt;
				long aggregatedAt = master.aggregatedAt;
				if (startAt <= currentTimestamp && currentTimestamp < aggregatedAt)
				{
					return EventUtility.EventState.Playable;
				}
				long rankingPublishedAt = master.rankingPublishedAt;
				if (aggregatedAt <= currentTimestamp && currentTimestamp < rankingPublishedAt)
				{
					return EventUtility.EventState.Aggrigate;
				}
				if (rankingPublishedAt > currentTimestamp)
				{
					return EventUtility.EventState.None;
				}
				return (currentTimestamp < master.closedAt) ? EventUtility.EventState.Result : EventUtility.EventState.None;
			}
			return EventUtility.EventState.None;
		}

		public static string GetAssetFileName(bool doneSpecialTraining)
		{
			return (!doneSpecialTraining) ? "normal" : "after_training";
		}

		public static (int scaleUpLimit, int scaleDownLimit) GetMatchingScaleLimit(int myTier, int maxScaleSize)
		{
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchTierAll.Values.Min((MasterRankMatchTier i) => i.tier);
			int num2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchTierAll.Values.Max((MasterRankMatchTier i) => i.tier);
			(int, int) result = default;
			result = ((maxScaleSize + myTier <= num2) ? maxScaleSize : (num2 - myTier), (myTier - maxScaleSize >= num) ? maxScaleSize : (myTier - num));
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<(bool success, global::Sekai.UserRankMatchSeason userSeason)> SafePostPlacementAPIAsync(MasterRankMatchSeason masterSeason, global::System.Action Interruption)
		{
			if (!TryGetUserRankMatchSeason(masterSeason, out var result))
			{
				APICore<EmptyRequest, global::Sekai.RankLive.RankLivePlacementAPIResponse> apiCore = null;
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() =>
				{
					APICore<EmptyRequest, global::Sekai.RankLive.RankLivePlacementAPIResponse> aPICore = apiCore;
					return aPICore == null || (uint)(aPICore.CurrentState + -17) > 1u;
				});
				if (apiCore.CurrentState != APIState.SuccessComplete)
				{
					result = null;
				}
			}
			UserRankMatchSeason userRankMatchSeason = result;
			return (userRankMatchSeason == null, userRankMatchSeason);
		}

		private static APIErrorHandleActionAssign PlacementAPIErrorHandler(global::CP.UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
		{
			if (httpInfo != null)
			{
				if (httpInfo.ResultInfo.StatusCode == 409)
				{
					string errorCode = clientErrorInfo.Response.ErrorCode;
					if (!(errorCode == "rank_match_season_ban"))
					{
						return null;
					}
					ShowBannedPlayDialog(() =>
					{
						ScreenManager.Instance.ClearScreenStack();
						ScreenManager.Instance.PushScreenStack(MenuScreenType.Home);
						ScreenManager.Instance.ChangeUIScreen(MenuScreenType.LiveTop);
					});
					return new APIErrorHandleActionAssign(errorCode, APICoreParam.AfterErrorDetectionType.Through, APICoreParam.AfterInterruptionType.Stay);
				}
				return null;
			}
			global::CP.LogUtility.LogError("HttpInfo is not found.");
			return null;
		}

		public static int GetClassCountOf(MasterRankMatchTier masterTier)
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterRankMatchTier>> list = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRankMatchTierAll.Where((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterRankMatchTier> x) =>
			{
				MasterRankMatchTier masterRankMatchTier2 = masterTier;
				return x.Value.rankMatchGradeId == masterRankMatchTier2.rankMatchGradeId;
			}).ToList();
			list.Sort((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterRankMatchTier> a, global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterRankMatchTier> b) => a.Value.rankMatchClassId - b.Value.rankMatchClassId);
			if (list.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterRankMatchTier> keyValuePair = list[num];
					MasterRankMatchTier masterRankMatchTier = masterTier;
					if (keyValuePair.Value.rankMatchClassId == masterRankMatchTier.rankMatchClassId)
					{
						break;
					}
					if (num + 1 < list.Count)
					{
						num++;
						continue;
					}
					return num + 1;
				}
				return num + 1;
			}
			return 0;
		}

		public static bool TryGetLatestResultIfInvalidLive(out global::Sekai.RankLive.UserRankMatchResult result)
		{
			result = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userRankMatchResult;
			global::Sekai.RankLive.UserRankMatchResult userRankMatchResult = result;
			if (userRankMatchResult != null)
			{
				if (string.IsNullOrEmpty(userRankMatchResult.liveId))
				{
					return false;
				}
				if (result.Status == global::Sekai.RankLive.UserRankMatchResult.LiveStatus.result)
				{
					return false;
				}
				if (result.Status == global::Sekai.RankLive.UserRankMatchResult.LiveStatus.finish)
				{
					return false;
				}
				if (result.Status == global::Sekai.RankLive.UserRankMatchResult.LiveStatus.cleared)
				{
					return false;
				}
				MasterRankMatchSeason masterRankMatchSeason = GetMasterRankMatchSeason(result.rankMatchSeasonId);
				if (masterRankMatchSeason == null)
				{
					return false;
				}
				return TimeUtility.IsWithinCurrentTime(masterRankMatchSeason.startAt, masterRankMatchSeason.closedAt);
			}
			return false;
		}

		public static bool TryGetLatestResultIfStausFinish(out global::Sekai.RankLive.UserRankMatchResult result)
		{
			result = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userRankMatchResult;
			global::Sekai.RankLive.UserRankMatchResult userRankMatchResult = result;
			if (userRankMatchResult != null)
			{
				if (string.IsNullOrEmpty(userRankMatchResult.liveId))
				{
					return false;
				}
				return result.Status == global::Sekai.RankLive.UserRankMatchResult.LiveStatus.finish;
			}
			return false;
		}

		public static string GetJwtEncodedScore(in global::Sekai.RankLive.IngameResultJson result)
		{
			return global::CP.JWTSerializer.Encode(result.EnumerateParameterForJwt().ToDictionary(((string, object) i) => i.Item1, ((string, object) i) => i.Item2), global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.RankLiveJwtSecretKey, global::JWT.JwtHashAlgorithm.HS256);
		}

		public static void ShowNotStartSeasonDialog(global::System.Action onOk = null)
		{
			ScreenManager.Instance.ShowSubWindowDialog<SubWindowDialog>(WordingManager.Get("MSG_RANK_MATCH_RELEASE_WAIT"), () =>
			{
				onOk?.Invoke();
			});
		}

		public static string ReportTypeWording(global::Sekai.RankLive.RankLiveLocalCache.ReportType lastReportType)
		{
			return lastReportType switch
			{
				global::Sekai.RankLive.RankLiveLocalCache.ReportType.Lose => "MSG_NO_CONTEST_RANK_MATCH_TIMEOUT", 
				global::Sekai.RankLive.RankLiveLocalCache.ReportType.Cheat => "MSG_NO_CONTEST_RANK_MATCH_CHEAT", 
				_ => "MSG_NO_CONTEST_RANK_MATCH_HARASSMENT", 
			};
		}

		public static void ShowResultDisconnectDialog(bool isReport, long penaltyJudgeStartAt, global::System.Action onClickOk = null, DisplayLayerType layerType = DisplayLayerType.Layer_Dialog)
		{
			if (isReport)
			{
			}
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonMediumDialog, "TITLE_RANK_MATCH_WARN_PENALTY_DIALOG", "MSG_NO_CONTEST_RANK_MATCH_HARASSMENT", "WORD_OK", () =>
			{
				onClickOk?.Invoke();
			}, layerType);
		}

		public static void ExecuteReportPenaltyApiAndForget(int penaltyCount = 0, string liveId = "", long penaltyJudgeStartAt = 0L)
		{
			MasterRankMatchSeason masterRankMatchSeasonInSession = GetMasterRankMatchSeasonInSession();
			if (masterRankMatchSeasonInSession == null)
			{
				return;
			}
		}

		public static void ExecuteReportPenaltyApiForLive(string liveId, long penaltyJudgeStartAt, global::System.Action onSuccess = null, bool allowThrough = false)
		{
			ExecuteReportPenaltyApiInternal(0, liveId, onSuccess, allowThrough, penaltyJudgeStartAt);
		}

		public static void ExecuteReportPenaltyApiForMatching(int penaltyCount, long penaltyJudgeStartAt, global::System.Action onSuccess = null, bool allowThrough = false)
		{
			ExecuteReportPenaltyApiInternal(penaltyCount, string.Empty, onSuccess, allowThrough, penaltyJudgeStartAt);
		}

		public static void UpdateLocalCachePenaltyReport(global::Sekai.RankLive.RankLiveLocalCache.ReportType reportType)
		{
			global::Sekai.RankLive.RankLiveLocalCache rankLiveLocalCache = global::Sekai.RankLive.RankLiveLocalCache.LoadFromStorage();
			rankLiveLocalCache.LastReportType = reportType;
			if (reportType != global::Sekai.RankLive.RankLiveLocalCache.ReportType.None)
			{
				rankLiveLocalCache.PenaltyJudgeStartAt = TimeUtility.DateTimeToTimestamp(global::System.DateTime.Now);
			}
			if (!rankLiveLocalCache.ExistsSeasonInfo)
			{
				rankLiveLocalCache.FlushPenaltyInfo();
			}
			global::Sekai.RankLive.RankLiveLocalCache.SaveToStorage(rankLiveLocalCache);
		}

		public static void UpdateLiveTopDialogReportType(global::Sekai.RankLive.RankLiveLocalCache.ReportType reportType)
		{
			global::Sekai.RankLive.RankLiveLocalCache rankLiveLocalCache = global::Sekai.RankLive.RankLiveLocalCache.LoadFromStorage();
			rankLiveLocalCache.LiveTopReportType = reportType;
			global::Sekai.RankLive.RankLiveLocalCache.SaveToStorage(rankLiveLocalCache);
		}

		public static global::Sekai.RankLive.RankLiveLocalCache.ReportType GetLiveTopDialogReportType()
		{
			return global::Sekai.RankLive.RankLiveLocalCache.LoadFromStorage().LiveTopReportType;
		}

		public static void ResetLocalCachePenaltyCount()
		{
			global::Sekai.RankLive.RankLiveLocalCache rankLiveLocalCache = global::Sekai.RankLive.RankLiveLocalCache.LoadFromStorage();
			rankLiveLocalCache.PenaltyCountBySeasonId = default;
			global::Sekai.RankLive.RankLiveLocalCache.SaveToStorage(rankLiveLocalCache);
		}

		public static global::Sekai.RankLive.RankLiveLocalCache.ReportType GetLatestLocalCachePenaltyReportType()
		{
			return global::Sekai.RankLive.RankLiveLocalCache.LoadFromStorage()?.LastReportType ?? global::Sekai.RankLive.RankLiveLocalCache.ReportType.None;
		}

		public static long GetLatestLocalCachePenaltyJudgeStartAt()
		{
			global::Sekai.RankLive.RankLiveLocalCache rankLiveLocalCache = global::Sekai.RankLive.RankLiveLocalCache.LoadFromStorage();
			if (rankLiveLocalCache == null)
			{
				return 0L;
			}
			if (rankLiveLocalCache.LastReportType != global::Sekai.RankLive.RankLiveLocalCache.ReportType.None)
			{
				return rankLiveLocalCache.PenaltyJudgeStartAt;
			}
			return 0L;
		}

		public static bool TryGetLatestLocalCachePenaltyReportSeasonId(out int seasonId)
		{
			seasonId = 0;
			global::Sekai.RankLive.RankLiveLocalCache rankLiveLocalCache = global::Sekai.RankLive.RankLiveLocalCache.LoadFromStorage();
			if (rankLiveLocalCache == null)
			{
				return false;
			}
			return GetMasterRankMatchSeason(seasonId = rankLiveLocalCache.SeasonId) != null;
		}

		private static void ExecuteReportPenaltyApiInternal(int penaltyCount, string liveId, global::System.Action onSuccess, bool allowThrough, long penaltyJudgeStartAt)
		{
			MasterRankMatchSeason masterRankMatchSeasonInSession = GetMasterRankMatchSeasonInSession();
			if (masterRankMatchSeasonInSession != null)
			{
				if (!(APIExecutor.Instance != null))
				{
					return;
				}
			}
			else
			{
				onSuccess?.Invoke();
			}
		}

		public static MasterRankMatchPenalty.RankMatchPenaltyType GetCurrentPenaltyType()
		{
			UserRankMatchSeason userRankMatchSeasonInSession = GetUserRankMatchSeasonInSession();
			if (userRankMatchSeasonInSession != null)
			{
				int penaltyCount = userRankMatchSeasonInSession.penaltyCount;
				if (penaltyCount == 0)
				{
					return MasterRankMatchPenalty.RankMatchPenaltyType.none;
				}
				return GetMasterRankMatchPenalty(penaltyCount).PenaltyType;
			}
			return MasterRankMatchPenalty.RankMatchPenaltyType.none;
		}

		public static bool NeedToShowWarnPopup(MasterRankMatchPenalty.RankMatchPenaltyType currentPenaltyType)
		{
			global::Sekai.RankLive.RankLiveLocalCache rankLiveLocalCache = global::Sekai.RankLive.RankLiveLocalCache.LoadFromStorage();
			UserRankMatchSeason userRankMatchSeasonInSession;
			bool flag;
			global::System.Exception ex2;
			bool noRecord;
			try
			{
				userRankMatchSeasonInSession = GetUserRankMatchSeasonInSession();
				if (userRankMatchSeasonInSession != null)
				{
					if ((uint)(currentPenaltyType + -2) < 2u)
					{
						flag = TimeUtility.IsPassedCurrentTime(userRankMatchSeasonInSession.playableAt);
						goto IL_00b6;
					}
					if (currentPenaltyType != MasterRankMatchPenalty.RankMatchPenaltyType.warning_pop_pop)
					{
						ex2 = null;
						goto IL_024e;
					}
					noRecord = rankLiveLocalCache.NoRecord;
					goto IL_0118;
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_024e;
			}
			bool result;
			if (rankLiveLocalCache != null)
			{
				ex2 = null;
				result = true;
				((global::System.IDisposable)rankLiveLocalCache).Dispose();
			}
			else
			{
				ex2 = null;
				result = true;
			}
			goto IL_02eb;
			IL_00b6:
			if (rankLiveLocalCache != null)
			{
				result = !flag;
				ex2 = null;
				((global::System.IDisposable)rankLiveLocalCache).Dispose();
			}
			else
			{
				result = !flag;
				ex2 = null;
			}
			IL_02eb:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_024e:
			if (rankLiveLocalCache != null)
			{
				result = false;
				((global::System.IDisposable)rankLiveLocalCache).Dispose();
			}
			else
			{
				result = false;
			}
			goto IL_02eb;
			IL_0118:
			if (!noRecord)
			{
				if (((global::System.Collections.Generic.KeyValuePair<int, int>)rankLiveLocalCache.PenaltyCountBySeasonId).Key == userRankMatchSeasonInSession.rankMatchSeasonId)
				{
					if (((global::System.Collections.Generic.KeyValuePair<int, int>)rankLiveLocalCache.PenaltyCountBySeasonId).Value < userRankMatchSeasonInSession.penaltyCount)
					{
						ex2 = null;
						result = true;
						((global::System.IDisposable)rankLiveLocalCache).Dispose();
					}
					else
					{
						ex2 = null;
						result = false;
						((global::System.IDisposable)rankLiveLocalCache).Dispose();
					}
				}
				else
				{
					ex2 = null;
					result = false;
					((global::System.IDisposable)rankLiveLocalCache).Dispose();
				}
			}
			else
			{
				ex2 = null;
				result = true;
				((global::System.IDisposable)rankLiveLocalCache).Dispose();
			}
			goto IL_02eb;
		}

		public static void ShowWarnPenaltyDialog(global::System.Action onClick, bool isLiveTop = false)
		{
			global::Sekai.RankLive.RankLiveLocalCache rankLiveLocalCache = global::Sekai.RankLive.RankLiveLocalCache.LoadFromStorage();
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonMediumDialog, "TITLE_RANK_MATCH_WARN_PENALTY_DIALOG", (!isLiveTop) ? rankLiveLocalCache.ReportTypeWording : rankLiveLocalCache.LiveTopReportTypeWording, "WORD_OK", onClick);
		}

		public static void ShowPlayLimitedByTimeDialog()
		{
		}

		public static void ShowBannedPlayDialog(global::System.Action onClickOk = null)
		{
			ScreenManager.Instance.ShowSubWindowDialog<SubWindowDialog>(null, onClickOk, allowCloseExternal: true, DialogType.MultiLiveBannedPlaySubWindowDialog);
		}

		public static void ShowOnlyHarassmentDialog(global::System.Action onOk = null)
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonMediumDialog, "TITLE_RANK_MATCH_WARN_PENALTY_DIALOG", "MSG_NO_CONTEST_RANK_MATCH_HARASSMENT", "WORD_OK", () =>
			{
				onOk?.Invoke();
				ScreenManager.Instance.ClearScreenStack();
				ScreenManager.Instance.PushScreenStack(MenuScreenType.Home);
				ScreenManager.Instance.ChangeUIScreen(MenuScreenType.LiveTop);
			}, DisplayLayerType.Layer_Overlay);
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CSelectPlayableMusicDifficulties_003Ed__26 : global::System.Collections.Generic.IEnumerable<global::Sekai.MasterMusicDifficultyValueModel>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<global::Sekai.MasterMusicDifficultyValueModel>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal MasterMusicDifficultyValueModel _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			internal int fromPlayLevel;

			public int _003C_003E3__fromPlayLevel;

			internal int toPlayLevel;

			public int _003C_003E3__toPlayLevel;

			internal bool isPlacement;

			public bool _003C_003E3__isPlacement;

			internal int fromPlayLevelForAppend;

			public int _003C_003E3__fromPlayLevelForAppend;

			internal int toPlayLevelForAppend;

			public int _003C_003E3__toPlayLevelForAppend;

			internal long _003CcurrentTime_003E5__2;

			internal global::System.Collections.Generic.IEnumerator<global::Sekai.MasterMusicDifficultyValueModel> _003C_003E7__wrap2;

			internal MasterMusicDifficultyValueModel _003CmusicDifficulty_003E5__4;

			MasterMusicDifficultyValueModel global::System.Collections.Generic.IEnumerator<global::Sekai.MasterMusicDifficultyValueModel>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003CSelectPlayableMusicDifficulties_003Ed__26(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = global::System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
				int num = _003C_003E1__state;
				if (num == -3 || num == 1 || num == 2)
				{
					_003C_003Em__Finally1();
				}
			}

			public bool MoveNext()
			{
				try
				{
					int num = _003C_003E1__state;
					if (num != 2)
					{
						if (num == 1)
						{
							_003C_003E1__state = -3;
							goto IL_0334;
						}
						if (num != 0)
						{
							return false;
						}
						_003C_003E1__state = -1;
						_003CcurrentTime_003E5__2 = TimeUtility.GetCurrentTimestamp();
						_003C_003E7__wrap2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicDifficultyAll().Values.Select((MasterMusicDifficulty x) =>
						{
							MasterMusicDifficultyValueModel masterMusicDifficultyValueModel = default;
							return new MasterMusicDifficultyValueModel(x);
						}).GetEnumerator();
						_003C_003E1__state = -3;
					}
					else
					{
						_003C_003E1__state = -3;
					}
					goto IL_01dc;
					IL_0334:
					if (!(isPlacement || !_003CmusicDifficulty_003E5__4.IsAppend || !GetDifficultyByPlayLevel(fromLevel: fromPlayLevelForAppend, toLevel: toPlayLevelForAppend, currentTime: _003CcurrentTime_003E5__2, difficulty: in _003CmusicDifficulty_003E5__4)))
					{
						_003C_003E2__current = _003CmusicDifficulty_003E5__4;
						_003C_003E1__state = 2;
						return true;
					}
					IL_01dc:
					if (_003C_003E7__wrap2.MoveNext())
					{
						MasterMusicDifficultyValueModel current = _003C_003E7__wrap2.Current;
						_003CmusicDifficulty_003E5__4.Id = current.Id;
						_003CmusicDifficulty_003E5__4.MusicDifficulty = current.MusicDifficulty;
						_003CmusicDifficulty_003E5__4.IsAppend = current.IsAppend;
						_003CmusicDifficulty_003E5__4.MusicId = current.MusicId;
						bool isAppend = _003CmusicDifficulty_003E5__4.IsAppend;
						_003CmusicDifficulty_003E5__4.PlayLevel = current.PlayLevel;
						if (isAppend || !GetDifficultyByPlayLevel(fromLevel: fromPlayLevel, toLevel: toPlayLevel, currentTime: _003CcurrentTime_003E5__2, difficulty: in _003CmusicDifficulty_003E5__4))
						{
							goto IL_0334;
						}
						_003C_003E2__current = _003CmusicDifficulty_003E5__4;
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap2 = null;
					return false;
				}
				catch
				{
					//try-fault
					((global::System.IDisposable)this).Dispose();
					throw;
				}
			}

			internal void _003C_003Em__Finally1()
			{
				_003C_003E1__state = -1;
				_003C_003E7__wrap2?.Dispose();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<global::Sekai.MasterMusicDifficultyValueModel> global::System.Collections.Generic.IEnumerable<global::Sekai.MasterMusicDifficultyValueModel>.GetEnumerator()
			{
				_003CSelectPlayableMusicDifficulties_003Ed__26 obj;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != global::System.Environment.CurrentManagedThreadId)
					{
						obj = new _003CSelectPlayableMusicDifficulties_003Ed__26(0);
					}
					else
					{
						_003C_003E1__state = 0;
						obj = this;
					}
				}
				else
				{
					obj = new _003CSelectPlayableMusicDifficulties_003Ed__26(0);
				}
				obj.fromPlayLevel = _003C_003E3__fromPlayLevel;
				obj.toPlayLevel = _003C_003E3__toPlayLevel;
				obj.fromPlayLevelForAppend = _003C_003E3__fromPlayLevelForAppend;
				obj.toPlayLevelForAppend = _003C_003E3__toPlayLevelForAppend;
				obj.isPlacement = _003C_003E3__isPlacement;
				return obj;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<global::Sekai.MasterMusicDifficultyValueModel>)this).GetEnumerator();
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CSelectPlayableMusicDifficultyIds_003Ed__27 : global::System.Collections.Generic.IEnumerable<int>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<int>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal int _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			internal int fromPlayLevel;

			public int _003C_003E3__fromPlayLevel;

			internal int toPlayLevel;

			public int _003C_003E3__toPlayLevel;

			internal bool isPlacement;

			public bool _003C_003E3__isPlacement;

			internal int fromPlayLevelForAppend;

			public int _003C_003E3__fromPlayLevelForAppend;

			internal int toPlayLevelForAppend;

			public int _003C_003E3__toPlayLevelForAppend;

			internal long _003CcurrentTime_003E5__2;

			internal global::System.Collections.Generic.IEnumerator<global::Sekai.MasterMusicDifficultyValueModel> _003C_003E7__wrap2;

			internal MasterMusicDifficultyValueModel _003CmusicDifficulty_003E5__4;

			int global::System.Collections.Generic.IEnumerator<int>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003CSelectPlayableMusicDifficultyIds_003Ed__27(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = global::System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
				int num = _003C_003E1__state;
				if (num == -3 || num == 1 || num == 2)
				{
					_003C_003Em__Finally1();
				}
			}

			public bool MoveNext()
			{
				try
				{
					int num = _003C_003E1__state;
					if (num != 2)
					{
						if (num == 1)
						{
							_003C_003E1__state = -3;
							goto IL_0334;
						}
						if (num != 0)
						{
							return false;
						}
						_003C_003E1__state = -1;
						_003CcurrentTime_003E5__2 = TimeUtility.GetCurrentTimestamp();
						_003C_003E7__wrap2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicDifficultyAll().Values.Select((MasterMusicDifficulty x) =>
						{
							MasterMusicDifficultyValueModel masterMusicDifficultyValueModel = default;
							return new MasterMusicDifficultyValueModel(x);
						}).GetEnumerator();
						_003C_003E1__state = -3;
					}
					else
					{
						_003C_003E1__state = -3;
					}
					goto IL_01dc;
					IL_0334:
					if (!(isPlacement || !_003CmusicDifficulty_003E5__4.IsAppend || !GetDifficultyByPlayLevel(fromLevel: fromPlayLevelForAppend, toLevel: toPlayLevelForAppend, currentTime: _003CcurrentTime_003E5__2, difficulty: in _003CmusicDifficulty_003E5__4)))
					{
						_003C_003E2__current = _003CmusicDifficulty_003E5__4.Id;
						_003C_003E1__state = 2;
						return true;
					}
					IL_01dc:
					if (_003C_003E7__wrap2.MoveNext())
					{
						MasterMusicDifficultyValueModel current = _003C_003E7__wrap2.Current;
						_003CmusicDifficulty_003E5__4.Id = current.Id;
						_003CmusicDifficulty_003E5__4.MusicDifficulty = current.MusicDifficulty;
						_003CmusicDifficulty_003E5__4.IsAppend = current.IsAppend;
						_003CmusicDifficulty_003E5__4.MusicId = current.MusicId;
						bool isAppend = _003CmusicDifficulty_003E5__4.IsAppend;
						_003CmusicDifficulty_003E5__4.PlayLevel = current.PlayLevel;
						if (isAppend || !GetDifficultyByPlayLevel(fromLevel: fromPlayLevel, toLevel: toPlayLevel, currentTime: _003CcurrentTime_003E5__2, difficulty: in _003CmusicDifficulty_003E5__4))
						{
							goto IL_0334;
						}
						_003C_003E2__current = _003CmusicDifficulty_003E5__4.Id;
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap2 = null;
					return false;
				}
				catch
				{
					//try-fault
					((global::System.IDisposable)this).Dispose();
					throw;
				}
			}

			internal void _003C_003Em__Finally1()
			{
				_003C_003E1__state = -1;
				_003C_003E7__wrap2?.Dispose();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<int> global::System.Collections.Generic.IEnumerable<int>.GetEnumerator()
			{
				_003CSelectPlayableMusicDifficultyIds_003Ed__27 obj;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != global::System.Environment.CurrentManagedThreadId)
					{
						obj = new _003CSelectPlayableMusicDifficultyIds_003Ed__27(0);
					}
					else
					{
						_003C_003E1__state = 0;
						obj = this;
					}
				}
				else
				{
					obj = new _003CSelectPlayableMusicDifficultyIds_003Ed__27(0);
				}
				obj.fromPlayLevel = _003C_003E3__fromPlayLevel;
				obj.toPlayLevel = _003C_003E3__toPlayLevel;
				obj.fromPlayLevelForAppend = _003C_003E3__fromPlayLevelForAppend;
				obj.toPlayLevelForAppend = _003C_003E3__toPlayLevelForAppend;
				obj.isPlacement = _003C_003E3__isPlacement;
				return obj;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<int>)this).GetEnumerator();
			}
		}
	}
}
