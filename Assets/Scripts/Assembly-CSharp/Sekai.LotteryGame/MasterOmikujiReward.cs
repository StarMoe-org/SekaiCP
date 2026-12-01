using CP.Extensions;
using MessagePack;
using Sekai.Constants;

namespace Sekai.LotteryGame
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterOmikujiReward
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("omikujiGroupId")]
		public int omikujiGroupId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("resourceType")]
		public string resourceType = string.Empty;

		[global::MessagePack.KeyAttribute("resourceId")]
		public int resourceId;

		[global::MessagePack.KeyAttribute("resourceLevel")]
		public int resourceLevel;

		[global::MessagePack.KeyAttribute("resourceQuantity")]
		public int resourceQuantity;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.Constants.ResourceType ResourceType => resourceType.TryGetEnum<global::Sekai.Constants.ResourceType>();
	}
}
