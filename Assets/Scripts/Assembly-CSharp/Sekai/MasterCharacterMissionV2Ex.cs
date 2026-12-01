using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class MasterCharacterMissionV2Ex : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("characterMissionExType")]
		public string characterMissionExType;

		[global::MessagePack.KeyAttribute("characterMissionType")]
		public string characterMissionType;

		[global::MessagePack.KeyAttribute("resourceType")]
		public string resourceType;

		[global::MessagePack.IgnoreMemberAttribute]
		public CharacterMissionType CharacterMissionType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public CharacterMissionType CharacterMissionExType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			CharacterMissionExType = global::CP.TextUtility.StringToEnum(characterMissionExType, CharacterMissionType.play_live);
			CharacterMissionType = global::CP.TextUtility.StringToEnum(characterMissionType, CharacterMissionType.play_live);
		}
	}
}
