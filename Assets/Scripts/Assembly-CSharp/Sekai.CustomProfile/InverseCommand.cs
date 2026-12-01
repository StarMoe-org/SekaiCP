using UnityEngine;

namespace Sekai.CustomProfile
{
	public class InverseCommand : EditCommandBase
	{
		private readonly IContentAccesable accesable;

		private readonly global::UnityEngine.Vector3 prevLocalScale = global::UnityEngine.Vector3.zero;

		private readonly global::UnityEngine.Vector3 newLocalScale = global::UnityEngine.Vector3.zero;

		public InverseCommand(IContentAccesable accesable)
		{
			this.accesable = accesable;
			global::UnityEngine.Vector3 localScale = accesable.RectTransform.localScale;
			accesable.RectTransform.localScale = new global::UnityEngine.Vector3
			{
				x = -localScale.x,
				y = localScale.y,
				z = localScale.z
			};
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
