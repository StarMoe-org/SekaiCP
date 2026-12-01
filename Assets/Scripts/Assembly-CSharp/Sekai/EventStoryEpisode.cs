using System.Collections.Generic;
using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class EventStoryEpisode : IMasterStoryEpisode, global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("eventStoryId")]
		public int eventStoryId;

		[global::MessagePack.KeyAttribute("gameCharacterId")]
		public int? gameCharacterId;

		[global::MessagePack.KeyAttribute("episodeNo")]
		public int episodeNo;

		[global::MessagePack.KeyAttribute("title")]
		public string title;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("scenarioId")]
		public string scenarioId;

		[global::MessagePack.KeyAttribute("releaseConditionId")]
		public int releaseConditionId;

		[global::MessagePack.KeyAttribute("episodeRewards")]
		public EpisodeReward[] episodeRewards;

		[global::MessagePack.IgnoreMemberAttribute]
		public int Id => id;

		[global::MessagePack.IgnoreMemberAttribute]
		public int EpisodeNo => episodeNo;

		[global::MessagePack.IgnoreMemberAttribute]
		public int ChapterNo => 0;

		[global::MessagePack.IgnoreMemberAttribute]
		public string Title => title;

		[global::MessagePack.IgnoreMemberAttribute]
		public string AssetbundleName => assetbundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public string ScenarioId => scenarioId;

		[global::MessagePack.IgnoreMemberAttribute]
		public int ReleaseConditionId => releaseConditionId;

		[global::MessagePack.IgnoreMemberAttribute]
		public int[] RewardResourceBoxIds
		{
			get
			{
				global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
				EpisodeReward[] array = episodeRewards;
				if (array.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						EpisodeReward episodeReward = array[(nint)num];
						if (TimeUtility.IsWithinCurrentTime(episodeReward.startAt, episodeReward.endAt))
						{
							list.Add(episodeReward.resourceBoxId);
						}
						if (num2 + 1 >= array.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
					return list.ToArray();
				}
				return list.ToArray();
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public StoryType StoryType
		{
			get
			{
				MasterEventStory masterEventStory = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStory(eventStoryId);
				MasterEvent masterEvent = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvent(masterEventStory.eventId);
				return (TimeUtility.GetCurrentTimestamp() >= masterEvent.closedAt) ? StoryType.archive_event_story : StoryType.event_story;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public long LimitedReleaseStartAt => 0L;

		[global::MessagePack.IgnoreMemberAttribute]
		public long LimitedReleaseEndAt => 0L;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsChapterEpisode => ((int?)gameCharacterId).HasValue;

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
