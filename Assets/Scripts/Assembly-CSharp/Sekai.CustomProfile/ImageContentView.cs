using Beebyte.Obfuscator;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class ImageContentView : ProfileContentViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage image;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsLoadingCircle loadingCircle;

		private ContentType contentType;

		public int DataId { get; private set; }

		public override float Alpha
		{
			get
			{
				return image.color.a;
			}
			set
			{
				global::UnityEngine.Color color = image.color;
				image.color = new global::UnityEngine.Color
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
				return image.raycastTarget;
			}
			set
			{
				image.raycastTarget = value;
			}
		}

		public global::Sekai.UI.CustomImage Image
		{
			get
			{
				return image;
			}
			private set
			{
				image = value;
			}
		}

		public override ContentType Type => contentType;

		public override bool Duplicatable
		{
			get
			{
				ContentType contentType = this.contentType;
				if ((uint)(contentType + -8) <= 5u)
				{
					return ((61u >> (int)(contentType + -8)) & 1) != 0;
				}
				return false;
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(int id, ContentType type, global::UnityEngine.Sprite sprite)
		{
			global::Sekai.UI.CustomImage customImage = image;
			contentType = type;
			DataId = id;
			customImage.sprite = sprite;
			image.useSpriteMesh = true;
			global::UnityEngine.Rect rect = sprite.rect;
			global::UnityEngine.Rect rect2 = sprite.rect;
			image.rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = rect.width,
				y = rect2.height
			};
			RectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = rect.width,
				y = rect2.height
			};
			loadingCircle.gameObject.SetActive(value: false);
			image.gameObject.SetActive(value: true);
		}

		private void Awake()
		{
			loadingCircle.gameObject.SetActive(image.sprite == null);
			image.gameObject.SetActive(image.sprite != null);
		}
	}
}
