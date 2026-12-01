using UnityEngine;

namespace Sekai
{
	public class UIBackgroundImageAdjustor : global::UnityEngine.MonoBehaviour
	{
		private readonly global::UnityEngine.Vector2 BASE_SIZE = new global::UnityEngine.Vector2
		{
			x = 2338f,
			y = 1440f
		};

		private global::UnityEngine.RectTransform rt;

		private void Awake()
		{
			rt = GetComponent<global::UnityEngine.RectTransform>();
		}

		private void OnEnable()
		{
			global::UnityEngine.Transform transform;
			float num;
			if (rt != null)
			{
				rt.sizeDelta = BASE_SIZE;
				rt.localScale = global::UnityEngine.Vector3.one;
				if (!(ScreenManager.Instance.ContentSize.x > BASE_SIZE.x))
				{
					return;
				}
				ScreenManager instance = ScreenManager.Instance;
				global::UnityEngine.RectTransform rectTransform = rt;
				float x = instance.ContentSize.x;
				float x2 = BASE_SIZE.x;
				transform = rectTransform;
				num = x / x2;
			}
			else
			{
				base.transform.localScale = global::UnityEngine.Vector3.one;
				if (!(ScreenManager.Instance.ContentSize.x > BASE_SIZE.x))
				{
					return;
				}
				float x3 = ScreenManager.Instance.ContentSize.x;
				float x4 = BASE_SIZE.x;
				transform = base.transform;
				num = x3 / x4;
			}
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = num,
				y = num,
				z = num
			};
		}
	}
}
