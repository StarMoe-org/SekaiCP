using System;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class CollectionGachaSortFilterSettingData
	{
		[global::MessagePack.KeyAttribute("sortOrderBy")]
		public SortOrderBy SortOrderBy { get; set; } = SortOrderBy.Desc;

		[global::MessagePack.KeyAttribute("PublishedFilteredType")]
		public PublishedFilteredData.FilteredType PublishedFilteredType { get; set; }

		[global::MessagePack.KeyAttribute("PublishedAd")]
		public int PublishedAd { get; set; }

		[global::MessagePack.KeyAttribute("UnCheckedCharacterIds")]
		public int[] UnCheckedCharacterIds { get; set; } = global::System.Array.Empty<int>();
	}
}
