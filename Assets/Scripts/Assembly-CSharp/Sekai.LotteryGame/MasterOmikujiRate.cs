using MessagePack;

namespace Sekai.LotteryGame
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterOmikujiRate
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("omikujiGroupId")]
		public int omikujiGroupId;

		[global::MessagePack.KeyAttribute("fortuneType")]
		public string fortuneType = string.Empty;

		[global::MessagePack.KeyAttribute("rate")]
		public float rate;
	}
}
