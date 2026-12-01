using System.Collections.Generic;
using MessagePack;
using Sekai.UI;

namespace Sekai.MusicShop
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class FilteredData
	{
		[global::MessagePack.KeyAttribute("MusicTag")]
		public global::Sekai.MusicTag MusicTag;

		[global::MessagePack.KeyAttribute("FreeWord")]
		public string FreeWord;

		[global::MessagePack.KeyAttribute("MusicVideoFilterKey")]
		public global::Sekai.MusicVideoFilterKey MusicVideoFilterKey;

		[global::MessagePack.KeyAttribute("PublishedData")]
		public global::Sekai.PublishedFilteredData PublishedData = new global::Sekai.PublishedFilteredData();

		[global::MessagePack.KeyAttribute("VocalTypeData")]
		public VocalTypeFilteredData VocalTypeData = new VocalTypeFilteredData();

		[global::MessagePack.IgnoreMemberAttribute]
		public bool FilteredMusic
		{
			get
			{
				if (MusicVideoFilterKey == global::Sekai.MusicVideoFilterKey.None)
				{
					if (PublishedData.Type != global::Sekai.PublishedFilteredData.FilteredType.All)
					{
						return true;
					}
					VocalTypeFilteredData vocalTypeData = VocalTypeData;
					if (!vocalTypeData.IsAllVirtualSingerGameCharacter)
					{
						return true;
					}
					if (!vocalTypeData.VirtualSingerOutSide)
					{
						return true;
					}
					if (!VocalTypeData.IsAllVirtualSingerGameCharacter)
					{
						return true;
					}
					return !VocalTypeData.IsAllSekaiCharacter;
				}
				return true;
			}
		}

		public void SetData<T>(global::System.Collections.Generic.IReadOnlyList<T> viewDataList) where T : global::Sekai.UI.IMusicShopCellData
		{
		}

		public void Setup()
		{
			VocalTypeData.Setup();
		}
	}
}
