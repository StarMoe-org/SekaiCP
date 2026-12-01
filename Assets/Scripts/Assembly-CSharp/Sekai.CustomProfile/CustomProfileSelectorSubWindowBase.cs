using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public abstract class CustomProfileSelectorSubWindowBase : global::Sekai.SubWindowDialog
	{
		private global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Vector2> tabScrollPositionCache = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Vector2>();

		public global::System.Action<global::Sekai.CustomProfile.SelectContentInfo> OnSelected { get; set; }

		public abstract void Setup(CustomProfileSubWindowData data);

		protected void SaveTabScrollPosition(int tabKey, global::Sekai.FixedSizeReuseScroller scroller)
		{
			tabScrollPositionCache[tabKey] = scroller.GetScrollPosition();
		}

		protected void RestoreTabScrollPosition(int tabKey, global::Sekai.FixedSizeReuseScroller scroller)
		{
			if (tabScrollPositionCache.TryGetValue(tabKey, out var value))
			{
				scroller.SetScrollPosition(value);
			}
		}

		protected void ClearTabScrollPositionCache()
		{
			tabScrollPositionCache.Clear();
		}

		protected override void CloseProcess()
		{
			OnSelected?.Invoke(default);
		}
	}
}
