using System;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterGachaBonusItemReceivableRewardGroup
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("groupId")]
		public int groupId;

		[global::MessagePack.KeyAttribute("gachaBonusBorderPoint")]
		public int gachaBonusBorderPoint;

		[global::MessagePack.KeyAttribute("gachaBonusRewardType")]
		public string gachaBonusRewardType;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

		[global::MessagePack.KeyAttribute("cardSupplyGroupId")]
		public int cardSupplyGroupId;

		[global::MessagePack.KeyAttribute("gachaBonusRewardItemGroupId")]
		public int gachaBonusRewardItemGroupId;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.GachaBonusRewardType GachaBonusRewardType
		{
			get
			{
				object obj = global::System.Enum.Parse(typeof(global::Sekai.GachaBonusRewardType), gachaBonusRewardType);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				return (global::Sekai.GachaBonusRewardType)obj;
			}
		}
	}
}
