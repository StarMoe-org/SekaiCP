using System;
using System.Collections.Generic;
using Sekai.CustomProfile;
using UnityEngine;

namespace Sekai
{
	public class CustomProfileFontSelectorSubWindow : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		protected FixedSizeReuseScroller scroller;

		public global::System.Action<global::Sekai.CustomProfile.MasterFont> OnClickFont;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterFont> dataList;

		private global::Sekai.CustomProfile.MasterFont currentSelectedFont;

		public void Setup(global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterFont> fontList, global::System.Action<global::Sekai.CustomProfile.MasterFont> onSelect, int selectedFontId)
		{
			OnClickFont = onSelect;
			dataList = fontList;
			currentSelectedFont = fontList.FirstOrDefault((global::Sekai.CustomProfile.MasterFont master) => master.id == selectedFontId);
			scroller.onUpdateItem.AddListener((int dataIndex, int itemIndex, global::UnityEngine.GameObject obj) =>
			{
				FontSelectorCell component = obj.GetComponent<FontSelectorCell>();
				component.OnClick = OnClickFontCell;
				component.Setup(dataList[dataIndex]);
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterFont> list2 = dataList;
				component.IsSelected = selectedFontId == list2[dataIndex].id;
			});
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterFont> list = dataList;
			scroller.Refresh(list.Count);
		}

		protected override void CloseProcess()
		{
			OnClickFont?.Invoke(currentSelectedFont);
			Close();
		}

		private void OnClickFontCell(global::Sekai.CustomProfile.MasterFont selectedFont)
		{
			OnClickFont?.Invoke(selectedFont);
			Close();
		}
	}
}
