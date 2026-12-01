using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MultiIngameCutin
	{
		[global::MessagePack.KeyAttribute("userId1")]
		public long userId1;

		[global::MessagePack.KeyAttribute("cardId1")]
		public int cardId1;

		[global::MessagePack.KeyAttribute("userId2")]
		public long userId2;

		[global::MessagePack.KeyAttribute("cardId2")]
		public int cardId2;

		[global::MessagePack.KeyAttribute("ingameCutinCharacterId")]
		public int ingameCutinCharacterId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;
	}
}
