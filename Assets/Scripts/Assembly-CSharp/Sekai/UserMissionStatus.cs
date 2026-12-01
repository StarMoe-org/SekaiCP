using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMissionStatus
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("missionType")]
		public string missionType;

		[global::MessagePack.KeyAttribute("missionId")]
		public int missionId;

		[global::MessagePack.KeyAttribute("missionStatus")]
		public string missionStatus;

		[global::MessagePack.IgnoreMemberAttribute]
		public MissionType MissionType => global::CP.TextUtility.StringToEnum(missionType, MissionType.character_mission);

		[global::MessagePack.IgnoreMemberAttribute]
		public MissionStatus MissionStatus => global::CP.TextUtility.StringToEnum(missionStatus, MissionStatus.achieved);

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsAchieved => MissionStatus.Equals(MissionStatus.achieved);

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsReceived => MissionStatus.Equals(MissionStatus.received);
	}
}
