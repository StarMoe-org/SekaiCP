using System;
using Beebyte.Obfuscator;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CustomProfileCollectionCell : global::Sekai.UI.ListViewItem
	{
		public class ViewData
		{
			public string assetbundleName;
		}

		private ViewData data;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton button;

		protected global::Sekai.UI.UITextureLoader texLoader;

		public ViewData Data => data;

		public global::System.Action<global::Sekai.CustomProfileCollectionCell> OnClick { get; set; }

		protected void Awake()
		{
			button.onClick.AddListener(OnClickCell);
			texLoader = GetComponent<global::Sekai.UI.UITextureLoader>();
		}

		public void Setup(ViewData viewData, TweenRotation masterBadgeTween)
		{
			data = viewData;
			if (texLoader != null)
			{
				ViewData viewData2 = data;
				texLoader.Load(AssetBundleNames.GetCustomProfileCollectionName(viewData2.assetbundleName), data.assetbundleName);
			}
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
