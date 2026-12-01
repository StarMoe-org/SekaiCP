using UnityEngine;

namespace Sekai.CustomProfile
{
	public interface IContentAccesable
	{
		int Layer { get; set; }

		bool Lock { get; set; }

		bool Visible { get; set; }

		ContentType Type { get; }

		global::UnityEngine.RectTransform RectTransform { get; }

		global::UnityEngine.Vector2 CachedLocalPosition { get; set; }

		global::UnityEngine.Vector3 CachedLocalScale { get; set; }

		global::UnityEngine.Quaternion CachedRotation { get; set; }
	}
}
