using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class ProfileImageButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage image;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage originalColorImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsLoadingCircle loadIndicator;

		private global::UnityEngine.Color defaultColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		private int dataIndex;

		private bool useOriginalColor;

		public global::System.Action<int> OnSelected { get; set; }

		public int DataIndex => dataIndex;

		private global::Sekai.UI.CustomRawImage CurrentImage
		{
			get
			{
				if (useOriginalColor)
				{
					if (!(originalColorImage != null))
					{
						return image;
					}
					return originalColorImage;
				}
				return image;
			}
		}

		private global::Sekai.UI.CustomRawImage OtherImage => (!(CurrentImage == image)) ? image : originalColorImage;

		public bool EnableButton
		{
			get
			{
				return button.enabled;
			}
			set
			{
				button.enabled = value;
			}
		}

		public global::Sekai.UI.SeType PlaySeType
		{
			get
			{
				return button.SE;
			}
			set
			{
				button.SE = value;
			}
		}

		public void SetUseOriginalColor(bool useOriginal)
		{
			useOriginalColor = useOriginal && originalColorImage != null;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(int dataIndex, bool enableButton)
		{
			this.dataIndex = dataIndex;
			global::Sekai.UI.CustomRawImage currentImage = CurrentImage;
			float r;
			float g;
			float b;
			float a;
			if (currentImage == originalColorImage)
			{
				if (!enableButton)
				{
					goto IL_00d4;
				}
				r = 1f;
				g = 1f;
				b = 1f;
				a = 1f;
			}
			else
			{
				r = defaultColor.r;
				g = defaultColor.g;
				b = defaultColor.b;
				a = defaultColor.a;
				if (!enableButton)
				{
					goto IL_00d4;
				}
			}
			IL_0104:
			currentImage.color = new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
			button.enabled = enableButton;
			loadIndicator.gameObject.SetActive(value: true);
			currentImage.gameObject.SetActive(value: false);
			if (OtherImage != null)
			{
				OtherImage.gameObject.SetActive(value: false);
			}
			return;
			IL_00d4:
			r = 0.5f;
			g = 0.5f;
			b = 0.5f;
			a = 1f;
			goto IL_0104;
		}

		public void SetColor(global::UnityEngine.Color color)
		{
			CurrentImage.color = color;
		}

		public void SetTexture(global::UnityEngine.Texture texture)
		{
			global::Sekai.UI.CustomRawImage currentImage = CurrentImage;
			currentImage.texture = texture;
			currentImage.gameObject.SetActive(texture != null);
			if (OtherImage != null)
			{
				OtherImage.gameObject.SetActive(value: false);
			}
			loadIndicator.gameObject.SetActive(texture == null);
		}

		public void SetTextureFitScale(global::UnityEngine.Texture texture)
		{
			SetTexture(texture);
			if (texture != null)
			{
				global::Sekai.UI.CustomRawImage currentImage = CurrentImage;
				global::UnityEngine.Rect rect = (base.transform as global::UnityEngine.RectTransform).rect;
				currentImage.SetNativeSize();
				global::UnityEngine.Rect rect2 = currentImage.rectTransform.rect;
				global::UnityEngine.Transform transform = currentImage.transform;
				float y = global::UnityEngine.Vector3.one.y;
				float z = global::UnityEngine.Vector3.one.z;
				float x = global::UnityEngine.Vector3.one.x;
				transform.localScale = new global::UnityEngine.Vector3
				{
					x = ((!(rect.width / rect2.width < rect.height / rect2.height)) ? (rect.height / rect2.height) : (rect.width / rect2.width)) * x,
					y = ((!(rect.width / rect2.width < rect.height / rect2.height)) ? (rect.height / rect2.height) : (rect.width / rect2.width)) * y,
					z = ((!(rect.width / rect2.width < rect.height / rect2.height)) ? (rect.height / rect2.height) : (rect.width / rect2.width)) * z
				};
			}
		}

		public void SetTextureFitUV(global::UnityEngine.Texture texture)
		{
			SetTextureFitUV(texture, texture.width, texture.height);
		}

		public void SetTextureFitUV(global::UnityEngine.Texture texture, float baseTextureWidth, float baseTextureHeight)
		{
			global::Sekai.UI.CustomRawImage currentImage = CurrentImage;
			currentImage.texture = texture;
			currentImage.gameObject.SetActive(texture != null);
			if (OtherImage != null)
			{
				OtherImage.gameObject.SetActive(value: false);
			}
			loadIndicator.gameObject.SetActive(texture == null);
			if (texture != null)
			{
				global::UnityEngine.Rect rect = (transform as global::UnityEngine.RectTransform).rect;
				int width = texture.width;
				currentImage.uvRect = new global::UnityEngine.Rect(height: baseTextureHeight / (float)texture.height, x: (1f - (baseTextureWidth / baseTextureHeight - rect.width / baseTextureWidth) * (baseTextureWidth / (float)width)) * 0.5f, y: 0f, width: (baseTextureWidth / baseTextureHeight - rect.width / baseTextureWidth) * (baseTextureWidth / (float)width));
			}
		}

		private void Awake()
		{
			button.onClick.AddListener(() =>
			{
				global::CP.SystemUtility.SafeCallback(OnSelected, dataIndex);
			});
			defaultColor = image.color;
		}
	}
}
