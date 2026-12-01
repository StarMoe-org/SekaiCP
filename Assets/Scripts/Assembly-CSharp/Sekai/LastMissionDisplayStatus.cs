using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class LastMissionDisplayStatus
	{
		[global::MessagePack.KeyAttribute("DisplayStatus")]
		public global::System.Collections.Generic.Dictionary<int, int> DisplayStatus { get; set; } = new global::System.Collections.Generic.Dictionary<int, int>();
	}
}
