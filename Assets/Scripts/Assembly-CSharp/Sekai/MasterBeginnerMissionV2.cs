using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterBeginnerMissionV2
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("sentence")]
		public string sentence;

		[global::MessagePack.KeyAttribute("beginnerMissionV2Type")]
		public string beginnerMissionV2Type;

		[global::MessagePack.KeyAttribute("conditionValue")]
		public int conditionValue;

		[global::MessagePack.KeyAttribute("beginnerMissionV2Category")]
		public string beginnerMissionV2Category;

		[global::MessagePack.KeyAttribute("requirement")]
		public int requirement;

		[global::MessagePack.KeyAttribute("rewards")]
		public BeginnerMissionsReward[] rewards;

		[global::MessagePack.IgnoreMemberAttribute]
		public BeginnerMissionV2Type BeginnerMissionV2Type => global::CP.TextUtility.StringToEnum(beginnerMissionV2Type, BeginnerMissionV2Type.any_live_clear);

		[global::MessagePack.IgnoreMemberAttribute]
		public BeginnerMissionV2Category BeginnerMissionV2Category => global::CP.TextUtility.StringToEnum(beginnerMissionV2Category, BeginnerMissionV2Category.normal);
	}
}
