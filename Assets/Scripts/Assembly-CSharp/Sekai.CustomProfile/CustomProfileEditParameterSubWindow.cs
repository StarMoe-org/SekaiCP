using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Sekai.CustomProfile
{
	public class CustomProfileEditParameterSubWindow : CustomProfileSelectorSubWindowBase
	{
		private enum BackgroundSize
		{
			S,
			M
		}

		private const float WINDOW_SIZE_S = 264f;

		private const float WINDOW_SIZE_M = 440f;

		[global::UnityEngine.SerializeField]
		private EditTextParameterViewController textViewController;

		[global::UnityEngine.SerializeField]
		private EditShapeParameterViewController shapeViewController;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform background;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform contentRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _shapeParameterRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _borderParameterRoot;

		private const float ICON_OTHER_SHAPE_PARAMETER_ROOT_Y = -132f;

		private float shapeParameterRootDefaultY;

		private bool isShapeParameterRootDefaultYCached;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.IEditParameterViewController> viewControllers;

		private ScreenLayerCustomProfileCardEditor editor;

		private ProfileContentViewBase editTarget;

		private global::System.Action onClose;

		public ProfileContentViewBase EditTarget => editTarget;

		public global::System.Action<global::Sekai.CustomProfile.ProfileContentViewBase> OnUpdateTarget { get; set; }

		public void ChangeEditTarget(ProfileContentViewBase target)
		{
			editTarget = target;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.IEditParameterViewController> list = viewControllers;
			if (list != null)
			{
				foreach (IEditParameterViewController item in list)
				{
					item?.Release();
				}
			}
			viewControllers = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.IEditParameterViewController>();
			switch (target.Type)
			{
			case ContentType.Shape:
			case ContentType.IconOther:
				viewControllers.Add(shapeViewController);
				ChangeBackground(BackgroundSize.S);
				ApplyShapeParameterLayout(target.Type == ContentType.IconOther);
				break;
			case ContentType.Text:
				viewControllers.Add(textViewController);
				ChangeBackground(BackgroundSize.M);
				break;
			}
			textViewController.gameObject.SetActive(target.Type == ContentType.Text);
			shapeViewController.gameObject.SetActive(target.Type == ContentType.Shape || target.Type == ContentType.IconOther);
			foreach (IEditParameterViewController viewController in viewControllers)
			{
				viewController.Setup(editor, this);
			}
			UpdateParameters();
		}

		private void ApplyShapeParameterLayout(bool isIconOther)
		{
			if (!isShapeParameterRootDefaultYCached)
			{
				shapeParameterRootDefaultY = _shapeParameterRoot.anchoredPosition.y;
				isShapeParameterRootDefaultYCached = true;
			}
			_borderParameterRoot.gameObject.SetActive(!isIconOther);
			global::UnityEngine.Vector2 anchoredPosition = _shapeParameterRoot.anchoredPosition;
			float y = ((!isIconOther) ? shapeParameterRootDefaultY : (-132f));
			_shapeParameterRoot.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = anchoredPosition.x,
				y = y
			};
		}

		private void ChangeBackground(BackgroundSize size)
		{
			float y = size switch
			{
				BackgroundSize.M => 440f, 
				BackgroundSize.S => 264f, 
				_ => background.sizeDelta.y, 
			};
			global::UnityEngine.RectTransform rectTransform = background;
			global::UnityEngine.Vector2 sizeDelta = rectTransform.sizeDelta;
			rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = sizeDelta.x,
				y = y
			};
			global::UnityEngine.RectTransform rectTransform2 = contentRoot;
			global::UnityEngine.Vector2 sizeDelta2 = rectTransform2.sizeDelta;
			rectTransform2.sizeDelta = new global::UnityEngine.Vector2
			{
				x = sizeDelta2.x,
				y = y
			};
		}

		public void UpdateParameters()
		{
			foreach (IEditParameterViewController viewController in viewControllers)
			{
				viewController.UpdateParameter(editTarget);
			}
		}

		public override void Setup(CustomProfileSubWindowData data)
		{
			editor = data.Editor;
			ResetOnClickCloseEvent();
			ChangeEditTarget(data.EditTarget);
		}

		public void ResetOnClickCloseEvent()
		{
			onClose = editor.DeselectCategoryButton;
		}

		public void SetOnClickCloseEvent(global::UnityEngine.Events.UnityAction onclick)
		{
			onClose = onclick.Invoke;
		}

		public override void Show()
		{
			onClose();
			base.Show();
		}

		protected override void CloseProcess()
		{
			Close();
		}

		public override void Close()
		{
			OnUpdateTarget?.Invoke(editTarget);
			onClose();
			base.Close();
		}
	}
}
