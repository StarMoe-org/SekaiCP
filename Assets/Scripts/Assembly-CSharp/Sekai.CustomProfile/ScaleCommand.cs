using UnityEngine;

namespace Sekai.CustomProfile
{
	public class ScaleCommand : EditCommandBase
	{
		private readonly IContentAccesable accesable;

		private readonly global::UnityEngine.Vector3 prevLocalScale = global::UnityEngine.Vector3.zero;

		private readonly global::UnityEngine.Vector3 newLocalScale = global::UnityEngine.Vector3.zero;

		public ScaleCommand(IContentAccesable accesable)
		{
			this.accesable = accesable;
			prevLocalScale = accesable.CachedLocalScale;
			newLocalScale = accesable.RectTransform.localScale;
		}

		public override void Execute()
		{
			IContentAccesable contentAccesable = accesable;
			contentAccesable.CachedLocalScale = contentAccesable.RectTransform.localScale;
		}

		public override void Undo()
		{
			accesable.RectTransform.localScale = prevLocalScale;
			accesable.CachedLocalScale = prevLocalScale;
		}

		public override void Redo()
		{
			accesable.RectTransform.localScale = newLocalScale;
			accesable.CachedLocalScale = newLocalScale;
		}

		public override void Dispose()
		{
		}
	}
}
