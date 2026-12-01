using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserChallengeLiveStartResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("userChallengeLiveId")]
		public string userChallengeLiveId;

		[global::MessagePack.KeyAttribute("skills")]
		public IngameLotterySkill[] skills;

		[global::MessagePack.KeyAttribute("comboCutins")]
		public IngameComboCutin[] comboCutins;
	}
}
