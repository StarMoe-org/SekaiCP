using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UsedVirtualItemOrCheerMessage
	{
		[global::MessagePack.KeyAttribute("usedVirtualItemOrCheerMessageId")]
		public int usedVirtualItemOrCheerMessageId;

		[global::MessagePack.KeyAttribute("virtualLiveConsumedResourceType")]
		public string virtualLiveConsumedResourceType;

		[global::MessagePack.KeyAttribute("resourceCost")]
		public int resourceCost;

		[global::MessagePack.KeyAttribute("costResourceId")]
		public int? costResourceId;
	}
}
