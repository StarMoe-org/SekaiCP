using System;
using System.Collections.Generic;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai.CustomProfile
{
	public class EditCategoryButton : global::Sekai.UI.UIPartsLeftTabListCellBase
	{
		public class CategoryViewData : global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData
		{
			public ContentCategoryType Type { get; private set; }

			public CategoryViewData(ContentCategoryType type)
			{
				Type = type;
			}
		}

		[global::System.SerializableAttribute]
		internal class PairInfo
		{
			public ContentCategoryType type;

			public global::Sekai.UI.CustomImage image;
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage deselectedBack;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage selectedBack;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton __resekai_button_93356;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh nameText;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.EditCategoryButton.PairInfo> iconPairs;

		private PairInfo activeIconInfo;

		protected override void SetSelected(bool isSelect)
		{
			if (activeIconInfo != null)
			{
				global::UnityEngine.Color color = global::Sekai.PaletteUtility.GetColor((!isSelect) ? global::uPalette.Generated.ColorEntry.base_wh : global::uPalette.Generated.ColorEntry.base_dbl);
				activeIconInfo.image.color = color;
				global::UnityEngine.Color color2 = global::Sekai.PaletteUtility.GetColor(isSelect ? global::uPalette.Generated.ColorEntry.base_gn : global::uPalette.Generated.ColorEntry.base_wh);
				nameText.color = color2;
				deselectedBack.SetActive(!isSelect);
				selectedBack.SetActive(isSelect);
			}
		}

		protected override void SetView()
		{
			global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData = base.viewData;
			if (viewData != null && viewData is CategoryViewData)
			{
				Refresh(viewData as CategoryViewData);
			}
		}

		private void Refresh(CategoryViewData data)
		{
			int num = iconPairs.FindIndex((PairInfo x) =>
			{
				CategoryViewData categoryViewData = data;
				return x.type == categoryViewData.Type;
			});
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.EditCategoryButton.PairInfo> list = iconPairs;
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				list[num2].image.gameObject.SetActive(num == num2);
				if (num == num2)
				{
					activeIconInfo = iconPairs[num];
				}
				list = iconPairs;
			}
			SetSelected(data.IsSelected);
			ContentCategoryType type = data.Type;
			nameText.SetText(GetCategoryName(type));
		}

		private string GetCategoryName(ContentCategoryType type)
		{
			return global::Sekai.WordingManager.Get(((uint)(type + -1) > 9u) ? "" : (type switch
			{
				ContentCategoryType.General => "WORD_PROFILE", 
				ContentCategoryType.Background => "WORD_BACKGROUND", 
				ContentCategoryType.Member => "WORD_MEMBER", 
				ContentCategoryType.Honor => "WORD_HONOR", 
				ContentCategoryType.Text => "WORD_TEXT_NAME", 
				ContentCategoryType.Shape => "WORD_SHAPE", 
				ContentCategoryType.Collection => "WORD_COLLECTION", 
				ContentCategoryType.Stamp => "WORD_STAMP", 
				ContentCategoryType.Other => "WORD_OTHER", 
				_ => "WORD_ICON", 
			}));
		}

		private void Awake()
		{
			__resekai_button_93356.onClick.AddListener(() =>
			{
				if (activeIconInfo != null)
				{
					SetSelected(isSelect: true);
				}
			});
		}
	}
}
