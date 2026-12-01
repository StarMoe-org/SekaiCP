using UnityEngine;

namespace Sekai.CustomProfile
{
	public class MoveCommand : EditCommandBase
	{
		private readonly IContentAccesable accesable;

		private readonly global::UnityEngine.Vector2 prevLocalPosition = global::UnityEngine.Vector2.zero;

		private readonly global::UnityEngine.Vector2 newAnchoredPosition = global::UnityEngine.Vector2.zero;

		public MoveCommand(IContentAccesable accesable)
		{
			this.accesable = accesable;
			prevLocalPosition = accesable.CachedLocalPosition;
			newAnchoredPosition = accesable.RectTransform.anchoredPosition;
		}

		public override void Execute()
		{
			IContentAccesable contentAccesable = accesable;
			contentAccesable.CachedLocalPosition = contentAccesable.RectTransform.anchoredPosition;
		}

		public override void Undo()
		{
			accesable.CachedLocalPosition = prevLocalPosition;
			global::UnityEngine.RectTransform rectTransform = accesable.RectTransform;
			float x = prevLocalPosition.x;
			float y = prevLocalPosition.y;
			rectTransform.localPosition = new global::UnityEngine.Vector3
			{
				x = x,
				y = y
			};
		}

		public override void Redo()
		{
			accesable.CachedLocalPosition = newAnchoredPosition;
			accesable.RectTransform.anchoredPosition = newAnchoredPosition;
		}

		public override void Dispose()
		{
		}
	}
}
