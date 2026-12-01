using System;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class CollectionCustomPrefabContentView : ProfileContentViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsLoadingCircle loadingCircle;

		public override ContentType Type => ContentType.Collection;

		public override float Alpha
		{
			get
			{
				return canvasGroup.alpha;
			}
			set
			{
				canvasGroup.alpha = value;
			}
		}

		public override bool Editable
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

		public override bool Duplicatable => true;

		public GenerateCollectionData CollectionData { get; private set; }

		public global::UnityEngine.GameObject Target { get; private set; }

		public override bool IsLoadResource => loadingCircle.gameObject.activeSelf;

		public async void RefreshAsync(GenerateCollectionData collectionData, MasterResource masterResource, global::System.Action<global::UnityEngine.GameObject> onLoadedObject)
		{
			CollectionData = collectionData;
			if (masterResource.ResourceLoadType != ResourceLoadType.assetbundle)
			{
				global::CP.LogUtility.LogError($"CollectionCustomPrefabContentViewではサポートされていないロードタイプです [{masterResource.ResourceLoadType}]");
				return;
			}
			loadingCircle.gameObject.SetActive(value: true);
			global::Sekai.AssetBundleLoader loader = null;
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(masterResource.resourceLoadVal, (global::Sekai.AssetBundleLoader _loader) =>
			{
				loader = _loader;
			});
			while (loader == null)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			await global::Cysharp.Threading.Tasks.UniTask.Delay(250);
			MasterResource masterResource2 = masterResource;
			string fullAssetName = loader.GetFullAssetName(masterResource2.fileName);
			bool finishLoad = false;
			loader.LoadResourceAsync(fullAssetName, (global::UnityEngine.GameObject _prefab) =>
			{
				CollectionCustomPrefabContentView collectionCustomPrefabContentView = this;
				collectionCustomPrefabContentView.Target = UnityEngine.Object.Instantiate(_prefab, collectionCustomPrefabContentView.transform);
				RectTransform.sizeDelta = (Target.transform as global::UnityEngine.RectTransform).sizeDelta;
				CollectionCustomPrefabContentView collectionCustomPrefabContentView2 = this;
				onLoadedObject(collectionCustomPrefabContentView2.Target);
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(masterResource.resourceLoadVal);
				finishLoad = true;
			});
			while (!finishLoad)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			Target.gameObject.SetActive(value: false);
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			Target.gameObject.SetActive(value: true);
			loadingCircle.gameObject.SetActive(value: false);
		}
	}
}
