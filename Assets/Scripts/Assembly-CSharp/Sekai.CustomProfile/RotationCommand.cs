using UnityEngine;

namespace Sekai.CustomProfile
{
	public class RotationCommand : EditCommandBase
	{
		private readonly IContentAccesable accesable;

		private readonly global::UnityEngine.Quaternion prevRotation = global::UnityEngine.Quaternion.identity;

		private readonly global::UnityEngine.Quaternion newRotation = global::UnityEngine.Quaternion.identity;

		public RotationCommand(IContentAccesable accesable)
		{
			this.accesable = accesable;
			prevRotation = accesable.CachedRotation;
			newRotation = accesable.RectTransform.rotation;
		}

		public override void Execute()
		{
			IContentAccesable contentAccesable = accesable;
			contentAccesable.CachedRotation = contentAccesable.RectTransform.rotation;
		}

		public override void Undo()
		{
			accesable.RectTransform.rotation = prevRotation;
			accesable.CachedRotation = prevRotation;
		}

		public override void Redo()
		{
			accesable.RectTransform.rotation = newRotation;
			accesable.CachedRotation = newRotation;
		}

		public override void Dispose()
		{
		}
	}
}
