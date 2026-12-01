using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class CharacterMissionTypeOrder
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("characterMissionType")]
		public string characterMissionType;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;
	}
}
