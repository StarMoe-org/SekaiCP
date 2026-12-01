using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterSkillPracticeTicket : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("exp")]
		public int exp;

		[global::MessagePack.KeyAttribute("flavorText")]
		public string flavorText;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.IgnoreMemberAttribute]
		public PracticeCostTargetType PracticeCostTargetType { get; private set; }

		public void SetPracticeCostTargetType()
		{
			PracticeCostTargetType = (PracticeCostTargetType)(((characterId != 0) ? 1 : 0) & 1);
		}

		public void OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			PracticeCostTargetType = (PracticeCostTargetType)(((characterId != 0) ? 1 : 0) & 1);
		}
	}
}
