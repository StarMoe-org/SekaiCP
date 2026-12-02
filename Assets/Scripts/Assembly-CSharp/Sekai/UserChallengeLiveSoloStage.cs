using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserChallengeLiveSoloStage : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("challengeLiveStageType")]
		public string challengeLiveStageType;

		[global::MessagePack.KeyAttribute("rank")]
		public int rank;

		[global::MessagePack.KeyAttribute("challengeLiveStageId")]
		public int challengeLiveStageId;

		[global::MessagePack.KeyAttribute("challengeLiveStageStatus")]
		public string challengeLiveStageStatus;

		[global::MessagePack.KeyAttribute("point")]
		public int point;

		[global::MessagePack.IgnoreMemberAttribute]
		public ChallengeLiveStageType ChallengeLiveStageType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public ChallengeLiveStageStatus ChallengeLiveStageStatus { get; private set; }

		public UserChallengeLiveSoloStage()
		{
		}

		public UserChallengeLiveSoloStage(int characterId)
		{
			this.characterId = characterId;
			challengeLiveStageType = ChallengeLiveStageType.normal.ToString();
			challengeLiveStageStatus = ChallengeLiveStageStatus.in_progress.ToString();
			point = 0;
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			// SekaiCP: newer server data (imported accounts) says "solo" for normal stages and "completed" for complete
			// ones; this client's enums lack both, so the fallbacks logged an error per stage and read cleared stages
			// as in progress.
			ChallengeLiveStageType = challengeLiveStageType == "solo" ? ChallengeLiveStageType.normal : global::CP.TextUtility.StringToEnum(challengeLiveStageType, ChallengeLiveStageType.normal);
			ChallengeLiveStageStatus = challengeLiveStageStatus == "completed" ? ChallengeLiveStageStatus.complete : global::CP.TextUtility.StringToEnum(challengeLiveStageStatus, ChallengeLiveStageStatus.in_progress);
		}
	}
}
