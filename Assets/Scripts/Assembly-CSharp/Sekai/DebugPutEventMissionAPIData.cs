using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugPutEventMissionAPIData
	{
		[global::MessagePack.KeyAttribute("eventMissionId")]
		public int? eventMissionId;

		[global::MessagePack.KeyAttribute("operateType")]
		public string operateType;

		[global::MessagePack.KeyAttribute("addProgress")]
		public int? addProgress;
	}
}
