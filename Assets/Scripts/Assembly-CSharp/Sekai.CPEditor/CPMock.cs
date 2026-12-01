using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.CustomProfile;
using UnityEngine;

namespace Sekai.CPEditor
{
	/// <summary>
	/// A "everything maxed" account built from master data, in the shape of a captured suite/user.
	/// Only the fields that have no single maximum come from <see cref="Options"/>.
	/// </summary>
	public static class CPMock
	{
		[Serializable]
		public class Options
		{
			public string Name = "SekaiCP";
			public string Word = string.Empty;
			public int Rank = 999;
			/// <summary>Deck members, leader first. Empty = the five strongest cards with different characters.</summary>
			public List<int> DeckCardIds = new List<int>();
			/// <summary>Up to three honors shown on the profile. Empty = the rarest honors.</summary>
			public List<int> HonorIds = new List<int>();
		}

		public const long MockUserId = 1000000000000001L;

		private static MasterDataManager M => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		/// <summary>Everything owned and at its maximum. Name, deck and honors come from <see cref="ApplyOptions"/>.</summary>
		public static SuiteUser Build(Options o)
		{
			o = o ?? new Options();
			SuiteUser built = BuildMaxed();
			ApplyOptions(built, o);
			return built;
		}

		private static SuiteUser BuildMaxed()
		{
			long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			var s = new SuiteUser();

			// --- cards: max level, max skill, master rank 5, trained, every episode read ---
			Dictionary<CardRarityType, MasterCardRarity> rarities = M.GetMasterCardRarityMap();
			Dictionary<int, List<MasterCardEpisode>> episodes = M.GetMasterCardEpisodeMap().Values
				.GroupBy(e => e.cardId).ToDictionary(g => g.Key, g => g.ToList());
			var cards = new List<UserCard>();
			foreach (MasterCard mc in M.GetMasterCardMap().Values.OrderBy(c => c.id))
			{
				rarities.TryGetValue(mc.RarityType, out MasterCardRarity r);
				bool trainable = r != null && r.trainingMaxLevel > 0;
				var uc = new UserCard
				{
					userId = MockUserId,
					cardId = mc.id,
					level = r == null ? 1 : (trainable ? r.trainingMaxLevel : r.maxLevel),
					skillLevel = r == null ? 1 : Math.Max(1, r.maxSkillLevel),
					masterRank = 5,
					specialTrainingStatus = trainable ? "done" : "not_doing",
					defaultImage = trainable ? "special_training" : "original",
					duplicateCount = 0,
					createdAt = now
				};
				uc.episodes = episodes.TryGetValue(mc.id, out var eps)
					? eps.Select(e => new UserCardEpisode { cardEpisodeId = e.id, scenarioStatus = "already_read", scenarioStatusReasons = new string[0], isNotSkipped = true }).ToArray()
					: new UserCardEpisode[0];
				cards.Add(uc);
			}
			s.userCards = cards.ToArray();

			// --- account ---
			s.userRegistration = new UserRegistration { userId = MockUserId, platform = "android", registeredAt = (ulong)now };
			s.userGamedata = new UserGamedata { userId = MockUserId, name = string.Empty, deck = 1, rank = 1, customProfileId = 1 };
			s.userProfile = new UserProfile { word = string.Empty, profileImageType = "leader", twitterId = string.Empty };
			s.userDecks = new[] { new UserDeck { userId = MockUserId, deckId = 1, name = "1" } };

			// --- honors ---
			Dictionary<int, MasterHonor> honors = M.GetMasterHonorMap();
			s.userHonors = honors.Values.Select(h => new UserHonor { honorId = h.id, level = MaxLevel(h.levels?.Select(l => l.level)), obtainedAt = now }).ToArray();
			s.userBondsHonors = M.GetMasterBondsHonors().Select(b => new UserBondsHonor { bondsHonorId = b.id, level = MaxLevel(b.levels?.Select(l => l.level)), obtainedAt = now }).ToArray();
			s.userBondsHonorWords = M.BondsHonorWords.Keys.Select(id => new UserBondsHonorWord { bondsHonorWordId = id, obtainedAt = now }).ToArray();
			s.userHonorBackgrounds = (M.HonorBackgrounds?.Keys ?? Enumerable.Empty<int>()).Select(id => new ApiData.UserHonorBackground { honorBackgroundId = id, obtainedAt = now }).ToArray();
			s.userHonorWords = (M.HonorWords?.Keys ?? Enumerable.Empty<int>()).Select(id => new ApiData.UserHonorWord { honorWordId = id, obtainedAt = now }).ToArray();

			// --- stamps, custom profile resources, omikuji ---
			s.userStamps = M.GetMasterStampMap().Keys.Select(id => new UserStamp { userId = MockUserId, stampId = id, obtainedAt = (ulong)now }).ToArray();
			var resources = new List<UserCustomProfileResource>();
			foreach (var pair in M.CustomProfileResourcesTable)
			{
				foreach (MasterResource res in pair.Value)
				{
					resources.Add(new UserCustomProfileResource { customProfileResourceId = res.id, customProfileResourceType = pair.Key.ToString(), quantity = 999 });
				}
			}
			s.userCustomProfileResources = resources.ToArray();
			s.userCustomProfiles = new[] { new UserCustomProfile { customProfileId = 1, name = "1" } };
			s.userCustomProfileCards = new UserCustomProfileCard[0];
			s.userCustomProfileResourceUsages = new UserCustomProfileResourceUsages[0];
			s.userOmikujis = M.GetAllMasterOmikujis()
				.Select(x => new LotteryGame.UserOmikuji { omikujiGroupId = x.omikujiGroupId, omikujiId = x.id, drawCount = 1 }).ToArray();

			// --- live records: every difficulty full perfect ---
			var results = new List<UserMusicResult>();
			foreach (MasterMusicDifficulty d in M.GetMasterMusicDifficultyAll().Values)
			{
				results.Add(new UserMusicResult
				{
					musicId = d.musicId,
					musicDifficultyType = d.musicDifficulty,
					playType = "solo",
					playResult = "full_perfect",
					highScore = 3000000,
					fullComboFlg = true,
					fullPerfectFlg = true
				});
			}
			s.userMusicResults = results.ToArray();
			s.userMusics = M.GetMasterMusicAllMap().Keys.Select(id => new UserMusic { musicId = id }).ToArray();

			// --- characters ---
			var maxRank = M.GetMasterCharacterRanks().GroupBy(r => r.characterId).ToDictionary(g => g.Key, g => g.Max(r => r.characterRank));
			var charaIds = M.GetMasterGameCharacterList().Select(c => c.id).ToList();
			s.userCharacters = charaIds.Select(id => new UserCharacter { userId = MockUserId, characterId = id, characterRank = maxRank.TryGetValue(id, out int rk) ? rk : 1 }).ToArray();
			var stageMax = new Dictionary<int, MasterChallengeLiveStage>();
			foreach (int id in charaIds)
			{
				MasterChallengeLiveStage top = M.GetMasterChallengeLiveStages(id)?.OrderByDescending(x => x.rank).FirstOrDefault();
				if (top != null)
				{
					stageMax[id] = top;
				}
			}
			s.userChallengeLiveSoloResults = charaIds.Select(id => new UserChallengeLiveSoloResult { characterId = id, highScore = 3000000 }).ToArray();
			s.userChallengeLiveSoloStages = charaIds.Where(stageMax.ContainsKey).Select(id => new UserChallengeLiveSoloStage
			{
				characterId = id,
				challengeLiveStageType = ChallengeLiveStageType.normal.ToString(),
				rank = stageMax[id].rank,
				challengeLiveStageId = stageMax[id].id,
				challengeLiveStageStatus = ChallengeLiveStageStatus.complete.ToString()
			}).ToArray();

			// --- power bonuses: area items, MySEKAI gates, canvases, fixtures ---
			s.userAreas = (M.GetMasterAreaItemAll() ?? new MasterAreaItem[0]).GroupBy(a => a.areaId).Select(g => new UserArea
			{
				areaId = g.Key,
				actionSets = new UserActionSet[0],
				areaItems = g.Select(a => new UserAreaItem { areaItemId = a.id, level = MaxLevel(M.GetMasterAreaItemLevel(a.id)?.Select(l => l.level)) }).ToArray()
			}).ToArray();
			var gateMax = (M.GetMysekaiGateLevels() ?? new ApiData.MasterMysekaiGateLevel[0]).GroupBy(x => x.mysekaiGateId).ToDictionary(g => g.Key, g => g.Max(x => x.level));
			s.userMysekaiGates = gateMax.Select(p => new ApiData.UserMysekaiGate { mysekaiGateId = p.Key, mysekaiGateLevel = p.Value }).ToArray();
			s.userMysekaiCanvases = cards.Select(c => new ApiData.UserMysekaiCanvas { cardId = c.cardId, isSpecialTraining = c.specialTrainingStatus == "done", quantity = 1, lastObtainedAt = now }).ToArray();
			s.userMysekaiFixtureGameCharacterPerformanceBonuses = charaIds.Select(id => new ApiData.UserMysekaiFixtureGameCharacterPerformanceBonus { gameCharacterId = id, totalBonusRate = 100000 }).ToArray();
			return s;
		}

		/// <summary>
		/// The fields that have no single maximum, on any suite (generated or captured).
		/// An empty deck or honor list picks the strongest cards / rarest honors.
		/// </summary>
		public static void ApplyOptions(SuiteUser s, Options o)
		{
			if (s.userGamedata == null)
			{
				s.userGamedata = new UserGamedata { userId = MockUserId, deck = 1 };
			}
			if (s.userProfile == null)
			{
				s.userProfile = new UserProfile { profileImageType = "leader", twitterId = string.Empty };
			}
			if (o.Name != null)
			{
				s.userGamedata.name = o.Name;
			}
			if (o.Word != null)
			{
				s.userProfile.word = o.Word;
			}
			if (o.Rank > 0)
			{
				s.userGamedata.rank = o.Rank;
			}

			// --- deck: the one the account uses ---
			Dictionary<int, MasterCard> masterCards = M.GetMasterCardMap();
			UserCard[] cards = s.userCards ?? new UserCard[0];
			var owned = new HashSet<int>(cards.Select(c => c.cardId));
			List<int> deck = o.DeckCardIds.Where(id => owned.Contains(id) && masterCards.ContainsKey(id)).Distinct().Take(5).ToList();
			if (deck.Count < 5)
			{
				var used = new HashSet<int>(deck.Select(id => masterCards[id].characterId));
				foreach (UserCard uc in cards.Where(c => masterCards.ContainsKey(c.cardId)).OrderByDescending(c => CardPower(masterCards[c.cardId], c)))
				{
					if (deck.Count >= 5)
					{
						break;
					}
					int chara = masterCards[uc.cardId].characterId;
					if (!deck.Contains(uc.cardId) && !used.Contains(chara))
					{
						deck.Add(uc.cardId);
						used.Add(chara);
					}
				}
			}
			if (o.DeckCardIds.Count > 0 || s.userDecks == null || s.userDecks.All(d => d.member1 == 0))
			{
				var decks = (s.userDecks ?? new UserDeck[0]).ToList();
				UserDeck userDeck = decks.FirstOrDefault(d => d.deckId == s.userGamedata.deck);
				if (userDeck == null)
				{
					userDeck = new UserDeck { userId = s.userGamedata.userId, deckId = s.userGamedata.deck > 0 ? s.userGamedata.deck : 1, name = "1" };
					s.userGamedata.deck = userDeck.deckId;
					decks.Add(userDeck);
				}
				userDeck.leader = deck.ElementAtOrDefault(0);
				userDeck.subLeader = deck.ElementAtOrDefault(1);
				userDeck.member1 = deck.ElementAtOrDefault(0);
				userDeck.member2 = deck.ElementAtOrDefault(1);
				userDeck.member3 = deck.ElementAtOrDefault(2);
				userDeck.member4 = deck.ElementAtOrDefault(3);
				userDeck.member5 = deck.ElementAtOrDefault(4);
				s.userDecks = decks.ToArray();
			}

			// --- the three honors on the profile ---
			Dictionary<int, MasterHonor> honors = M.GetMasterHonorMap();
			List<int> shown = o.HonorIds.Where(honors.ContainsKey).Take(3).ToList();
			if (shown.Count == 0 && (s.userProfileHonors == null || s.userProfileHonors.Length == 0))
			{
				shown = honors.Values.OrderByDescending(h => RarityOrder(h.honorRarity)).ThenByDescending(h => h.seq).Take(3).Select(h => h.id).ToList();
			}
			if (shown.Count > 0)
			{
				s.userProfileHonors = shown.Select((id, i) => new UserProfileHonor
				{
					seq = i + 1,
					profileHonorType = "normal",
					honorId = id,
					honorLevel = MaxLevel(honors[id].levels?.Select(l => l.level)),
					bondsHonorViewType = "none"
				}).ToArray();
			}
		}

		/// <summary>The deck the account uses, leader first.</summary>
		public static List<int> CurrentDeck(SuiteUser s)
		{
			UserDeck d = s?.userDecks?.FirstOrDefault(x => x.deckId == (s.userGamedata?.deck ?? 1)) ?? s?.userDecks?.FirstOrDefault();
			return d == null ? new List<int>() : new List<int> { d.member1, d.member2, d.member3, d.member4, d.member5 }.Where(x => x != 0).ToList();
		}

		private static int CardPower(MasterCard mc, UserCard uc)
		{
			try
			{
				return CardUtility.GetTotalPower(mc, uc);
			}
			catch (Exception)
			{
				return mc.maxPower;
			}
		}

		private static int MaxLevel(IEnumerable<int> levels)
		{
			return levels == null || !levels.Any() ? 1 : levels.Max();
		}

		private static int RarityOrder(string rarity)
		{
			switch (rarity)
			{
			case "highest": return 4;
			case "high": return 3;
			case "middle": return 2;
			case "low": return 1;
			default: return 0;
			}
		}
	}
}
