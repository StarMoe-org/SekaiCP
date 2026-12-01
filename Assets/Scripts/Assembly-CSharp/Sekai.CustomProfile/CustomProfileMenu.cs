using System;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.CustomProfile
{
	public class CustomProfileMenu : global::UnityEngine.MonoBehaviour
	{
		private const int CLOSE_MENU_TOP = 0;

		private const float CLOSE_MENU_SPACING = -96f;

		private const int OPEN_MENU_TOP = 120;

		private const float OPEN_MENU_SPACING = 24f;

		private const float ANIMATION_DURATION = 0.1f;

		private bool isMenuDuringAnimation;

		private bool isMenuOpen;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject menuListObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton menuButton;

		[global::UnityEngine.SerializeField]
		internal global::Sekai.UI.CustomButton menuCleanButton;

		[global::UnityEngine.SerializeField]
		internal global::Sekai.UI.CustomButton menuPreviewButton;

		[global::UnityEngine.SerializeField]
		internal global::Sekai.UI.CustomButton menuExportImageButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform menuIcon;

		public global::UnityEngine.UI.Button.ButtonClickedEvent CleanButtonEvent => menuCleanButton.onClick;

		public global::UnityEngine.UI.Button.ButtonClickedEvent PreviewButtonEvent => menuPreviewButton.onClick;

		public global::UnityEngine.UI.Button.ButtonClickedEvent ExportImageButtonEvent => menuExportImageButton.onClick;

		public void Setup()
		{
			ResetMenu();
			menuButton.onClick.AddListener(() =>
			{
				if (!isMenuDuringAnimation)
				{
					if (isMenuOpen)
					{
						Close();
					}
					else
					{
						Open();
					}
				}
			});
		}

		public void ReleaseAllButtonEvents()
		{
			menuButton.onClick.RemoveAllListeners();
			menuCleanButton.onClick.RemoveAllListeners();
			menuPreviewButton.onClick.RemoveAllListeners();
			menuExportImageButton.onClick.RemoveAllListeners();
		}

		private void Open()
		{
			global::UnityEngine.Transform transform = menuIcon;
			global::UnityEngine.Vector3 vector = transform.localRotation.eulerAngles;
			global::UnityEngine.Vector3 vector2 = vector;
			global::UnityEngine.Vector3 vector3 = menuIcon.localRotation.eulerAngles;
			global::UnityEngine.Vector3 vector4 = vector3;
			transform.localRotation = global::UnityEngine.Quaternion.Euler(vector2.x, vector4.y, 90f);
			global::UnityEngine.UI.VerticalLayoutGroup listLayout = menuListObject.GetComponent<global::UnityEngine.UI.VerticalLayoutGroup>();
			int top = 0;
			global::DG.Tweening.Sequence t = global::DG.Tweening.DOTween.Sequence();
			global::UnityEngine.UI.VerticalLayoutGroup verticalLayoutGroup = listLayout;
			top = 0;
			verticalLayoutGroup.spacing = -96f;
			t.OnStart(() =>
			{
				CustomProfileMenu customProfileMenu = this;
				global::UnityEngine.GameObject gameObject = customProfileMenu.menuListObject;
				customProfileMenu.isMenuDuringAnimation = true;
				gameObject.SetActive(value: true);
			}).Append(global::DG.Tweening.DOTween.To(() => top, (int val) =>
			{
				top = val;
			}, 120, 0.1f)).Join(global::DG.Tweening.DOTween.To(() => listLayout.spacing, (float val) =>
			{
				listLayout.spacing = val;
			}, 24f, 0.1f))
				.OnUpdate(() =>
				{
					listLayout.padding.top = top;
				})
				.OnComplete(() =>
				{
					CustomProfileMenu customProfileMenu = this;
					customProfileMenu.isMenuDuringAnimation = false;
					customProfileMenu.isMenuOpen = true;
				});
		}

		private void Close()
		{
			global::UnityEngine.Transform transform = menuIcon;
			global::UnityEngine.Vector3 vector = transform.localRotation.eulerAngles;
			global::UnityEngine.Vector3 vector2 = vector;
			global::UnityEngine.Vector3 vector3 = menuIcon.localRotation.eulerAngles;
			global::UnityEngine.Vector3 vector4 = vector3;
			transform.localRotation = global::UnityEngine.Quaternion.Euler(vector2.x, vector4.y, -90f);
			global::UnityEngine.UI.VerticalLayoutGroup listLayout = menuListObject.GetComponent<global::UnityEngine.UI.VerticalLayoutGroup>();
			int top = 0;
			global::DG.Tweening.Sequence t = global::DG.Tweening.DOTween.Sequence();
			global::UnityEngine.UI.VerticalLayoutGroup verticalLayoutGroup = listLayout;
			top = 120;
			verticalLayoutGroup.spacing = 24f;
			t.OnStart(() =>
			{
				isMenuDuringAnimation = true;
			}).Append(global::DG.Tweening.DOTween.To(() => top, (int val) =>
			{
				top = val;
			}, 0, 0.1f)).Join(global::DG.Tweening.DOTween.To(() => listLayout.spacing, (float val) =>
			{
				listLayout.spacing = val;
			}, -96f, 0.1f))
				.OnUpdate(() =>
				{
					listLayout.padding.top = top;
				})
				.OnComplete(() =>
				{
					CustomProfileMenu customProfileMenu = this;
					global::UnityEngine.GameObject gameObject = customProfileMenu.menuListObject;
					customProfileMenu.isMenuDuringAnimation = false;
					customProfileMenu.isMenuOpen = false;
					gameObject.SetActive(value: false);
				});
		}

		private void ResetMenu()
		{
			global::UnityEngine.Transform transform = menuIcon;
			global::UnityEngine.Vector3 vector = transform.localRotation.eulerAngles;
			global::UnityEngine.Vector3 vector2 = vector;
			global::UnityEngine.Vector3 vector3 = menuIcon.localRotation.eulerAngles;
			global::UnityEngine.Vector3 vector4 = vector3;
			transform.localRotation = global::UnityEngine.Quaternion.Euler(vector2.x, vector4.y, -90f);
			global::UnityEngine.UI.VerticalLayoutGroup component = menuListObject.GetComponent<global::UnityEngine.UI.VerticalLayoutGroup>();
			component.padding.top = 0;
			component.spacing = -96f;
			global::UnityEngine.GameObject gameObject = menuListObject;
			isMenuDuringAnimation = false;
			isMenuOpen = false;
			gameObject.SetActive(value: false);
		}
	}
}
