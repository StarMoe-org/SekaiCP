using UnityEngine;

namespace Sekai.CustomProfile
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.CanvasGroup))]
	public abstract class GeneralContentViewBase : ProfileContentViewBase
	{
		public const int TwitterPlayerInfoResourceId = 1;

		public const int CommentPlayerInfoResourceId = 4;

		public const int MultiLiveStatusPlayerInfoResourceId = 9;

		public const int CharacterRankPlayerInfoResourceId = 11;

		public const int UserNamePlayerInfoResourceId = 13;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		public override ContentType Type => ContentType.General;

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

		public override bool Scalable => false;

		public virtual bool Interactable
		{
			get
			{
				return canvasGroup.interactable;
			}
			set
			{
				canvasGroup.interactable = value;
			}
		}

		public int PlayerInfoResourceId { get; set; }

		public abstract void Setup(global::Sekai.GetUserProfileResponse source);

		public abstract void Setup(global::Sekai.GetAnotherProfileResponse source);

		public abstract void Release();
	}
}
