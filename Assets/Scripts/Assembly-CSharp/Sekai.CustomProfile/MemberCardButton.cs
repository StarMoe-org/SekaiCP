using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class MemberCardButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCardThumbnail thumbnail;

		private global::Sekai.UserCard cardData;

		private bool afterSpecialTraining;

		public global::System.Action<global::Sekai.UserCard, bool> onSelected;

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(global::Sekai.UserCard card, bool afterSpecialTraining, bool enable)
		{
			cardData = card;
			global::Sekai.UI.CustomButton customButton = button;
			this.afterSpecialTraining = afterSpecialTraining;
			customButton.enabled = enable;
			thumbnail.Setup(new global::Sekai.CardThumbnailViewDataBase(cardData), afterSpecialTraining, null);
			thumbnail.SetActiveAttribute(active: false);
			thumbnail.SetActiveRarity(active: false);
			thumbnail.SetActiveLvParam(active: false);
			thumbnail.SetActiveMasterLv(active: false);
		}

		private void Awake()
		{
			button.onClick.AddListener(() =>
			{
				global::CP.SystemUtility.SafeCallback(onSelected, cardData, afterSpecialTraining);
			});
		}
	}
}
