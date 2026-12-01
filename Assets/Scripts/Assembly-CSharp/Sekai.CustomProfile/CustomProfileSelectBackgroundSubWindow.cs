using System;
using System.Collections;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class CustomProfileSelectBackgroundSubWindow : CustomProfileSelectorSubWindowBase
	{
		internal enum TabIndex
		{
			General,
			Story
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.FixedSizeReuseScroller scroller;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject emptyRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsTabGroup tabGroup;

		private global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.CustomProfileSelectBackgroundSubWindow.TabIndex, global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>> resourceTable;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileImageButton> instanceTable;

		private global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.CustomProfileSelectBackgroundSubWindow.TabIndex, global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageContentView>> placedTable;

		private global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.CustomProfileSelectBackgroundSubWindow.TabIndex, global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Texture>> textureTable;

		private TabIndex selectedTab;

		public override void Setup(CustomProfileSubWindowData data)
		{
			resourceTable = new global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.CustomProfileSelectBackgroundSubWindow.TabIndex, global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>>();
			resourceTable.Add(TabIndex.General, CustomProfileUtility.GetAllGeneralBackgroundMasterData());
			resourceTable.Add(TabIndex.Story, CustomProfileUtility.GetAllStoryBackgroundMasterData());
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.CustomProfile.CustomProfileSelectBackgroundSubWindow.TabIndex, global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>> item in resourceTable)
			{
				global::System.Comparison<global::Sekai.CustomProfile.MasterResource> comparison = (MasterResource a, MasterResource b) => a.seq - b.seq;
				item.Value.Sort(comparison);
			}
			textureTable = new global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.CustomProfileSelectBackgroundSubWindow.TabIndex, global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Texture>>(2);
			placedTable = new global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.CustomProfileSelectBackgroundSubWindow.TabIndex, global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageContentView>>();
			int count = data.Contents.Count;
			placedTable.Add(TabIndex.General, new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageContentView>(count));
			int count2 = data.Contents.Count;
			placedTable.Add(TabIndex.Story, new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageContentView>(count2));
			instanceTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileImageButton>();
			foreach (ProfileContentViewBase content in data.Contents)
			{
				if (content.IsValid)
				{
					switch (content.Type)
					{
					case ContentType.StoryBackground:
						placedTable[TabIndex.Story].Add(content as ImageContentView);
						break;
					case ContentType.GeneralBackground:
						placedTable[TabIndex.General].Add(content as ImageContentView);
						break;
					}
				}
			}
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> contents = data.Contents;
			for (int num = 0; num < contents.Count; contents = data.Contents, num++)
			{
				if (!contents[num].IsValid)
				{
					continue;
				}
				ContentType type = data.Contents[num].Type;
				global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.CustomProfileSelectBackgroundSubWindow.TabIndex, global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageContentView>> dictionary;
				TabIndex key;
				if (type != ContentType.StoryBackground)
				{
					if (type != ContentType.GeneralBackground)
					{
						continue;
					}
					dictionary = placedTable;
					key = TabIndex.General;
				}
				else
				{
					dictionary = placedTable;
					key = TabIndex.Story;
				}
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageContentView> list = dictionary[key];
				ProfileContentViewBase profileContentViewBase = data.Contents[num];
				list.Add((profileContentViewBase is null || !(profileContentViewBase is ImageContentView)) ? null : (profileContentViewBase as ImageContentView));
			}
			global::UnityEngine.Coroutine coroutine = StartCoroutine(LoadTextureCoroutine(TabIndex.General));
			global::UnityEngine.Coroutine coroutine2 = StartCoroutine(LoadTextureCoroutine(TabIndex.Story));
			scroller.onUpdateItem.RemoveAllListeners();
			scroller.onUpdateItem.AddListener(OnUpdateItem);
			tabGroup.Setup((int)selectedTab);
			OnToggleChange((int)selectedTab);
			tabGroup.OnSelectCell = (int _index) =>
			{
				OnToggleChange(_index);
			};
		}

		private void OnToggleChange(int index)
		{
			SaveTabScrollPosition((int)selectedTab, scroller);
			global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.CustomProfileSelectBackgroundSubWindow.TabIndex, global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>> dictionary = resourceTable;
			selectedTab = (TabIndex)index;
			scroller.Refresh(dictionary[(TabIndex)index].Count);
			RestoreTabScrollPosition((int)selectedTab, scroller);
			global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.CustomProfileSelectBackgroundSubWindow.TabIndex, global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>> dictionary2 = resourceTable;
			TabIndex key = selectedTab;
			emptyRoot.SetActive(dictionary2[key].Count < 1);
		}

		public override void Close()
		{
			StopAllCoroutines();
			base.Close();
		}

		private void OnUpdateItem(int dataIndex, int itemIndex, global::UnityEngine.GameObject instance)
		{
			ProfileImageButton profileImageButton;
			if (instanceTable.TryGetValue(itemIndex, out var value))
			{
				profileImageButton = value;
			}
			else
			{
				instanceTable.Add(itemIndex, instance.GetComponent<ProfileImageButton>());
				instanceTable[itemIndex].OnSelected = OnSelectedItem;
				profileImageButton = instanceTable[itemIndex];
			}
			profileImageButton.Refresh(dataIndex, (uint)placedTable[selectedTab].FindIndex((ImageContentView x) =>
			{
				CustomProfileSelectBackgroundSubWindow customProfileSelectBackgroundSubWindow = this;
				global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.CustomProfileSelectBackgroundSubWindow.TabIndex, global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>> dictionary = customProfileSelectBackgroundSubWindow.resourceTable;
				TabIndex key = customProfileSelectBackgroundSubWindow.selectedTab;
				return x.DataId == dictionary[key][dataIndex].id;
			}) >> 31 != 0);
			if (textureTable.ContainsKey(selectedTab) && textureTable[selectedTab].TryGetValue(dataIndex, out var value2))
			{
				profileImageButton.SetTextureFitScale(value2);
			}
		}

		private void OnSelectedItem(int dataIndex)
		{
			MasterResource masterResource = resourceTable[selectedTab][dataIndex];
			TabIndex targetTab = selectedTab;
			int id = masterResource.id;
			string resourceLoadVal = masterResource.resourceLoadVal;
			string fileName = masterResource.fileName;
			string viewName = masterResource.name;
			OnSelected(this.BuildData(targetTab, id, resourceLoadVal, fileName, viewName));
		}

		private SelectContentInfo BuildData(TabIndex targetTab, int dataId, string assetBundleName, string fileName, string viewName)
		{
			byte[] data = global::CP.BinarySerializer.Serialize(new GenerateImageData(dataId, assetBundleName, fileName, viewName));
			SelectContentInfo result = default;
			result = new SelectContentInfo((targetTab == TabIndex.Story) ? ContentType.StoryBackground : ContentType.GeneralBackground, data);
			return result;
		}

		private global::System.Collections.IEnumerator LoadTextureCoroutine(TabIndex loadTarget)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetLoader> loaders = new global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetLoader>();
			int resourceIndex = 0;
			int num = 0;
			while (num < resourceTable[loadTarget].Count)
			{
				int captureIndex = resourceIndex;
				string bundleName = resourceTable[loadTarget][resourceIndex].resourceLoadVal;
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
				global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.CustomProfileSelectBackgroundSubWindow.TabIndex, global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>> dictionary = resourceTable;
				TabIndex key = loadTarget;
				loader.LoadResourceAsync(dictionary[key][resourceIndex].fileName, this, (global::UnityEngine.Texture _tex) =>
				{
					if (!textureTable.TryGetValue(loadTarget, out var _))
					{
						CustomProfileSelectBackgroundSubWindow customProfileSelectBackgroundSubWindow = this;
						global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.CustomProfileSelectBackgroundSubWindow.TabIndex, global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>> dictionary2 = customProfileSelectBackgroundSubWindow.resourceTable;
						TabIndex key2 = loadTarget;
						customProfileSelectBackgroundSubWindow.textureTable.Add(key2, new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Texture>(dictionary2[key2].Count));
					}
					textureTable[loadTarget].Add(captureIndex, _tex);
					CustomProfileSelectBackgroundSubWindow customProfileSelectBackgroundSubWindow2 = this;
					if (customProfileSelectBackgroundSubWindow2.selectedTab == loadTarget)
					{
						global::Sekai.FixedSizeReuseScroller fixedSizeReuseScroller = customProfileSelectBackgroundSubWindow2.scroller;
						global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileImageButton> dictionary3 = customProfileSelectBackgroundSubWindow2.instanceTable;
						if (dictionary3 == null)
						{
							throw new global::System.NullReferenceException();
						}
						int num3 = captureIndex;
						int poolCount = fixedSizeReuseScroller.PoolCount;
						int num4 = num3;
						int num5 = num3;
						int num6 = poolCount;
						int num7 = num5;
						if (dictionary3.ContainsKey(num4 - num6 switch
						{
							0 => 0, 
							-1 => -num7, 
							_ => num7 / num6, 
						} * poolCount))
						{
							global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileImageButton> dictionary4 = instanceTable;
							int num8 = num3;
							int num9 = num3;
							int num10 = poolCount;
							int num11 = num9;
							if (dictionary4[num8 - num10 switch
							{
								0 => 0, 
								-1 => -num11, 
								_ => num11 / num10, 
							} * poolCount].DataIndex == captureIndex)
							{
								global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileImageButton> dictionary5 = instanceTable;
								int num12 = num3;
								int num13 = num3;
								int num14 = poolCount;
								int num15 = num13;
								dictionary5[num12 - num14 switch
								{
									0 => 0, 
									-1 => -num15, 
									_ => num15 / num14, 
								} * poolCount].SetTextureFitScale(_tex);
							}
						}
					}
				});
				int num2 = resourceIndex;
				resourceIndex = num2 + 1;
				num = num2 + 1;
			}
		}
	}
}
