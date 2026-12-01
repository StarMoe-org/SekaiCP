using System;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class ContentHierarchyElementView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private SwitchButton visibleButton;

		[global::UnityEngine.SerializeField]
		private SwitchButton lockButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh contentNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsMarquee marquee;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject selectObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform previewRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject textPreviewIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject loadPreviewIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 baseVerticalSize = global::UnityEngine.Vector2.zero;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 baseHorizontalSize = global::UnityEngine.Vector2.zero;

		private ProfileContentViewBase previewInstance;

		private string sourceContentName = string.Empty;

		public global::System.Action<int, bool> OnSelectedVisible { get; set; }

		public global::System.Action<int, bool> OnSelectedLock { get; set; }

		public bool IsSelected { get; private set; }

		public int AccessIndex => transform.GetSiblingIndex();

		public bool Visible => visibleButton.IsShowEnableImage;

		public bool Lock => lockButton.IsShowEnableImage;

		[global::Beebyte.Obfuscator.SkipAttribute]
		public async global::Cysharp.Threading.Tasks.UniTaskVoid Refresh(string contentName, bool visible, bool isLock)
		{
			sourceContentName = contentName;
			contentNameText.SetText(global::CP.TextUtility.ConvertBreakLineToSpace(contentName));
			visibleButton.Refresh(visible);
			lockButton.Refresh(isLock);
			selectObject.SetActive(value: false);
			await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1);
			marquee.EnableMarquee = true;
			marquee.Init();
		}

		public void SetPreviewInstance(ProfileContentViewBase instance)
		{
			textPreviewIcon.SetActive(value: false);
			previewInstance = instance;
			previewInstance.Editable = false;
			previewInstance.Visible = true;
			global::UnityEngine.Rect rect = previewInstance.RectTransform.rect;
			float x = baseHorizontalSize.x;
			float x2 = baseVerticalSize.x;
			float y = baseHorizontalSize.y;
			float y2 = baseVerticalSize.y;
			previewInstance.RectTransform.parent = previewRoot;
			previewInstance.RectTransform.anchoredPosition = global::UnityEngine.Vector2.zero;
			previewInstance.RectTransform.rotation = global::UnityEngine.Quaternion.identity;
			global::UnityEngine.RectTransform rectTransform = previewInstance.RectTransform;
			float y3 = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			float x3 = global::UnityEngine.Vector3.one.x;
			rectTransform.localScale = new global::UnityEngine.Vector3
			{
				x = ((!(((!(rect.width > rect.height)) ? x2 : x) / rect.width < ((!(rect.width > rect.height)) ? y2 : y) / rect.height)) ? (((!(rect.width > rect.height)) ? y2 : y) / rect.height) : (((!(rect.width > rect.height)) ? x2 : x) / rect.width)) * x3,
				y = ((!(((!(rect.width > rect.height)) ? x2 : x) / rect.width < ((!(rect.width > rect.height)) ? y2 : y) / rect.height)) ? (((!(rect.width > rect.height)) ? y2 : y) / rect.height) : (((!(rect.width > rect.height)) ? x2 : x) / rect.width)) * y3,
				z = ((!(((!(rect.width > rect.height)) ? x2 : x) / rect.width < ((!(rect.width > rect.height)) ? y2 : y) / rect.height)) ? (((!(rect.width > rect.height)) ? y2 : y) / rect.height) : (((!(rect.width > rect.height)) ? x2 : x) / rect.width)) * z
			};
		}

		public async global::Cysharp.Threading.Tasks.UniTaskVoid SetText(string text)
		{
			string text2 = global::CP.TextUtility.ConvertBreakLineToSpace(text);
			if (IsSelected)
			{
				text2 = global::Sekai.WordingManager.GetFormat("WORD_CUSTOM_PROFILE_SELECT_CONTENT_FORMAT", text2);
			}
			contentNameText.SetText(global::CP.TextUtility.ConvertBreakLineToSpace(text2));
			sourceContentName = text;
			await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1);
			marquee.EnableMarquee = true;
			marquee.Init();
		}

		public void ActivatePreviewText()
		{
			textPreviewIcon.SetActive(value: true);
		}

		public void SetLockStatus(bool isLock)
		{
			lockButton.Refresh(isLock);
		}

		public void SetVisibleStatus(bool visible)
		{
			visibleButton.Refresh(visible);
		}

		public void SetActiveLoadPreviewIcon(bool active)
		{
			loadPreviewIcon.SetActive(active);
		}

		public void Select()
		{
			global::UnityEngine.GameObject gameObject = selectObject;
			IsSelected = true;
			gameObject.SetActive(value: true);
			global::Sekai.UI.CustomTextMesh customTextMesh = contentNameText;
			object[] array = new object[1];
			string text = global::CP.TextUtility.ConvertBreakLineToSpace(sourceContentName);
			if (text != null)
			{
				array[0] = text;
				customTextMesh.SetWordingText("WORD_CUSTOM_PROFILE_SELECT_CONTENT_FORMAT", array);
			}
			else
			{
				array[0] = text;
				customTextMesh.SetWordingText("WORD_CUSTOM_PROFILE_SELECT_CONTENT_FORMAT", array);
			}
		}

		public void Deselect()
		{
			global::UnityEngine.GameObject gameObject = selectObject;
			IsSelected = false;
			gameObject.SetActive(value: false);
			string text = sourceContentName;
			contentNameText.SetText(global::CP.TextUtility.ConvertBreakLineToSpace(text));
		}

		private void OnEnable()
		{
			visibleButton.OnSelected.AddListener(() =>
			{
				bool isShowEnableImage = visibleButton.IsShowEnableImage;
				SwitchButton switchButton = visibleButton;
				if (switchButton is null)
				{
					throw new global::System.NullReferenceException();
				}
				switchButton.Refresh(!isShowEnableImage);
				global::CP.SystemUtility.SafeCallback(OnSelectedVisible, AccessIndex, visibleButton.IsShowEnableImage);
			});
			lockButton.OnSelected.AddListener(() =>
			{
				bool isShowEnableImage = lockButton.IsShowEnableImage;
				SwitchButton switchButton = lockButton;
				if (switchButton is null)
				{
					throw new global::System.NullReferenceException();
				}
				switchButton.Refresh(!isShowEnableImage);
				global::CP.SystemUtility.SafeCallback(OnSelectedLock, AccessIndex, lockButton.IsShowEnableImage);
			});
		}

		private void OnDisable()
		{
			OnSelectedVisible = null;
			OnSelectedLock = null;
			visibleButton.OnSelected.RemoveAllListeners();
			lockButton.OnSelected.RemoveAllListeners();
		}
	}
}
