using UnityEngine;

namespace Sekai.CustomProfile
{
	public class CreateCommand : EditCommandBase
	{
		private readonly IContentAccesable accesable;

		private readonly int layer;

		public CreateCommand(IContentAccesable accesable, int layer)
		{
			this.accesable = accesable;
			this.layer = layer;
		}

		public override void Execute()
		{
			accesable.Layer = layer;
			if (!accesable.RectTransform.gameObject.activeSelf)
			{
				accesable.RectTransform.gameObject.SetActive(value: true);
			}
			IContentAccesable contentAccesable = accesable;
			global::UnityEngine.Vector3 localPosition = contentAccesable.RectTransform.localPosition;
			contentAccesable.CachedLocalPosition = new global::UnityEngine.Vector2
			{
				x = localPosition.x,
				y = localPosition.y
			};
			IContentAccesable contentAccesable2 = accesable;
			contentAccesable2.CachedLocalScale = contentAccesable2.RectTransform.localScale;
			IContentAccesable contentAccesable3 = accesable;
			contentAccesable3.CachedRotation = contentAccesable3.RectTransform.rotation;
		}

		public override void Undo()
		{
			accesable.RectTransform.gameObject.SetActive(value: false);
		}

		public override void Redo()
		{
			accesable.RectTransform.gameObject.SetActive(value: true);
		}

		public override void Dispose()
		{
			if (!(accesable.RectTransform == null) && !(accesable.RectTransform.gameObject == null))
			{
				global::UnityEngine.Object.Destroy(accesable.RectTransform.gameObject);
			}
		}
	}
}
