using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugPostUserMissionAPIData
	{
		[global::MessagePack.KeyAttribute("exceptMissionId")]
		public int exceptMissionId;
	}
}
