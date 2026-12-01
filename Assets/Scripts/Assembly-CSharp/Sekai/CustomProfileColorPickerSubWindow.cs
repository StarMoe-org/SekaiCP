using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CustomProfileColorPickerSubWindow : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		protected FixedSizeReuseScroller scroller;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh title;

		public global::System.Action<global::UnityEngine.Color> OnClickColor;

		private global::System.Collections.Generic.List<global::UnityEngine.Color> dataList;

		private global::UnityEngine.Color currentSelectedColor;

		public void Setup(global::UnityEngine.Color[] colorList, global::System.Action<global::UnityEngine.Color> onSelect, string title, global::UnityEngine.Color selectedColor)
		{
			this.title.SetText(title);
			OnClickColor = onSelect;
			dataList = colorList.ToList();
			global::UnityEngine.Color color = selectedColor;
			FixedSizeReuseScroller fixedSizeReuseScroller = scroller;
			currentSelectedColor = color;
			fixedSizeReuseScroller.onUpdateItem.AddListener((int dataIndex, int itemIndex, global::UnityEngine.GameObject obj) =>
			{
				global::UnityEngine.Color color2 = default;
				ColorPickerCell component = obj.GetComponent<ColorPickerCell>();
				component.OnClick = OnClickColorCell;
				component.Setup(dataList[dataIndex]);
				global::System.Collections.Generic.List<global::UnityEngine.Color> list2 = dataList;
				float r = selectedColor.r;
				float g = selectedColor.g;
				float b = selectedColor.b;
				float a = selectedColor.a;
				color2 = list2[dataIndex];
				component.IsSelected = (a - color2.a) * (a - color2.a) + ((b - color2.b) * (b - color2.b) + ((r - color2.r) * (r - color2.r) + (g - color2.g) * (g - color2.g))) < 9.9999994E-11f;
			});
			global::System.Collections.Generic.List<global::UnityEngine.Color> list = dataList;
			scroller.Refresh(list.Count);
			int num = dataList.FindIndex((global::UnityEngine.Color color2) =>
			{
				float r = selectedColor.r;
				float g = selectedColor.g;
				float b = selectedColor.b;
				float a = selectedColor.a;
				return (color2.a - a) * (color2.a - a) + ((color2.b - b) * (color2.b - b) + ((color2.r - r) * (color2.r - r) + (color2.g - g) * (color2.g - g))) < 9.9999994E-11f;
			});
			FixedSizeReuseScroller fixedSizeReuseScroller2 = scroller;
			int count = dataList.Count;
			float x = global::UnityEngine.Vector2.right.x;
			float y = global::UnityEngine.Vector2.right.y;
			fixedSizeReuseScroller2.NormalzeScrollPosition = new global::UnityEngine.Vector2
			{
				x = (float)num / (float)(count + -1) * x,
				y = (float)num / (float)(count + -1) * y
			};
		}

		protected override void CloseProcess()
		{
			OnClickColor?.Invoke(currentSelectedColor);
			Close();
		}

		private void OnClickColorCell(global::UnityEngine.Color selectedColor)
		{
			OnClickColor?.Invoke(selectedColor);
			Close();
		}
	}
}
