using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PreliminaryTournamentMusic
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("preliminaryTournamentId")]
		public int preliminaryTournamentId;

		[global::MessagePack.KeyAttribute("musicDifficultyId")]
		public int musicDifficultyId;
	}
}
