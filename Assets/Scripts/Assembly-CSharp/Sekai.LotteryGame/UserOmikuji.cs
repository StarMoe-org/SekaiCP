using MessagePack;

namespace Sekai.LotteryGame
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserOmikuji
	{
		[global::MessagePack.KeyAttribute("omikujiGroupId")]
		public int omikujiGroupId;

		[global::MessagePack.KeyAttribute("omikujiId")]
		public int omikujiId;

		[global::MessagePack.KeyAttribute("drawCount")]
		public int drawCount;
	}
}
