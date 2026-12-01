using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterBillingShopItemExchangeCost : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("billingShopItemId")]
		public int billingShopItemId;

		[global::MessagePack.KeyAttribute("resourceId")]
		public int resourceId;

		[global::MessagePack.KeyAttribute("resourceType")]
		public string resourceType;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;

		[global::MessagePack.IgnoreMemberAttribute]
		public BillingShopItemExchangeCostResourceType CostResourceType { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			CostResourceType = resourceType.TryGetEnum<BillingShopItemExchangeCostResourceType>();
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
