using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class CustomProfileSelectCardTypeDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle onToggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle offToggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton clipSizeButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton fullSizeButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.DeckCardView clipSizeCardView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCardSmallStill fullSizeCardView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject fullSizeCardSelectedObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject clipSizeCardSelectedObj;

		private CardMemberType selectedType;

		private global::Sekai.UserCard userCard;

		public global::System.Action<global::Sekai.CustomProfile.CardMemberType, bool> OnSelected { get; set; }

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(int cardId, bool useAfterSpecialTrainig)
		{
			userCard = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(cardId);
			fullSizeCardView.Setup(new global::Sekai.CardViewDataBase(userCard, !useAfterSpecialTrainig), !useAfterSpecialTrainig);
			global::Sekai.DeckCardView deckCardView = clipSizeCardView;
			deckCardView.IgnoreUserCardOnInitializeImage = true;
			deckCardView.Setup(new global::Sekai.CardDeckCutOutViewDataBase(userCard, useAfterSpecialTrainig));
			onToggle.isOn = false;
			offToggle.isOn = true;
			OnChangeSelectType(CardMemberType.FullSizeCard);
		}

		protected override void OnClickOK()
		{
			base.OnClickOK();
			global::Sekai.UI.CustomToggle customToggle = onToggle;
			global::CP.SystemUtility.SafeCallback(param1: selectedType, action: OnSelected, param2: customToggle.isOn);
		}

		protected override void OnClickCancel()
		{
			base.OnClickCancel();
			global::CP.SystemUtility.SafeCallback(action: OnSelected, param2: onToggle.isOn, param1: CardMemberType.Invalid);
		}

		protected override void Awake()
		{
			base.Awake();
			fullSizeButton.onClick.AddListener(() =>
			{
				OnChangeSelectType(CardMemberType.FullSizeCard);
			});
			clipSizeButton.onClick.AddListener(() =>
			{
				OnChangeSelectType(CardMemberType.ClipSizeCard);
			});
			onToggle.onValueChanged.AddListener((bool _val) =>
			{
				OnToggleValueChanged(onToggle, _val);
				if (_val)
				{
					clipSizeCardView.SetActiveSelectFrame(active: true);
					clipSizeCardView.SetActiveAttribute(active: true);
					clipSizeCardView.SetActiveRarity(active: true);
					clipSizeCardView.SetActiveLv(active: true);
					clipSizeCardView.SetActiveMasterLv(active: true);
					fullSizeCardView.SetActiveFrame(active: true);
					fullSizeCardView.SetActiveAttribute(active: true);
					fullSizeCardView.SetActiveMasterLv(active: true);
					global::Sekai.MasterCard masterCard = global::Sekai.CardUtility.GetMasterCard(this.userCard);
					global::Sekai.UserCard userCard = this.userCard;
					fullSizeCardView.SetActiveRarity(active: true, masterCard.RarityType, userCard.DoneSpecialTraining);
				}
			});
			offToggle.onValueChanged.AddListener((bool _val) =>
			{
				OnToggleValueChanged(offToggle, _val);
				if (_val)
				{
					clipSizeCardView.SetActiveSelectFrame(active: false);
					clipSizeCardView.SetActiveAttribute(active: false);
					clipSizeCardView.SetActiveRarity(active: false);
					clipSizeCardView.SetActiveMasterLv(active: false);
					clipSizeCardView.SetActiveLv(active: false);
					fullSizeCardView.SetActiveFrame(active: false);
					fullSizeCardView.SetActiveAttribute(active: false);
					fullSizeCardView.SetActiveMasterLv(active: false);
					global::Sekai.MasterCard masterCard = global::Sekai.CardUtility.GetMasterCard(this.userCard);
					global::Sekai.UserCard userCard = this.userCard;
					fullSizeCardView.SetActiveRarity(active: false, masterCard.RarityType, userCard.DoneSpecialTraining);
				}
			});
			clipSizeCardView.SetActiveFrameMask(active: true);
		}

		private void OnChangeSelectType(CardMemberType type)
		{
			fullSizeCardSelectedObj.SetActive(type == CardMemberType.FullSizeCard);
			clipSizeCardSelectedObj.SetActive(type == CardMemberType.ClipSizeCard);
			fullSizeButton.enabled = type != CardMemberType.FullSizeCard;
			clipSizeButton.enabled = type != CardMemberType.ClipSizeCard;
			positiveButton.enabled = type != CardMemberType.Invalid;
			selectedType = type;
		}

		private void OnToggleValueChanged(global::Sekai.UI.CustomToggle toggle, bool value)
		{
			toggle.enabled = !value;
			global::Sekai.UI.CustomToggle customToggle;
			if (toggle == onToggle)
			{
				offToggle.isOn = !value;
				customToggle = offToggle;
			}
			else
			{
				if (!(toggle == offToggle))
				{
					return;
				}
				onToggle.isOn = !value;
				customToggle = onToggle;
			}
			customToggle.enabled = value;
		}
	}
}
