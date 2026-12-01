using System;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class LeaderCardContentView : GeneralContentViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCardSmallStill cardSmallStill;

		public override void Setup(global::Sekai.GetUserProfileResponse source)
		{
			if (source.userProfile == null)
			{
				return;
			}
			int currentDeckId = source.user.userGamedata.deck;
			global::Sekai.UserDeck[] userDecks = source.userDecks;
			if (userDecks == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Sekai.UserDeck userDeck = userDecks.FirstOrDefault((global::Sekai.UserDeck x) => x.deckId == currentDeckId);
			if (userDeck == null)
			{
				userDeck = source.userDecks[0];
				if (userDeck == null)
				{
					return;
				}
			}
			int leaderId = userDeck.leader;
			global::Sekai.UserCard userCard = source.userCards.FirstOrDefault((global::Sekai.UserCard x) => x.cardId == leaderId);
			cardSmallStill.Setup(userCard, global::Sekai.CardUtility.IsDefaultImage(userCard.defaultImage));
		}

		public override void Setup(global::Sekai.GetAnotherProfileResponse source)
		{
			if (source.userProfile == null)
			{
				return;
			}
			global::Sekai.UserDeck userDeck = source.userDeck;
			if (userDeck != null)
			{
				int leaderId = userDeck.leader;
				global::Sekai.AnotherUserCard anotherUserCard = source.userCards.FirstOrDefault((global::Sekai.AnotherUserCard x) => x.cardId == leaderId);
				cardSmallStill.Setup(anotherUserCard, global::Sekai.CardUtility.IsDefaultImage(anotherUserCard.defaultImage));
			}
		}

		public override void Release()
		{
			cardSmallStill.Unload();
		}
	}
}
