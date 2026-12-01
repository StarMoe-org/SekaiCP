using UnityEngine;

namespace Sekai.CustomProfile
{
	public class FullSizeCardContentView : CardMemberContentViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCardSmallStill view;

		protected override void OnRefresh(global::Sekai.UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail)
		{
			view.Setup(new global::Sekai.CardThumbnailViewDataBase(userCard, !useAfterSpecialTraining));
			view.SetActiveFrame(showDetail);
			view.SetActiveAttribute(showDetail);
			global::Sekai.MasterCard masterCard = global::Sekai.CardUtility.GetMasterCard(userCard);
			view.SetActiveRarity(showDetail, masterCard.RarityType, userCard.DoneSpecialTraining);
			view.SetActiveMasterLv(showDetail);
		}
	}
}
