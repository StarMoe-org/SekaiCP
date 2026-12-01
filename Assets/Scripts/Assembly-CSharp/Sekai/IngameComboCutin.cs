using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class IngameComboCutin
	{
		[global::MessagePack.KeyAttribute("cardId1")]
		public int cardId1;

		[global::MessagePack.KeyAttribute("cardId2")]
		public int cardId2;

		[global::MessagePack.KeyAttribute("ingameCutinCharacterId")]
		public int ingameCutinCharacterId;
	}
}
