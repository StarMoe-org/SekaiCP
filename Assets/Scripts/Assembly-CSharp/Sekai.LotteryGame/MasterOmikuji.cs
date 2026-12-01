using CP.Extensions;
using MessagePack;

namespace Sekai.LotteryGame
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterOmikuji
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("omikujiGroupId")]
		public int omikujiGroupId;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit = string.Empty;

		[global::MessagePack.KeyAttribute("fortuneType")]
		public string fortuneType = string.Empty;

		[global::MessagePack.KeyAttribute("summary")]
		public string summary = string.Empty;

		[global::MessagePack.KeyAttribute("title1")]
		public string title1 = string.Empty;

		[global::MessagePack.KeyAttribute("description1")]
		public string description1 = string.Empty;

		[global::MessagePack.KeyAttribute("title2")]
		public string title2 = string.Empty;

		[global::MessagePack.KeyAttribute("description2")]
		public string description2 = string.Empty;

		[global::MessagePack.KeyAttribute("title3")]
		public string title3 = string.Empty;

		[global::MessagePack.KeyAttribute("description3")]
		public string description3 = string.Empty;

		[global::MessagePack.KeyAttribute("unitAssetbundleName")]
		public string unitAssetbundleName = string.Empty;

		[global::MessagePack.KeyAttribute("fortuneAssetbundleName")]
		public string fortuneAssetbundleName = string.Empty;

		[global::MessagePack.KeyAttribute("omikujiCoverAssetbundleName")]
		public string omikujiCoverAssetbundleName = string.Empty;

		[global::MessagePack.KeyAttribute("unitFilePath")]
		public string unitFilePath = string.Empty;

		[global::MessagePack.KeyAttribute("fortuneFilePath")]
		public string fortuneFilePath = string.Empty;

		[global::MessagePack.KeyAttribute("omikujiCoverFilePath")]
		public string omikujiCoverFilePath = string.Empty;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.UnitType UnitType => unit.TryGetEnum(global::Sekai.UnitType.none);

		[global::MessagePack.IgnoreMemberAttribute]
		public FortuneType FortuneType => fortuneType.TryGetEnum(FortuneType.fortune);
	}
}
