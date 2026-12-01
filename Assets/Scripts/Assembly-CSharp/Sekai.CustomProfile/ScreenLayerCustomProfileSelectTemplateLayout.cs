using System;
using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class ScreenLayerCustomProfileSelectTemplateLayout : global::Sekai.ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private TemplateLayoutButton layoutButtonPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Texture[] presetTextures;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.TemplateLayoutButton> layoutButtons;

		private ProfileTemplateLayoutData templateData;

		public global::System.Action<global::Sekai.CustomProfile.ProfileCardData> onSelectedTemplate;

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			object bootArgObject = global::Sekai.ScreenManager.Instance.BootArgObject;
			if (bootArgObject != null)
			{
				templateData = bootArgObject as ProfileTemplateLayoutData;
				if (bootArgObject is ProfileTemplateLayoutData)
				{
					ProfileTemplateLayoutData profileTemplateLayoutData = bootArgObject as ProfileTemplateLayoutData;
				}
			}
			else
			{
				templateData = null;
			}
			if (templateData != null)
			{
				layoutButtonPrefab.gameObject.SetActive(value: true);
				layoutButtons = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.TemplateLayoutButton>(templateData.units.Count + 1);
				TemplateLayoutButton templateLayoutButton = layoutButtonPrefab;
				layoutButtons.Add(UnityEngine.Object.Instantiate(templateLayoutButton, templateLayoutButton.transform.parent));
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.TemplateLayoutButton> list = layoutButtons;
				list[list.Count + -1].Refresh(global::Sekai.WordingManager.Get("WORD_TEMPLATE_LAYOUT_WHITE"), GetTemplateLayoutTexture(0), isTemplateButton: false);
				ProfileTemplateLayoutData profileTemplateLayoutData2 = templateData;
				int num = 0;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.TemplateLayoutButton> list2;
				while (true)
				{
					int count = profileTemplateLayoutData2.units.Count;
					list2 = layoutButtons;
					if (num >= count)
					{
						break;
					}
					TemplateLayoutButton templateLayoutButton2 = layoutButtonPrefab;
					list2.Add(UnityEngine.Object.Instantiate(templateLayoutButton2, templateLayoutButton2.transform.parent));
					string nameMessage = global::Sekai.WordingManager.Get("WORD_TEMPLATE_LAYOUT") + (num + 1);
					global::System.Collections.Generic.List<global::Sekai.CustomProfile.TemplateLayoutButton> list3 = layoutButtons;
					list3[list3.Count + -1].Refresh(nameMessage, GetTemplateLayoutTexture(num + 1), isTemplateButton: true);
					profileTemplateLayoutData2 = templateData;
					num++;
				}
				for (int num2 = 0; num2 < list2.Count; num2++)
				{
					int captureIndex = num2;
					layoutButtons[num2].OnSelected.AddListener(() =>
					{
						ScreenLayerCustomProfileSelectTemplateLayout screenLayerCustomProfileSelectTemplateLayout = this;
						int num3 = captureIndex;
						global::CP.SystemUtility.SafeCallback(screenLayerCustomProfileSelectTemplateLayout.onSelectedTemplate, (num3 == 0) ? new ProfileCardData() : screenLayerCustomProfileSelectTemplateLayout.templateData.units[num3 + -1].card);
					});
					list2 = layoutButtons;
				}
				layoutButtonPrefab.gameObject.SetActive(value: false);
			}
			else
			{
				global::CP.LogUtility.LogError("起動時にテンプレートデータが設定されていないため、初期化を行えません");
			}
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			if (global::Sekai.ScreenManager.Instance.GetNextUIScreenType() != global::Sekai.MenuScreenType.CustomProfileCardEditor)
			{
				global::Sekai.ScreenLayerHeader layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerHeader>(global::Sekai.MenuScreenType.Header);
				if (layerComponent != null)
				{
					layerComponent.EnableMenuButton = false;
				}
			}
		}

		protected override void OnScreenStart()
		{
			if (templateData == null)
			{
				global::Sekai.ScreenManager.Instance.RemoveScreen(global::Sekai.MenuScreenType.CustomProfileSelectTemplateLayout);
			}
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			if (global::Sekai.ScreenManager.Instance.GetNextUIScreenType() != global::Sekai.MenuScreenType.CustomProfileCardEditor)
			{
				global::Sekai.ScreenLayerHeader layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerHeader>(global::Sekai.MenuScreenType.Header);
				if (!(layerComponent != null))
				{
					ScreenWillExitDone();
					return;
				}
				layerComponent.EnableMenuButton = true;
			}
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.TemplateLayoutButton> list = layoutButtons;
			for (int num = 0; num < list.Count; num++)
			{
				UnityEngine.Object.Destroy(list[num].gameObject);
				list = layoutButtons;
			}
		}

		protected override void OnExitScene()
		{
		}

		private global::UnityEngine.Texture GetTemplateLayoutTexture(int index)
		{
			global::UnityEngine.Texture[] array = presetTextures;
			if (array.Length > index)
			{
				return array[index];
			}
			return CustomProfileUtility.DecodeCardTexture(templateData.units[index + -1].thumbnail);
		}
	}
}
