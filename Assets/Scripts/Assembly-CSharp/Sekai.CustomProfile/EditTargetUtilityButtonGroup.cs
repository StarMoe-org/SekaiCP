using System;
using System.Collections;
using Beebyte.Obfuscator;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.CustomProfile
{
	public class EditTargetUtilityButtonGroup : global::UnityEngine.MonoBehaviour
	{
		public enum PlacedType
		{
			None,
			Left,
			Right
		}

		private readonly float ALPHA_ANIMATION_TIME_SEC = 0.1f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton layerUpButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton layerDownButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton layerFrontButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton layerBackButton;

		[global::UnityEngine.SerializeField]
		private PointerHandle[] pointerHandles;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		private global::UnityEngine.RectTransform rectTransform;

		private PlacedType placedType;

		private global::System.Collections.IEnumerator visibleHandle;

		public global::UnityEngine.RectTransform RectTransform => rectTransform;

		public global::UnityEngine.UI.Button.ButtonClickedEvent OnSelectedLayerUp => layerUpButton.onClick;

		public global::UnityEngine.UI.Button.ButtonClickedEvent OnSelectedLayerDown => layerDownButton.onClick;

		public global::UnityEngine.UI.Button.ButtonClickedEvent OnSelectedLayerFront => layerFrontButton.onClick;

		public global::UnityEngine.UI.Button.ButtonClickedEvent OnSelectedLayerBack => layerBackButton.onClick;

		public EditCommandType SelectedType { get; private set; }

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh()
		{
			SelectedType = EditCommandType.None;
		}

		public void Show()
		{
			canvasGroup.blocksRaycasts = true;
			global::System.Collections.IEnumerator enumerator = visibleHandle;
			if (enumerator != null)
			{
				StopCoroutine(enumerator);
			}
			visibleHandle = OnShowCoroutine();
			StartCoroutine(visibleHandle);
		}

		public void Hide()
		{
			canvasGroup.blocksRaycasts = false;
			global::System.Collections.IEnumerator enumerator = visibleHandle;
			if (enumerator != null)
			{
				StopCoroutine(enumerator);
			}
			visibleHandle = OnHideCoroutine();
			StartCoroutine(visibleHandle);
		}

		public void SetForceShowStatus(bool show)
		{
			canvasGroup.alpha = ((!show) ? 0f : 1f);
			canvasGroup.blocksRaycasts = show;
		}

		public void ChangePlaceType(PlacedType type)
		{
			if (placedType != type)
			{
				global::UnityEngine.Vector2 anchorMin = rectTransform.anchorMin;
				global::UnityEngine.Vector2 pivot = rectTransform.pivot;
				global::UnityEngine.Vector2 anchorMin2 = rectTransform.anchorMin;
				rectTransform.anchorMin = new global::UnityEngine.Vector2
				{
					x = ((type != PlacedType.Left) ? 0f : 1f),
					y = anchorMin2.y
				};
				rectTransform.anchorMax = new global::UnityEngine.Vector2
				{
					x = ((type != PlacedType.Left) ? 0f : 1f),
					y = anchorMin2.y
				};
				rectTransform.pivot = new global::UnityEngine.Vector2
				{
					x = ((type != PlacedType.Left) ? 0f : 1f),
					y = pivot.y
				};
				placedType = type;
			}
		}

		private void Awake()
		{
			global::UnityEngine.Transform transform = base.transform;
			if (transform is not null)
			{
				this.rectTransform = transform as global::UnityEngine.RectTransform;
				global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
			}
			else
			{
				this.rectTransform = null;
			}
			PointerHandle[] array = pointerHandles;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				if (num >= array.Length)
				{
					return;
				}
				PointerHandle pointerHandle = array[(nint)num2];
				global::System.Delegate obj = global::System.Delegate.Combine(pointerHandle.OnDown, (global::System.Action<global::UnityEngine.EventSystems.PointerEventData, global::Sekai.CustomProfile.EditCommandType>)((global::UnityEngine.EventSystems.PointerEventData _eventData, EditCommandType _type) =>
				{
					SelectedType = _type;
				}));
				global::System.Action<global::UnityEngine.EventSystems.PointerEventData, global::Sekai.CustomProfile.EditCommandType> action;
				if (obj is not null)
				{
					action = obj as global::System.Action<global::UnityEngine.EventSystems.PointerEventData, global::Sekai.CustomProfile.EditCommandType>;
					if (action == null)
					{
						break;
					}
				}
				else
				{
					action = null;
				}
				pointerHandle.OnDown = action;
				array = pointerHandles;
				num++;
				num2++;
			}
			throw new global::System.InvalidCastException();
		}

		private global::System.Collections.IEnumerator OnShowCoroutine()
		{
			global::UnityEngine.CanvasGroup canvasGroup;
			while (true)
			{
				float alpha = this.canvasGroup.alpha;
				canvasGroup = this.canvasGroup;
				if (!(alpha < 1f))
				{
					break;
				}
				float alpha2 = canvasGroup.alpha;
				float aLPHA_ANIMATION_TIME_SEC = ALPHA_ANIMATION_TIME_SEC;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				canvasGroup.alpha = alpha2 + 1f / aLPHA_ANIMATION_TIME_SEC * deltaTime;
				yield return null;
			}
			canvasGroup.alpha = 1f;
			this.canvasGroup.blocksRaycasts = true;
		}

		private global::System.Collections.IEnumerator OnHideCoroutine()
		{
			global::UnityEngine.CanvasGroup canvasGroup;
			while (true)
			{
				float alpha = this.canvasGroup.alpha;
				canvasGroup = this.canvasGroup;
				if (!(alpha > 0f))
				{
					break;
				}
				float alpha2 = canvasGroup.alpha;
				float aLPHA_ANIMATION_TIME_SEC = ALPHA_ANIMATION_TIME_SEC;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				canvasGroup.alpha = alpha2 + -1f / aLPHA_ANIMATION_TIME_SEC * deltaTime;
				yield return null;
			}
			canvasGroup.alpha = 0f;
		}
	}
}
