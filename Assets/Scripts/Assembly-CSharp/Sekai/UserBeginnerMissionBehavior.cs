using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBeginnerMissionBehavior
	{
		[global::MessagePack.KeyAttribute("userBeginnerMissionBehaviorType")]
		public string userBeginnerMissionBehaviorType;

		[global::MessagePack.IgnoreMemberAttribute]
		public BeginnerMissionBehaviorType BeginnerMissionBehaviorType => global::CP.TextUtility.StringToEnum(userBeginnerMissionBehaviorType, BeginnerMissionBehaviorType.beginner_mission_and_normal_mission);
	}
}
