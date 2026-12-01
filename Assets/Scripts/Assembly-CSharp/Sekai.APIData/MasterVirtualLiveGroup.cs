using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterVirtualLiveGroup : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("virtualLiveGroupType")]
		public string virtualLiveGroupType;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.VirtualLiveGroupType VirtualLiveGroupType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsSoloVirtualLive => VirtualLiveGroupType == global::Sekai.VirtualLiveGroupType.solo_virtual_live;

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			VirtualLiveGroupType = global::CP.TextUtility.StringToEnum(virtualLiveGroupType, global::Sekai.VirtualLiveGroupType.virtual_message);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
