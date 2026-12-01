using System;
using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class SelectProfileTemplateWindowDialog : global::Sekai.SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private TemplateLayoutButton layoutButtonPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform cellRoot;

		[global::UnityEngine.SerializeField]
		private string[] presetTexturNames;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.TemplateLayoutButton> layoutButtons;

		private ProfileTemplateLayoutData templateData;

		private global::Sekai.AssetBundleLoader loader;

		public void Setup(ProfileTemplateLayoutData templateData, global::System.Action<global::Sekai.CustomProfile.ProfileCardData> onSelect = null)
		{
			this.templateData = templateData;
			loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("ui/profile");
			layoutButtons = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.TemplateLayoutButton>(templateData.units.Count + 1);
			layoutButtons.Add(UnityEngine.Object.Instantiate(layoutButtonPrefab, cellRoot));
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.TemplateLayoutButton> list = layoutButtons;
			list[list.Count + -1].Refresh(global::Sekai.WordingManager.Get("WORD_TEMPLATE_LAYOUT_WHITE"), null, isTemplateButton: false);
			ProfileTemplateLayoutData profileTemplateLayoutData = templateData;
			int num = 0;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.TemplateLayoutButton> list2;
			while (true)
			{
				int count = profileTemplateLayoutData.units.Count;
				list2 = layoutButtons;
				if (num >= count)
				{
					break;
				}
				list2.Add(UnityEngine.Object.Instantiate(layoutButtonPrefab, cellRoot));
				string nameMessage = global::Sekai.WordingManager.Get("WORD_TEMPLATE_LAYOUT") + (num + 1);
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.TemplateLayoutButton> list3 = layoutButtons;
				list3[list3.Count + -1].Refresh(nameMessage, GetTemplateLayoutTexture(num), isTemplateButton: true);
				profileTemplateLayoutData = templateData;
				num++;
			}
			for (int num2 = 0; num2 < list2.Count; num2++)
			{
				int captureIndex = num2;
				layoutButtons[num2].OnSelected.AddListener(() =>
				{
					int num3 = captureIndex;
					global::CP.SystemUtility.SafeCallback(onSelect, (num3 == 0) ? new ProfileCardData() : templateData.units[num3 + -1].card);
					Close();
				});
				list2 = layoutButtons;
			}
		}

		private void OnDestroy()
		{
			if (loader != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose("ui/profile");
			}
		}

		private global::UnityEngine.Texture GetTemplateLayoutTexture(int index)
		{
			string[] array = presetTexturNames;
			if (array.Length > index)
			{
				return loader?.LoadResource<global::UnityEngine.Texture>(array[index]);
			}
			return CustomProfileUtility.DecodeCardTexture(templateData.units[index + -1].thumbnail);
		}
	}
}
