using CP;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserShopItemData : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("billingShopItemId")]
		public int billingShopItemId;

		[global::MessagePack.KeyAttribute("count")]
		public int count;

		[global::MessagePack.KeyAttribute("totalCount")]
		public int totalCount;

		[global::MessagePack.KeyAttribute("status")]
		public string status;

		[global::MessagePack.IgnoreMemberAttribute]
		public BillingProductStatusEnum ProductStatus { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public BillingShopItemType ShopItemType { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public int ProductPrimaryKey { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public int Seq { get; set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			ProductStatus = status.TryGetEnum<BillingProductStatusEnum>();
			MasterBillingShopItem masterBillingShopItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBillingShopItem(billingShopItemId);
			ShopItemType = masterBillingShopItem.Type;
			Seq = masterBillingShopItem.seq;
			if (masterBillingShopItem.billingProductGroupId != 0)
			{
				ProductPrimaryKey = GetBillingProduct(masterBillingShopItem)?.id ?? 0;
			}
		}

		private MasterBiilingProduct GetBillingProduct(MasterBillingShopItem masterBillingShopItem)
		{
			MasterBiilingProduct masterBillingProduct = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBillingProduct(masterBillingShopItem.billingProductGroupId, BillingPlatformType.Android);
			if (masterBillingProduct != null)
			{
				return masterBillingProduct;
			}
			return GetZenpayBillingProduct(masterBillingShopItem.billingProductGroupId);
		}

		private MasterBiilingProduct GetZenpayBillingProduct(int billingProductGroupId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBillingProduct(billingProductGroupId, BillingPlatformType.zenpay);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
