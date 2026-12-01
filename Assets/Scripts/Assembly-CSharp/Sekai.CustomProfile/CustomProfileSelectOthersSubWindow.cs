using System;
using System.Collections;
using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class CustomProfileSelectOthersSubWindow : CustomProfileSelectorSubWindowBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.FixedSizeReuseScroller scroller;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject emptyRoot;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> resources;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileImageButton> instanceTable;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageContentView> placedList;

		private global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Texture> textureTable;

		public override void Setup(CustomProfileSubWindowData data)
		{
			resources = CustomProfileUtility.GetAllOtherMasterData();
			instanceTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileImageButton>();
			textureTable = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Texture>(resources.Count);
			placedList = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageContentView>(data.Contents.Count);
			foreach (ProfileContentViewBase content in data.Contents)
			{
				if (content.Type == ContentType.Other && content.IsValid)
				{
					placedList.Add(content as ImageContentView);
				}
			}
			scroller.Refresh(0);
			resources.Sort((MasterResource a, MasterResource b) => a.seq - b.seq);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> list = resources;
			emptyRoot.SetActive(list.Count < 1);
			scroller.onUpdateItem.AddListener(OnUpdateItem);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> list2 = resources;
			scroller.Refresh(list2.Count, resetContentPosition: false);
			global::UnityEngine.Coroutine coroutine = StartCoroutine(LoadTextureCoroutine());
		}

		public override void Close()
		{
			StopAllCoroutines();
			base.Close();
		}

		private void OnUpdateItem(int dataIndex, int itemIndex, global::UnityEngine.GameObject instance)
		{
			ProfileImageButton profileImageButton;
			ProfileImageButton profileImageButton2;
			if (instanceTable.TryGetValue(itemIndex, out var value))
			{
				profileImageButton = value;
				profileImageButton2 = value;
			}
			else
			{
				instanceTable.Add(itemIndex, instance.GetComponent<ProfileImageButton>());
				instanceTable[itemIndex].OnSelected = OnSelectedItem;
				profileImageButton = instanceTable[itemIndex];
				profileImageButton2 = profileImageButton;
			}
			profileImageButton.Refresh(dataIndex, enableButton: true);
			if (textureTable.TryGetValue(dataIndex, out var value2))
			{
				profileImageButton2.SetTextureFitScale(value2);
			}
		}

		private void OnSelectedItem(int dataIndex)
		{
			MasterResource masterResource = resources[dataIndex];
			int id = masterResource.id;
			string resourceLoadVal = masterResource.resourceLoadVal;
			string fileName = masterResource.fileName;
			string viewName = masterResource.name;
			OnSelected(this.BuildData(id, resourceLoadVal, fileName, viewName));
		}

		private SelectContentInfo BuildData(int dataId, string assetBundleName, string fileName, string viewName)
		{
			byte[] data = global::CP.BinarySerializer.Serialize(new GenerateImageData(dataId, assetBundleName, fileName, viewName));
			SelectContentInfo selectContentInfo = default;
			return new SelectContentInfo(ContentType.Other, data);
		}

		private global::System.Collections.IEnumerator LoadTextureCoroutine()
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetLoader> loaders = new global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetLoader>();
			int i = 0;
			int num = 0;
			while (num < resources.Count)
			{
				int captureIndex;
				int index = (captureIndex = i);
				string bundleName = resources[index].resourceLoadVal;
				if (!loaders.TryGetValue(bundleName, out var loader))
				{
					bool isWait = true;
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(bundleName, (global::Sekai.AssetBundleLoader _loader) =>
					{
						loader = _loader;
						loaders.Add(bundleName, _loader);
						isWait = false;
					});
					while (isWait)
					{
						yield return null;
					}
				}
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> list = resources;
				loader.LoadResourceAsync(list[i].fileName, this, (global::UnityEngine.Texture _tex) =>
				{
					textureTable.Add(captureIndex, _tex);
					CustomProfileSelectOthersSubWindow customProfileSelectOthersSubWindow = this;
					global::Sekai.FixedSizeReuseScroller fixedSizeReuseScroller = customProfileSelectOthersSubWindow.scroller;
					global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileImageButton> dictionary = customProfileSelectOthersSubWindow.instanceTable;
					if (dictionary == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num3 = captureIndex;
					int poolCount = fixedSizeReuseScroller.PoolCount;
					int num4 = num3;
					int num5 = num3;
					int num6 = poolCount;
					int num7 = num5;
					if (dictionary.ContainsKey(num4 - num6 switch
					{
						0 => 0, 
						-1 => -num7, 
						_ => num7 / num6, 
					} * poolCount))
					{
						global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileImageButton> dictionary2 = instanceTable;
						int num8 = num3;
						int num9 = num3;
						int num10 = poolCount;
						int num11 = num9;
						if (dictionary2[num8 - num10 switch
						{
							0 => 0, 
							-1 => -num11, 
							_ => num11 / num10, 
						} * poolCount].DataIndex == captureIndex)
						{
							global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileImageButton> dictionary3 = instanceTable;
							int num12 = num3;
							int num13 = num3;
							int num14 = poolCount;
							int num15 = num13;
							dictionary3[num12 - num14 switch
							{
								0 => 0, 
								-1 => -num15, 
								_ => num15 / num14, 
							} * poolCount].SetTextureFitScale(_tex);
						}
					}
				});
				int num2 = i;
				i = num2 + 1;
				num = num2 + 1;
			}
		}
	}
}
