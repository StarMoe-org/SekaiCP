using System;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.CustomProfile
{
	public abstract class ColorShapeContentViewBase : ProfileContentViewBase, IColorShapeContent
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		[global::UnityEngine.SerializeField]
		internal global::Sekai.UI.DistanceFieldImage image;

		[global::UnityEngine.SerializeField]
		private float outlineOffset = 16f;

		private int mainColorId;

		private int outlineColorId;

		private string assetBundleName;

		public int DataId { get; private set; }

		public override float Alpha
		{
			get
			{
				return canvasGroup.alpha;
			}
			set
			{
				canvasGroup.alpha = value;
			}
		}

		public override bool Editable
		{
			get
			{
				return canvasGroup.blocksRaycasts;
			}
			set
			{
				canvasGroup.blocksRaycasts = value;
			}
		}

		public override bool Duplicatable => true;

		public float MainAlpha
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
				OnValueChanged();
			}
		}

		public float OutlineAlpha
		{
			get
			{
				return image.OutlineColor.a;
			}
			set
			{
				global::Sekai.UI.DistanceFieldImage distanceFieldImage = image;
				global::UnityEngine.Color outlineColor = distanceFieldImage.OutlineColor;
				outlineColor.a = value;
				distanceFieldImage.OutlineColor = outlineColor;
				OnValueChanged();
			}
		}

		public float OutlineSize
		{
			get
			{
				return image.OutlineFillRatio / 0.95f;
			}
			set
			{
				global::Sekai.UI.DistanceFieldImage distanceFieldImage = image;
				float outlineFillRatio;
				if (!(value < 0f))
				{
					float num = 1f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					outlineFillRatio = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value)))))) * 0.95f + 0f;
				}
				else
				{
					outlineFillRatio = 0f;
				}
				distanceFieldImage.OutlineFillRatio = outlineFillRatio;
				OnValueChanged();
			}
		}

		public int MainColorId
		{
			get
			{
				return mainColorId;
			}
			set
			{
				mainColorId = value;
				global::UnityEngine.Color colorFromColorId = CustomProfileUtility.GetColorFromColorId(value);
				global::UnityEngine.Color color = image.color;
				image.color = new global::UnityEngine.Color
				{
					r = colorFromColorId.r,
					g = colorFromColorId.g,
					b = colorFromColorId.b,
					a = color.a
				};
				OnValueChanged();
			}
		}

		public int OutlineColorId
		{
			get
			{
				return outlineColorId;
			}
			set
			{
				outlineColorId = value;
				global::UnityEngine.Color colorFromColorId = CustomProfileUtility.GetColorFromColorId(value);
				global::Sekai.UI.DistanceFieldImage distanceFieldImage = image;
				global::UnityEngine.Color outlineColor = distanceFieldImage.OutlineColor;
				outlineColor.r = colorFromColorId.r;
				distanceFieldImage.OutlineColor = outlineColor;
				global::UnityEngine.Color outlineColor2 = distanceFieldImage.OutlineColor;
				outlineColor2.g = colorFromColorId.g;
				distanceFieldImage.OutlineColor = outlineColor2;
				global::UnityEngine.Color outlineColor3 = distanceFieldImage.OutlineColor;
				outlineColor3.b = colorFromColorId.b;
				distanceFieldImage.OutlineColor = outlineColor3;
				OnValueChanged();
			}
		}

		public void Setup(GenerateShapeData data, global::UnityEngine.Sprite sprite, string assetBundleName)
		{
			this.assetBundleName = assetBundleName;
			Refresh(data);
			image.sprite = sprite;
			global::UnityEngine.RectTransform rectTransform = image.rectTransform;
			global::UnityEngine.Rect rect = sprite.rect;
			rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = rect.width,
				y = rect.height
			};
			image.type = global::UnityEngine.UI.Image.Type.Sliced;
			LateUpdate();
		}

		protected virtual void OnDestroy()
		{
			if (!string.IsNullOrEmpty(assetBundleName))
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.ExistsInstance)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(assetBundleName, unloadLoadedAssets: true);
				}
				assetBundleName = null;
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(GenerateShapeData data)
		{
			DataId = data.id;
			MainAlpha = data.alpha;
			global::Sekai.UI.DistanceFieldImage distanceFieldImage = image;
			float outlineAlpha = data.outlineAlpha;
			global::UnityEngine.Color outlineColor = distanceFieldImage.OutlineColor;
			outlineColor.a = outlineAlpha;
			distanceFieldImage.OutlineColor = outlineColor;
			OnValueChanged();
			MainColorId = data.colorId;
			OutlineColorId = data.outlineColorId;
			OutlineSize = data.outlineSize;
			OnValueChanged();
		}

		private void LateUpdate()
		{
			global::UnityEngine.Vector2 sizeDelta = image.rectTransform.sizeDelta;
			global::UnityEngine.RectTransform rectTransform = RectTransform;
			float outlineFillRatio = image.OutlineFillRatio;
			float num = outlineOffset;
			float x = global::UnityEngine.Vector2.one.x;
			float y = global::UnityEngine.Vector2.one.y;
			rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = sizeDelta.x - (outlineFillRatio / -0.95f + 1f) * (num * x),
				y = sizeDelta.y - (outlineFillRatio / -0.95f + 1f) * (num * y)
			};
			global::Sekai.UI.DistanceFieldImage distanceFieldImage = image;
			float outlineFillRatio2 = distanceFieldImage.OutlineFillRatio;
			float num6;
			if (!(outlineFillRatio2 < 0f))
			{
				float num2 = 1f;
				float num3 = outlineFillRatio2;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
			else
			{
				num6 = 0f;
			}
			float num7 = 0f;
			float num8 = num6;
			uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
			distanceFieldImage.FaceDilate = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 > num7)) ? num7 : num8)))))) * -0.5f + 0f;
		}

		private async void OnValueChanged()
		{
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			image.gameObject.SetActive(value: false);
			image.gameObject.SetActive(value: true);
		}
	}
}
