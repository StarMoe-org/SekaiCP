using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMultiIngameCutins
	{
		[global::MessagePack.KeyAttribute("user1Cutins")]
		public global::System.Collections.Generic.List<global::Sekai.MultiIngameCutin> user1Cutins;

		[global::MessagePack.KeyAttribute("user2Cutins")]
		public global::System.Collections.Generic.List<global::Sekai.MultiIngameCutin> user2Cutins;

		[global::MessagePack.KeyAttribute("user3Cutins")]
		public global::System.Collections.Generic.List<global::Sekai.MultiIngameCutin> user3Cutins;

		[global::MessagePack.KeyAttribute("user4Cutins")]
		public global::System.Collections.Generic.List<global::Sekai.MultiIngameCutin> user4Cutins;

		[global::MessagePack.KeyAttribute("user5Cutins")]
		public global::System.Collections.Generic.List<global::Sekai.MultiIngameCutin> user5Cutins;
	}
}
