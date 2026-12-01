using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterVirtualShopItem : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("virtualShopId")]
		public int virtualShopId;

		[global::MessagePack.KeyAttribute("virtualShopItemType")]
		public string virtualShopItemType;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

		[global::MessagePack.KeyAttribute("costVirtualCoin")]
		public int? costVirtualCoin;

		[global::MessagePack.KeyAttribute("costPaidJewel")]
		public int? costPaidJewel;

		[global::MessagePack.KeyAttribute("costJewel")]
		public int? costJewel;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long? endAt;

		[global::MessagePack.KeyAttribute("limitValue")]
		public int? limitValue;

		[global::MessagePack.KeyAttribute("virtualShopItemFirstPurchaseBonusId")]
		public int virtualShopItemFirstPurchaseBonusId;

		[global::MessagePack.KeyAttribute("bonusResourceBoxId")]
		public int bonusResourceBoxId;

		[global::MessagePack.IgnoreMemberAttribute]
		public VirtualShopItemType VirtualShopItemType { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			VirtualShopItemType = global::CP.TextUtility.StringToEnum(virtualShopItemType, VirtualShopItemType.skin);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
