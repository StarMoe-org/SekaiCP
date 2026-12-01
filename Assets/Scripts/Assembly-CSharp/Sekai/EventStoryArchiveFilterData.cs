using System;
using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public sealed class EventStoryArchiveFilterData
	{
		[global::MessagePack.KeyAttribute("storyType")]
		public int storyType;

		[global::MessagePack.KeyAttribute("storyReadStatus")]
		public int storyReadStatus;

		[global::MessagePack.KeyAttribute("virtualLiveJoinStatus")]
		public int virtualLiveJoinStatus;

		[global::MessagePack.KeyAttribute("checkedCharacterIds")]
		public int[] checkedCharacterIds;

		[global::MessagePack.KeyAttribute("sortOrderBy")]
		public SortOrderBy sortOrderBy = SortOrderBy.Desc;

		public static EventStoryArchiveFilterData LoadFromStorage()
		{
			EventStoryArchiveFilterData eventStoryArchiveFilterData = PersistentDataUtility.Load<EventStoryArchiveFilterData>();
			if (eventStoryArchiveFilterData == null)
			{
				eventStoryArchiveFilterData = new EventStoryArchiveFilterData();
			}
			if (eventStoryArchiveFilterData.checkedCharacterIds == null)
			{
				eventStoryArchiveFilterData.checkedCharacterIds = global::System.Array.Empty<int>();
			}
			return eventStoryArchiveFilterData;
		}

		public static void SaveToStorage(EventStoryArchiveFilterData data)
		{
			PersistentDataUtility.Save(data);
		}
	}
}
