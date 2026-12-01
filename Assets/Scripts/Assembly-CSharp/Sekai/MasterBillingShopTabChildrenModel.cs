using CP;

namespace Sekai
{
	public class MasterBillingShopTabChildrenModel
	{
		private readonly MasterBillingShopTabChildren _master;

		private MasterBillingShopItem[] shopItems;

		public int Id => _master.id;

		public int Seq => _master.seq;

		public int BillingShopTabParentId => _master.billingShopTabParentId;

		private string BillingShopItemType => _master.billingShopItemType;

		public string Name => _master.name;

		public BillingShopItemType ItemType { get; }

		public MasterBillingShopTabChildrenModel(MasterBillingShopTabChildren master)
		{
			if (master != null)
			{
				_master = master;
				ItemType = global::CP.TextUtility.StringToEnum(_master.billingShopItemType.ToLower(), Sekai.BillingShopItemType.jewel);
				shopItems = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBillingShopItemsByType(ItemType);
			}
		}

		public bool IsPublished(long currentTime, bool isLiveMissionInSession)
		{
			BillingShopItemType billingShopItemType = ItemType;
			int num = billingShopItemType switch
			{
				Sekai.BillingShopItemType.live_mission_pass => 1, 
				Sekai.BillingShopItemType.live_mission_pass_and_mysekai_mission_pass => 1, 
				_ => ((billingShopItemType == Sekai.BillingShopItemType.mysekai_mission_pass) ? 1 : 0) & 1, 
			};
			bool flag = shopItems?.Any((MasterBillingShopItem item) => item.IsWithinTime(currentTime)) ?? false;
			return (num == 0 || isLiveMissionInSession) && flag;
		}
	}
}
