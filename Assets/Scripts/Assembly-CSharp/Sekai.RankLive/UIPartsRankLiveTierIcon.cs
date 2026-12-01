using System;
using System.Collections;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.RankLive
{
	public class UIPartsRankLiveTierIcon : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage backGroundImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage tierImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.AssetBundleNames.Size size;

		private global::System.Collections.IEnumerator loadHandle;

		private global::Sekai.MasterRankMatchSeason seasonMaster;

		private global::Sekai.MasterRankMatchTier tierMaster;

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(global::Sekai.MasterRankMatchTier tierMaster, global::Sekai.MasterRankMatchSeason seasonMaster = null)
		{
			try
			{
				gameObject.SetActive(value: false);
				this.tierMaster = tierMaster;
				this.seasonMaster = seasonMaster;
				if (this.tierMaster != null)
				{
					KillIfLoading();
					loadHandle = LoadAsync(tierMaster);
					global::UnityEngine.Coroutine coroutine = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(loadHandle);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void KillIfLoading()
		{
			if (loadHandle != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StopCoroutine(loadHandle);
			}
			loadHandle = null;
		}

		public void Release()
		{
			KillIfLoading();
			UnityEngine.Object.Destroy(gameObject);
		}

		private global::System.Collections.IEnumerator LoadAsync(global::Sekai.MasterRankMatchTier master)
		{
			int loadCount = 0;
			if (master != null)
			{
				loadCount = 1;
				string bundleName = ((size != global::Sekai.AssetBundleNames.Size.M) ? global::Sekai.AssetBundleNames.GetRankLiveTierIconName(master.tierAssetbundleName) : global::Sekai.AssetBundleNames.GetRankLiveGradeIconName(master.gradeAssetbundleName));
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(bundleName, (global::Sekai.AssetBundleLoader _loader) =>
				{
					if (_loader != null)
					{
						global::Sekai.AssetBundleResource assetBundleResource = _loader.AssetBundleResource;
						if (assetBundleResource == null)
						{
							loadCount += -1;
							return;
						}
						string[] allAssetNames = assetBundleResource.Bundle.GetAllAssetNames();
						UIPartsRankLiveTierIcon uIPartsRankLiveTierIcon = this;
						global::Sekai.AssetBundleNames.Size size = uIPartsRankLiveTierIcon.size;
						global::Sekai.UI.CustomRawImage customRawImage = uIPartsRankLiveTierIcon.tierImage;
						global::UnityEngine.Texture texture;
						if (size == global::Sekai.AssetBundleNames.Size.M)
						{
							texture = _loader.LoadResource<global::UnityEngine.Texture>("main");
						}
						else
						{
							global::Sekai.AssetBundleResource assetBundleResource2 = _loader.AssetBundleResource;
							if (assetBundleResource2 == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (allAssetNames.Length == 0)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::UnityEngine.AssetBundle bundle = assetBundleResource2.Bundle;
							if (bundle is null)
							{
								throw new global::System.NullReferenceException();
							}
							texture = bundle.LoadAsset<global::UnityEngine.Texture>(allAssetNames[0]);
						}
						customRawImage.texture = texture;
						global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(_loader);
					}
					loadCount += -1;
				});
				if (backGroundImage != null)
				{
					loadCount++;
					string rankLiveGradeBackgroundName = global::Sekai.AssetBundleNames.GetRankLiveGradeBackgroundName(seasonMaster.assetbundleName);
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(rankLiveGradeBackgroundName, (global::Sekai.AssetBundleLoader _loader) =>
					{
						if (_loader != null)
						{
							backGroundImage.texture = _loader.LoadResource<global::UnityEngine.Texture>("bg");
							global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(_loader, unloadLoadedAssets: false);
							loadCount += -1;
						}
					});
				}
			}
			else
			{
				tierImage?.gameObject.SetActive(value: false);
				backGroundImage?.gameObject.SetActive(value: false);
			}
			while (loadCount > 0)
			{
				yield return null;
			}
			gameObject.SetActive(value: true);
			loadHandle = null;
		}
	}
}
