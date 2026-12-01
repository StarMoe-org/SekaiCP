using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class EventExchange
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("eventExchangeSummaryId")]
		public int eventExchangeSummaryId;

		[global::MessagePack.KeyAttribute("gameCharacterId")]
		public int? gameCharacterId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

		[global::MessagePack.KeyAttribute("exchangeLimit")]
		public int exchangeLimit;

		[global::MessagePack.KeyAttribute("eventExchangeCost")]
		public EventExchangeCost eventExchangeCost;
	}
}
