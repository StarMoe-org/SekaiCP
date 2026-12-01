using System;
using Beebyte.Obfuscator;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CustomProfileEffectCell : global::Sekai.UI.ListViewItem
	{
		public class ViewData
		{
			public string assetbundleName;

			public string effectName;

			public string viewName;
		}

		private ViewData data;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		private global::Sekai.UI.UITextureLoader texLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText text;

		public ViewData Data => data;

		public global::System.Action<global::Sekai.CustomProfileEffectCell> OnClick { get; set; }

		protected void Awake()
		{
			button.onClick.AddListener(OnClickCell);
			texLoader = GetComponent<global::Sekai.UI.UITextureLoader>();
		}

		public void Setup(ViewData viewData, TweenRotation masterBadgeTween)
		{
			data = viewData;
			bool flag = texLoader != null;
			text.text = viewData.viewName;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickCell()
		{
			if (data != null)
			{
				OnClick?.Invoke(this);
			}
		}
	}
}
