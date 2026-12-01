using MessagePack;

namespace Sekai.LotteryGame
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ResponseOmikuji
	{
		[global::MessagePack.KeyAttribute("omikujiId")]
		public int omikujiId;

		[global::MessagePack.KeyAttribute("obtainResources")]
		public global::Sekai.UserResource[] obtainResources;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;
	}
}
