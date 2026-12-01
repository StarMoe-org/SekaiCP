using MessagePack;

namespace Sekai.LotteryGame
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterOmikujiGroup
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("name")]
		public string name = string.Empty;

		[global::MessagePack.KeyAttribute("summary")]
		public string summary = string.Empty;

		[global::MessagePack.KeyAttribute("description")]
		public string description = string.Empty;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName = string.Empty;

		[global::MessagePack.KeyAttribute("appealAssetbundleName")]
		public string appealAssetbundleName = string.Empty;

		[global::MessagePack.KeyAttribute("soundAssetbundleName")]
		public string soundAssetbundleName = string.Empty;
	}
}
