using System;
using System.Linq;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterEventStory : IMasterStory, global::System.IEquatable<global::Sekai.IMasterStory>
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("eventId")]
		public int eventId;

		[global::MessagePack.KeyAttribute("outline")]
		public string outline;

		[global::MessagePack.KeyAttribute("bannerGameCharacterUnitId")]
		public int? bannerGameCharacterUnitId;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("eventStoryEpisodes")]
		public EventStoryEpisode[] eventStoryEpisodes;

		[global::MessagePack.IgnoreMemberAttribute]
		public int Id => id;

		[global::MessagePack.IgnoreMemberAttribute]
		public string Title => outline;

		[global::MessagePack.IgnoreMemberAttribute]
		public string AssetbundleName => assetbundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public StoryType StoryType => StoryType.event_story;

		public EventStoryEpisode GetEpisode(int episodeId)
		{
			return eventStoryEpisodes.Where((EventStoryEpisode x) => x.id == episodeId).FirstOrDefault();
		}

		public EventStoryEpisode GetEpisodeFromEpisodeNo(int episodeNo)
		{
			return eventStoryEpisodes.FirstOrDefault((EventStoryEpisode x) => x.episodeNo == episodeNo);
		}

		bool global::System.IEquatable<global::Sekai.IMasterStory>.Equals(IMasterStory other)
		{
			if (other != null)
			{
				if (!(GetType() == other.GetType()))
				{
					return false;
				}
				return id == other.Id;
			}
			return false;
		}
	}
}
