using UnityEngine;

namespace Sekai.CustomProfile
{
	public class ClipSizeCardContentView : CardMemberContentViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.DeckCardView view;

		protected override void OnRefresh(global::Sekai.UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail)
		{
			global::Sekai.DeckCardView deckCardView = view;
			deckCardView.IgnoreUserCardOnInitializeImage = true;
			deckCardView.Setup(new global::Sekai.CardDeckCutOutViewDataBase(userCard, useAfterSpecialTraining));
			view.SetActiveLv(showDetail);
			view.SetActiveFrame(showDetail);
			view.SetActiveAttribute(showDetail);
			view.SetActiveRarity(showDetail);
			view.SetActiveMasterLv(showDetail);
		}
	}
}
