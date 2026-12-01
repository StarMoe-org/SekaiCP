using System;
using MessagePack;

namespace Sekai.CustomProfile
{
	[global::System.SerializableAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class CardData
	{
		[global::MessagePack.KeyAttribute("objectData")]
		public ObjectData objectData;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("type")]
		public int type;

		[global::MessagePack.KeyAttribute("showMasterRank")]
		public bool showMasterRank;

		[global::MessagePack.KeyAttribute("useAfterSpecialTraining")]
		public bool useAfterSpecialTraining;

		[global::MessagePack.IgnoreMemberAttribute]
		public CardMemberType Type => (CardMemberType)type;

		public CardData()
		{
			objectData = new ObjectData();
			showMasterRank = false;
			useAfterSpecialTraining = false;
			id = 0;
			type = 0;
		}

		public CardData(CardMemberContentViewBase content)
		{
			objectData = new ObjectData(content);
			int cardId = content.CardId;
			CardMemberType cardType = content.CardType;
			id = cardId;
			type = (int)cardType;
			showMasterRank = content.ShowDetail;
			useAfterSpecialTraining = content.UseAfterSpecialTraining;
		}
	}
}
