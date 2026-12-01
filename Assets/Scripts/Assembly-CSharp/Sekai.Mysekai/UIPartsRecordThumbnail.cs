using System;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class UIPartsRecordThumbnail : global::Sekai.UIPartsThumbnail
	{

		private readonly string _iconAssetBundleFileName = "icon_bgm_wh";

		public void Setup(global::Sekai.UserResource userResource, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null)
		{
			Setup(userResource.resourceId, onSuccess, onError);
		}

		public void Setup(int recordId, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null)
		{
			try
			{
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				Hide();
			}
		}
	}
}
