namespace Sekai
{
	public static class MasterCharacterMissionV2ExExtensions
	{
		public static CharacterMissionType GetCharacterMissionExType(this MasterCharacterMissionV2Ex self)
		{
			return self.CharacterMissionExType;
		}

		public static CharacterMissionType GetCharacterMissionType(this MasterCharacterMissionV2Ex self)
		{
			return self.CharacterMissionType;
		}
	}
}
