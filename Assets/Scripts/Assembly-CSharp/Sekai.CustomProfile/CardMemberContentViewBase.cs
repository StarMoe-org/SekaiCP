using Beebyte.Obfuscator;
using UnityEngine;

namespace Sekai.CustomProfile
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.CanvasGroup))]
	public abstract class CardMemberContentViewBase : ProfileContentViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		public override ContentType Type => ContentType.CardMember;

		public override float Alpha
		{
			get
			{
				return canvasGroup.alpha;
			}
			set
			{
				canvasGroup.alpha = value;
			}
		}

		public override bool Editable
		{
			get
			{
				return canvasGroup.blocksRaycasts;
			}
			set
			{
				canvasGroup.blocksRaycasts = value;
			}
		}

		public int CardId { get; private set; }

		public CardMemberType CardType { get; private set; }

		public bool ShowDetail { get; private set; }

		public bool UseAfterSpecialTraining { get; private set; }

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(global::Sekai.UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail)
		{
			int cardId = userCard.cardId;
			UseAfterSpecialTraining = useAfterSpecialTraining;
			ShowDetail = showDetail;
			CardId = cardId;
			CardType = type;
			OnRefresh(userCard, type, useAfterSpecialTraining, showDetail);
		}

		protected abstract void OnRefresh(global::Sekai.UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail);
	}
}
