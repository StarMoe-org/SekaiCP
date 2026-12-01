using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;

namespace Sekai
{
	public static class StoryViewUtility
	{
		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Func<global::Sekai.MasterEventCard, bool> _003C_003E9__1_0;

			public static global::System.Func<global::Sekai.MasterEventCard, global::Sekai.MasterCard> _003C_003E9__1_1;

			public static global::System.Func<global::Sekai.MasterCard, bool> _003C_003E9__1_2;

			public static global::System.Func<int, global::Sekai.MasterCard> _003C_003E9__3_0;

			public static global::System.Func<global::Sekai.MasterCard, int> _003C_003E9__5_0;

			public static global::System.Func<int, int> _003C_003E9__5_1;

			public static global::System.Func<global::Sekai.MasterCard, bool> _003C_003E9__8_0;

			public static global::System.Func<global::Sekai.MasterCard, int> _003C_003E9__8_1;

			public static global::System.Func<global::Sekai.MasterCard, int> _003C_003E9__8_2;

			public static global::System.Func<global::Sekai.MasterCard, int> _003C_003E9__8_3;

			public static global::System.Func<global::Sekai.MasterCard, int> _003C_003E9__8_4;

			public static global::System.Func<global::Sekai.EventStoryEpisode, bool> _003C_003E9__9_0;

			public static global::System.Func<global::Sekai.EventStoryEpisode, int> _003C_003E9__9_1;

			public static global::System.Func<global::Sekai.EventStoryEpisode, int?> _003C_003E9__9_2;

			public static global::System.Func<global::Sekai.EventStoryEpisode, int> _003C_003E9__12_0;

			public static global::System.Func<global::Sekai.EventStoryEpisode, bool> _003C_003E9__12_1;

			public static global::System.Func<global::Sekai.EventStoryEpisode, int> _003C_003E9__13_0;

			public static global::System.Func<global::Sekai.EventStoryEpisode, bool> _003C_003E9__13_1;

			public static global::System.Func<global::Sekai.MasterUnitStoryChapter, global::Sekai.MasterUnitStoryEpisode[]> _003C_003E9__16_0;

			public static global::System.Func<global::Sekai.MasterUnitStoryEpisode, bool> _003C_003E9__16_1;

			public static global::System.Func<global::Sekai.MasterEventStory, global::Sekai.EventStoryEpisode[]> _003C_003E9__17_0;

			public static global::System.Func<global::Sekai.MasterEventStory, global::Sekai.EventStoryEpisode[]> _003C_003E9__18_0;

			public static global::System.Func<global::Sekai.EventStoryEpisode, bool> _003C_003E9__18_1;

			public static global::System.Func<global::Sekai.MasterUnitStoryEpisode, bool> _003C_003E9__19_1;

			public static global::System.Func<global::Sekai.EventStoryEpisode, bool> _003C_003E9__20_0;

			internal bool _003CGetSideStoryList_003Eb__1_0(MasterEventCard x)
			{
				return x.isDisplayCardStory;
			}

			internal MasterCard _003CGetSideStoryList_003Eb__1_1(MasterEventCard x)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(x.cardId);
			}

			internal bool _003CGetSideStoryList_003Eb__1_2(MasterCard card)
			{
				return card != null;
			}

			internal MasterCard _003CGetSideStoryCardList_003Eb__3_0(int x)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(x);
			}

			internal int _003CGetPublishedADList_003Eb__5_0(MasterCard x)
			{
				return x.ReleaseAtTime.Year;
			}

			internal int _003CGetPublishedADList_003Eb__5_1(int x)
			{
				return x;
			}

			internal bool _003CGetViewDataListBySortData_003Eb__8_0(MasterCard x)
			{
				return x.HasUserCard();
			}

			internal int _003CGetViewDataListBySortData_003Eb__8_1(MasterCard x)
			{
				return x.seq;
			}

			internal int _003CGetViewDataListBySortData_003Eb__8_2(MasterCard x)
			{
				return x.seq;
			}

			internal int _003CGetViewDataListBySortData_003Eb__8_3(MasterCard x)
			{
				return CardUtility.GetRarityInfo(x).seq;
			}

			internal int _003CGetViewDataListBySortData_003Eb__8_4(MasterCard x)
			{
				return CardUtility.GetRarityInfo(x).seq;
			}

			internal bool _003CGetGroupViewDataList_003Eb__9_0(EventStoryEpisode x)
			{
				return x.IsChapterEpisode;
			}

			internal int _003CGetGroupViewDataList_003Eb__9_1(EventStoryEpisode x)
			{
				return x.episodeNo;
			}

			internal int? _003CGetGroupViewDataList_003Eb__9_2(EventStoryEpisode x)
			{
				return x.gameCharacterId;
			}

			internal int _003CCreateChapterOPCellViewData_003Eb__12_0(EventStoryEpisode x)
			{
				return x.episodeNo;
			}

			internal bool _003CCreateChapterOPCellViewData_003Eb__12_1(EventStoryEpisode x)
			{
				return x.IsChapterEpisode;
			}

			internal int _003CCreateChapterEDCellViewData_003Eb__13_0(EventStoryEpisode x)
			{
				return x.episodeNo;
			}

			internal bool _003CCreateChapterEDCellViewData_003Eb__13_1(EventStoryEpisode x)
			{
				return x.IsChapterEpisode;
			}

			internal MasterUnitStoryEpisode[] _003CGetCompleteUnitStoryCount_003Eb__16_0(MasterUnitStoryChapter x)
			{
				return x.episodes;
			}

			internal bool _003CGetCompleteUnitStoryCount_003Eb__16_1(MasterUnitStoryEpisode x)
			{
				UserEpisodeStatus unitEpisodeStatus = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnitEpisodeStatus(x.id);
				if (unitEpisodeStatus == null)
				{
					return false;
				}
				return unitEpisodeStatus.isNotSkipped;
			}

			internal EventStoryEpisode[] _003CGetStartedEventStoryCount_003Eb__17_0(MasterEventStory x)
			{
				return x.eventStoryEpisodes;
			}

			internal EventStoryEpisode[] _003CGetCompleteEventStoryCount_003Eb__18_0(MasterEventStory x)
			{
				return x.eventStoryEpisodes;
			}

			internal bool _003CGetCompleteEventStoryCount_003Eb__18_1(EventStoryEpisode x)
			{
				UserEventEpisodeStatus userEventEpisodeStatus = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserEventEpisodeStatus(x.id);
				if (userEventEpisodeStatus == null)
				{
					return false;
				}
				return userEventEpisodeStatus.isNotSkipped;
			}

			internal bool _003CIsUnitStoryComplete_003Eb__19_1(MasterUnitStoryEpisode x)
			{
				UserEpisodeStatus unitEpisodeStatus = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnitEpisodeStatus(x.id);
				if (unitEpisodeStatus == null)
				{
					return false;
				}
				return unitEpisodeStatus.isNotSkipped;
			}

			internal bool _003CIsEventStoryComplete_003Eb__20_0(EventStoryEpisode x)
			{
				UserEventEpisodeStatus userEventEpisodeStatus = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserEventEpisodeStatus(x.id);
				if (userEventEpisodeStatus == null)
				{
					return false;
				}
				return userEventEpisodeStatus.isNotSkipped;
			}
		}

		private static bool GetSideStoryCard(MasterCard masterCard)
		{
			if (masterCard != null)
			{
				if (!TimeUtility.IsPassedCurrentTime(masterCard.ReleaseAtTime))
				{
					return false;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(masterCard.id) == null)
				{
					if (masterCard.ArchiveDisplayType != ArchiveDisplayType.hide)
					{
						return true;
					}
					return false;
				}
				return true;
			}
			return false;
		}

		public static int[] GetPublishedADList(global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterCard> viewDataList)
		{
			return (from x in viewDataList.Select((MasterCard x) => x.ReleaseAtTime.Year).Distinct()
				orderby x descending
				select x).ToArray();
		}

		public static int GetUnitStoryCount()
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory>.Enumerator enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryMap().GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					MasterUnitStoryChapter[] chapters = enumerator.Current.Value.chapters;
					int num2 = chapters.Length;
					int num3 = 0;
					long num4 = 0L;
					while (num3 < num2)
					{
						int num5 = chapters[(nint)num4].episodes.Length;
						num4 = (uint)(num3 + 1);
						num3++;
						num += num5;
					}
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public static int GetCompleteUnitStoryCount()
		{
			using global::System.Collections.Generic.IEnumerator<global::Sekai.MasterUnitStoryEpisode[]> enumerator = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisodeAll()
				select x.episodes).GetEnumerator();
			int num = 0;
			num = 0;
			while (enumerator.MoveNext())
			{
				num = enumerator.Current.Count((MasterUnitStoryEpisode x) =>
				{
					UserEpisodeStatus unitEpisodeStatus = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnitEpisodeStatus(x.id);
					return unitEpisodeStatus != null && unitEpisodeStatus.isNotSkipped;
				}) + num;
			}
			return num;
		}

		public static int GetStartedEventStoryCount()
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.EventStoryEpisode[]> enumerator = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStories()
				select x.eventStoryEpisodes).GetEnumerator();
			int num = 0;
			try
			{
				while (true)
				{
					int num2 = 0;
					num2 = num;
					if (!enumerator.MoveNext())
					{
						break;
					}
					num2 = num;
					EventStoryEpisode[] current = enumerator.Current;
					num2 = num;
					MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
					num2 = num;
					EventStoryEpisode eventStoryEpisode = current.First();
					num2 = num;
					num2 = num;
					int eventStoryId = eventStoryEpisode.eventStoryId;
					num2 = num;
					MasterEventStory masterEventStory = instance.GetMasterEventStory(eventStoryId);
					num2 = num;
					int eventId = masterEventStory.eventId;
					num2 = num;
					MasterDataManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
					num2 = num;
					num2 = num;
					MasterEvent masterEvent = instance2.GetMasterEvent(eventId);
					num2 = num;
					long startAt = masterEvent.startAt;
					num2 = num;
					if (startAt <= TimeUtility.GetCurrentTimestamp())
					{
						num2 = num;
						num += current.Length;
					}
				}
				return num;
			}
			finally
			{
				enumerator?.Dispose();
			}
		}

		public static int GetCompleteEventStoryCount()
		{
			using global::System.Collections.Generic.IEnumerator<global::Sekai.EventStoryEpisode[]> enumerator = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStories()
				select x.eventStoryEpisodes).GetEnumerator();
			int num = 0;
			num = 0;
			while (enumerator.MoveNext())
			{
				num = enumerator.Current.Count((EventStoryEpisode x) =>
				{
					UserEventEpisodeStatus userEventEpisodeStatus = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserEventEpisodeStatus(x.id);
					return userEventEpisodeStatus != null && userEventEpisodeStatus.isNotSkipped;
				}) + num;
			}
			return num;
		}

		public static bool IsUnitStoryComplete(string unit, int storyId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStory(unit).chapters[0].episodes.Where((MasterUnitStoryEpisode x) => x.unitStoryEpisodeGroupId == storyId).All((MasterUnitStoryEpisode x) =>
			{
				UserEpisodeStatus unitEpisodeStatus = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnitEpisodeStatus(x.id);
				return unitEpisodeStatus != null && unitEpisodeStatus.isNotSkipped;
			});
		}

		public static bool IsEventStoryComplete(int eventId)
		{
			MasterEventStory masterEventStoryFromEventId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStoryFromEventId(eventId);
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStoryEpisodesByEventStoryId(masterEventStoryFromEventId.id).All((EventStoryEpisode x) =>
			{
				UserEventEpisodeStatus userEventEpisodeStatus = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserEventEpisodeStatus(x.id);
				return userEventEpisodeStatus != null && userEventEpisodeStatus.isNotSkipped;
			});
		}
	}
}
