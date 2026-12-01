using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.CustomProfile
{
	[global::UnityEngine.ExecuteInEditMode]
	public class IconShapeContentView : ProfileContentViewBase, IColorShapeContent
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Image image;

		private int mainColorId;

		private string assetBundleName;

		public int DataId { get; private set; }

		public override ContentType Type => ContentType.IconOther;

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

		public void Setup(GenerateIconShapeData data, global::UnityEngine.Sprite sprite, string assetBundleName)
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
			image.type = global::UnityEngine.UI.Image.Type.Simple;
			global::UnityEngine.RectTransform rectTransform2 = RectTransform;
			global::UnityEngine.Rect rect2 = sprite.rect;
			rectTransform2.sizeDelta = new global::UnityEngine.Vector2
			{
				x = rect2.width,
				y = rect2.height
			};
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(GenerateIconShapeData data)
		{
			DataId = data.id;
			MainAlpha = data.alpha;
			MainColorId = data.colorId;
			OnValueChanged();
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

		private async void OnValueChanged()
		{
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			image.gameObject.SetActive(value: false);
			image.gameObject.SetActive(value: true);
		}
	}
}
