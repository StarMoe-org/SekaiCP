using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterBeginnerMission
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("beginnerMissionType")]
		public string beginnerMissionType;

		[global::MessagePack.KeyAttribute("requirement")]
		public int requirement;

		[global::MessagePack.KeyAttribute("sentence")]
		public string sentence;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("rewards")]
		public BeginnerMissionsReward[] rewards;

		[global::MessagePack.KeyAttribute("beginnerMissionCategory")]
		public string beginnerMissionCategory;

		[global::MessagePack.IgnoreMemberAttribute]
		public BeginnerMissionV1Type BeginnerMissionType => global::CP.TextUtility.StringToEnum(beginnerMissionType, BeginnerMissionV1Type.read_unit_story_theme_park);

		[global::MessagePack.IgnoreMemberAttribute]
		public BeginnerMissionCategory BeginnerMissionCategory => global::CP.TextUtility.StringToEnum(beginnerMissionCategory, BeginnerMissionCategory.normal);
	}
}
