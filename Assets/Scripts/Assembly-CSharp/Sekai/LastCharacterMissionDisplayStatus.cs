using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class LastCharacterMissionDisplayStatus
	{
		[global::MessagePack.KeyAttribute("LastCharacterMissionDisplayStatusByCharacter")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.LastMissionDisplayStatus> LastCharacterMissionDisplayStatusByCharacter { get; set; } = new global::System.Collections.Generic.Dictionary<int, global::Sekai.LastMissionDisplayStatus>();
	}
}
