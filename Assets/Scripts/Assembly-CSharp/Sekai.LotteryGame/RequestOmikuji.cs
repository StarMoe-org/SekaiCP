using MessagePack;

namespace Sekai.LotteryGame
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class RequestOmikuji
	{
		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("omikujiCostId")]
		public int omikujiCostId;
	}
}
