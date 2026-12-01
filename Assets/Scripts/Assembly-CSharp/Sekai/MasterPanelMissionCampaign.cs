using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterPanelMissionCampaign : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("bgmAssetbundleName")]
		public string bgmAssetbundleName;

		[global::MessagePack.KeyAttribute("selectableLimit")]
		public int selectableLimit;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("progressEndAt")]
		public long progressEndAt;

		[global::MessagePack.KeyAttribute("closedAt")]
		public long closedAt;

		[global::MessagePack.KeyAttribute("panelMissionSheetGroups")]
		public MasterPanelMissionSheetGroup[] panelMissionSheetGroups;

		[global::MessagePack.KeyAttribute("informationId")]
		public int informationId;

		[global::MessagePack.KeyAttribute("panelMissionSelectionType")]
		public string panelMissionSelectionType;

		[global::MessagePack.IgnoreMemberAttribute]
		public PanelMissionSelectionType PanelMissionSelectionType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			PanelMissionSelectionType = global::CP.TextUtility.StringToEnum(panelMissionSelectionType, PanelMissionSelectionType.manual);
		}
	}
}
