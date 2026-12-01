using UnityEngine;

namespace Sekai.CustomProfile
{
	public class PreviewScreen : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform contentRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 cardPosition = new global::UnityEngine.Vector2
		{
			y = -50f
		};

		public global::UnityEngine.Transform ContentRoot => contentRoot;

		public global::UnityEngine.Vector2 CardPosition => cardPosition;

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
