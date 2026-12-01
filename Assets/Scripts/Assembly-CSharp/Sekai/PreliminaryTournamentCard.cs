using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PreliminaryTournamentCard
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("preliminaryTournamentId")]
		public int preliminarTournamentId;

		[global::MessagePack.KeyAttribute("cardId")]
		public int cardId;
	}
}
