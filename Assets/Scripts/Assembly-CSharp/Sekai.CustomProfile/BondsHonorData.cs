using System;
using MessagePack;

namespace Sekai.CustomProfile
{
	[global::System.SerializableAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class BondsHonorData
	{
		[global::MessagePack.KeyAttribute("objectData")]
		public ObjectData objectData;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("fullSize")]
		public bool fullSize;

		[global::MessagePack.KeyAttribute("wordId")]
		public int wordId;

		[global::MessagePack.KeyAttribute("inverse")]
		public bool inverse;

		[global::MessagePack.KeyAttribute("useUnitVirtualSinger")]
		public bool useUnitVirtualSinger;

		public BondsHonorData()
		{
			objectData = new ObjectData();
			id = 0;
			fullSize = false;
			wordId = 0;
			inverse = false;
			useUnitVirtualSinger = false;
		}

		public BondsHonorData(HonorContentView content)
		{
			objectData = new ObjectData(content);
			id = content.DataId;
			fullSize = content.FullSize;
			global::Sekai.UIPartsBondsHonorImage uIPartsBondsHonorImage = content.Honor as global::Sekai.UIPartsBondsHonorImage;
			wordId = uIPartsBondsHonorImage.WordId;
			global::Sekai.HonorViewType viewType = uIPartsBondsHonorImage.ViewType;
			inverse = (viewType == global::Sekai.HonorViewType.reverse) | (viewType == global::Sekai.HonorViewType.reverse_unit_virtual_singer);
			useUnitVirtualSinger = (uint)(viewType + -1) < 2u;
		}
	}
}
