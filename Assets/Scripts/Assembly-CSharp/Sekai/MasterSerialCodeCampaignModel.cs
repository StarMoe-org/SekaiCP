using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;

namespace Sekai
{
	public class MasterSerialCodeCampaignModel
	{
		private readonly global::Sekai.ApiData.MasterSerialCodeCampaign _master;

		public int Id => _master.id;

		public SerialCodeCampaignType CampaignType { get; }

		public int ExternalId => _master.externalId;

		public int UseCountLimit => _master.useCountLimit;

		public long StartAt => _master.startAt;

		public long ClosedAt => _master.closedAt;

		public long DistributionEndAt => _master.distributionEndAt;

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterSerialCodeCampaignRewardModel> Rewards { get; }

		public string AssetBundleName { get; }

		public MasterSerialCodeCampaignModel(global::Sekai.ApiData.MasterSerialCodeCampaign master)
		{
			if (master != null)
			{
				_master = master;
				SerialCodeCampaignType serialCodeCampaignType = global::CP.TextUtility.StringToEnum(_master.serialCodeCampaignType, SerialCodeCampaignType.stamp_rally);
				global::Sekai.ApiData.MasterSerialCodeCampaign master2 = _master;
				CampaignType = serialCodeCampaignType;
				Rewards = (from masterReward in master2.serialCodeCampaignRewards
					select new MasterSerialCodeCampaignRewardModel(masterReward) into reward
					orderby reward._master.requirement, reward._master.seq
					select reward).ToArray();
				AssetBundleName = AssetBundleNames.GetSerialCodeCampaignAssetBundleName(CampaignType, _master.id);
			}
			else
			{
				global::CP.LogUtility.LogError("MasterSerialCodeCampaignがnullです");
			}
		}
	}
}
