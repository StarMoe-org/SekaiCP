using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCardSkillCost : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("materialId")]
		public int materialId;

		[global::MessagePack.KeyAttribute("exp")]
		public int exp;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType UnitType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public PracticeCostTargetType PracticeCostTargetType { get; private set; }

		public void ConvertUnitType()
		{
			unit = ((!string.IsNullOrEmpty(unit)) ? string.Intern(unit) : string.Empty);
			UnitType = unit.TryGetEnum<UnitType>();
		}

		public void SetPracticeCostTargetType()
		{
			if (string.IsNullOrEmpty(unit))
			{
				if (characterId == 0)
				{
					PracticeCostTargetType = PracticeCostTargetType.all;
				}
				else
				{
					PracticeCostTargetType = PracticeCostTargetType.character;
				}
			}
			else
			{
				PracticeCostTargetType = PracticeCostTargetType.unit;
			}
		}

		public void OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			ConvertUnitType();
			if (string.IsNullOrEmpty(unit))
			{
				if (characterId == 0)
				{
					PracticeCostTargetType = PracticeCostTargetType.all;
				}
				else
				{
					PracticeCostTargetType = PracticeCostTargetType.character;
				}
			}
			else
			{
				PracticeCostTargetType = PracticeCostTargetType.unit;
			}
		}
	}
}
