using Beebyte.Obfuscator;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class DynamicContentView : ProfileContentViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage viewport;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsLoadingCircle loadingCircle;

		private ContentType contentType;

		public int DataId { get; set; }

		public override float Alpha
		{
			get
			{
				return viewport.color.a;
			}
			set
			{
				global::UnityEngine.Color color = viewport.color;
				viewport.color = new global::UnityEngine.Color
				{
					r = color.r,
					g = color.g,
					b = color.b,
					a = value
				};
			}
		}

		public override bool Editable
		{
			get
			{
				return viewport.raycastTarget;
			}
			set
			{
				viewport.raycastTarget = value;
			}
		}

		public override ContentType Type => contentType;

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(ContentType type)
		{
			contentType = type;
		}

		public void SetViewInfo(global::UnityEngine.Texture texture, global::UnityEngine.Rect uvRect, float viewportSize)
		{
			viewport.texture = texture;
			viewport.uvRect = uvRect;
			global::UnityEngine.RectTransform rectTransform = RectTransform;
			float x = global::UnityEngine.Vector2.one.x;
			float y = global::UnityEngine.Vector2.one.y;
			rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = uvRect.width / ((!(uvRect.width > uvRect.height)) ? uvRect.height : uvRect.width) * x * viewportSize,
				y = uvRect.height / ((!(uvRect.width > uvRect.height)) ? uvRect.height : uvRect.width) * y * viewportSize
			};
			loadingCircle.gameObject.SetActive(value: false);
			viewport.gameObject.SetActive(value: true);
		}

		private void Awake()
		{
			loadingCircle.gameObject.SetActive(viewport.texture == null);
			viewport.gameObject.SetActive(viewport.texture != null);
		}
	}
}
