using System;
using System.Collections.Generic;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class EditCategoryList : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsLeftTabList tabList;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.EditCategoryButton.CategoryViewData> viewDatas;

		public global::System.Action<global::Sekai.CustomProfile.ContentCategoryType> OnSelected;

		private static readonly ContentCategoryType[] DISPLAY_ORDER = new ContentCategoryType[10]
		{
			ContentCategoryType.General,
			ContentCategoryType.Background,
			ContentCategoryType.Member,
			ContentCategoryType.Honor,
			ContentCategoryType.Text,
			ContentCategoryType.Shape,
			ContentCategoryType.Collection,
			ContentCategoryType.Stamp,
			ContentCategoryType.Icon,
			ContentCategoryType.Other
		};

		public bool Interactable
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

		public void AllDeselect()
		{
			foreach (EditCategoryButton.CategoryViewData viewData in viewDatas)
			{
				viewData.IsSelected = false;
			}
			tabList.Refresh();
		}

		public void Select(ContentCategoryType type)
		{
			foreach (EditCategoryButton.CategoryViewData viewData in viewDatas)
			{
				if (viewData.Type == type)
				{
					viewData.IsSelected = true;
				}
			}
			tabList.Refresh();
		}

		public void Initialize()
		{
			viewDatas = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.EditCategoryButton.CategoryViewData>(DISPLAY_ORDER.Length);
			ContentCategoryType[] dISPLAY_ORDER = DISPLAY_ORDER;
			if (dISPLAY_ORDER.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					EditCategoryButton.CategoryViewData item = new EditCategoryButton.CategoryViewData(dISPLAY_ORDER[(nint)num]);
					viewDatas.Add(item);
					if (num + 1L >= dISPLAY_ORDER.Length)
					{
						break;
					}
					num++;
				}
			}
			tabList.OnSelectCell = (global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData selectData) =>
			{
				EditCategoryButton.CategoryViewData categoryViewData = viewDatas.FirstOrDefault((EditCategoryButton.CategoryViewData data) => data == selectData);
				Select(categoryViewData.Type);
				OnSelected(categoryViewData.Type);
			};
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.EditCategoryButton.CategoryViewData> list = viewDatas;
			tabList.Initialize(list.ToArray(), viewDatas.FirstOrDefault((EditCategoryButton.CategoryViewData data) => data.Type == ContentCategoryType.General));
			AllDeselect();
		}
	}
}
