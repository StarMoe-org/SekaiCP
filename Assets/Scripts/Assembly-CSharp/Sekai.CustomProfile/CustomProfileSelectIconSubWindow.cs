using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CP;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class CustomProfileSelectIconSubWindow : CustomProfileSelectorSubWindowBase
	{
		private enum IconViewPage
		{
			Item,
			Other
		}

		internal struct IconCellData
		{
			public int id;

			public string bundleName;

			public string fileName;

			public string viewName;
		}

		private const int DEFAULT_COLOR_ID = 23;

		private const int OTHER_ICON_PREVIEW_CHARACTER_ID = 21;

		[global::UnityEngine.SerializeField]
		private global::Sekai.FixedSizeReuseScroller scroller;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsTextSelector _tabGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsSelectorCell[] _tabCells;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject emptyRoot;

		private IconViewPage _currentPage;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.CustomProfileSelectIconSubWindow.IconCellData> cellDataList = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.CustomProfileSelectIconSubWindow.IconCellData>();

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileImageButton> instanceTable;

		private global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Texture> textureTable;

		private int _loadGeneration;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetLoader> loaders;

		public override void Setup(CustomProfileSubWindowData data)
		{
			instanceTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileImageButton>();
			textureTable = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Texture>();
			scroller.onUpdateItem.AddListener(OnUpdateItem);
			global::Sekai.UIPartsSelectorCell[] tabCells = _tabCells;
			if (tabCells == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Sekai.UIPartsTextSelector tabGroup = _tabGroup;
			IconViewPage currentPage = _currentPage;
			tabGroup.Setup(cellList: tabCells.ToList(), defaultNumber: (int)(currentPage + 1), viewCellCount: tabCells.Length);
			_tabGroup.OnSelectCell = (int page) =>
			{
				OnToggleChange(page);
			};
			OnToggleChange((int)(_currentPage + 1));
		}

		public override void Close()
		{
			StopAllCoroutines();
			_loadGeneration++;
			DisposeLoaders();
			base.Close();
		}

		private void OnToggleChange(int page)
		{
			StopAllCoroutines();
			_loadGeneration++;
			DisposeLoaders();
			textureTable.Clear();
			instanceTable.Clear();
			SaveTabScrollPosition((int)_currentPage, scroller);
			_currentPage = (IconViewPage)(page + -1);
			cellDataList = BuildCellDataList((IconViewPage)(page + -1));
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.CustomProfileSelectIconSubWindow.IconCellData> list = cellDataList;
			emptyRoot.SetActive(list.Count < 1);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.CustomProfileSelectIconSubWindow.IconCellData> list2 = cellDataList;
			scroller.Refresh(list2.Count);
			RestoreTabScrollPosition((int)_currentPage, scroller);
			StartCoroutine(LoadTextureCoroutine());
		}

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.CustomProfileSelectIconSubWindow.IconCellData> BuildCellDataList(IconViewPage page)
		{
			switch (page)
			{
			case IconViewPage.Item:
			{
				global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileMaterialResource> list2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileMaterialResources;
				if (list2 == null)
				{
					list2 = new global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileMaterialResource>();
				}
				return list2.OrderBy((global::Sekai.MasterCustomProfileMaterialResource x) => x.seq).Select((global::Sekai.MasterCustomProfileMaterialResource x) =>
				{
					int id = x.id;
					string resourceLoadVal = x.resourceLoadVal;
					string fileName = x.fileName;
					string viewName = CustomProfileUtility.BuildIconViewName(ContentType.IconItem, x.name, x.production);
					return new IconCellData
					{
						id = id,
						bundleName = resourceLoadVal,
						fileName = fileName,
						viewName = viewName
					};
				}).ToList();
			}
			default:
				return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.CustomProfileSelectIconSubWindow.IconCellData>();
			case IconViewPage.Other:
			{
				global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileUserInterfaceIconResource> list = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileUserInterfaceIconResources;
				if (list == null)
				{
					list = new global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileUserInterfaceIconResource>();
				}
				return list.OrderBy((global::Sekai.MasterCustomProfileUserInterfaceIconResource x) => x.seq).Select((global::Sekai.MasterCustomProfileUserInterfaceIconResource x) =>
				{
					int id = x.id;
					string resourceLoadVal = x.resourceLoadVal;
					string fileName = x.fileName;
					string viewName = CustomProfileUtility.BuildIconViewName(ContentType.IconOther, x.name, x.production);
					return new IconCellData
					{
						id = id,
						bundleName = resourceLoadVal,
						fileName = fileName,
						viewName = viewName
					};
				}).ToList();
			}
			}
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
			IconViewPage currentPage = _currentPage;
			profileImageButton.SetUseOriginalColor(currentPage == IconViewPage.Item);
			profileImageButton2.Refresh(dataIndex, enableButton: true);
			if (currentPage != IconViewPage.Item)
			{
				profileImageButton2.SetColor(global::Sekai.ColorUtility.GetCharacterColor(21));
			}
			if (textureTable.TryGetValue(dataIndex, out var value2))
			{
				profileImageButton2.SetTextureFitScale(value2);
			}
		}

		private void OnSelectedItem(int dataIndex)
		{
			IconCellData iconCellData = cellDataList[dataIndex];
			switch (_currentPage)
			{
			case IconViewPage.Item:
			{
				byte[] data2 = global::CP.BinarySerializer.Serialize(new GenerateImageData(iconCellData.id, iconCellData.bundleName, iconCellData.fileName, iconCellData.viewName));
				SelectContentInfo selectContentInfo2 = default;
				global::CP.SystemUtility.SafeCallback(OnSelected, new SelectContentInfo(ContentType.IconItem, data2));
				break;
			}
			case IconViewPage.Other:
			{
				byte[] data = global::CP.BinarySerializer.Serialize(new GenerateIconShapeData(iconCellData.id, 23, 1f));
				SelectContentInfo selectContentInfo = default;
				global::CP.SystemUtility.SafeCallback(OnSelected, new SelectContentInfo(ContentType.IconOther, data));
				break;
			}
			}
		}

		private global::System.Collections.IEnumerator LoadTextureCoroutine()
		{
			int generation = _loadGeneration;
			loaders = new global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetLoader>();
			int i = 0;
			int num = 0;
			while (num < cellDataList.Count)
			{
				int captureIndex;
				int index = (captureIndex = i);
				string bundleName = cellDataList[index].bundleName;
				if (!loaders.TryGetValue(bundleName, out var loader))
				{
					bool isWait = true;
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(bundleName, (global::Sekai.AssetBundleLoader _loader) =>
					{
						CustomProfileSelectIconSubWindow customProfileSelectIconSubWindow = this;
						if (generation == customProfileSelectIconSubWindow._loadGeneration)
						{
							loader = _loader;
							loaders.Add(bundleName, _loader);
							isWait = false;
						}
						else if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.ExistsInstance)
						{
							global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(_loader);
						}
					});
					while (isWait)
					{
						yield return null;
					}
				}
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.CustomProfileSelectIconSubWindow.IconCellData> list = cellDataList;
				int index2 = captureIndex;
				global::Sekai.AssetLoader assetLoader = loader;
				IconCellData iconCellData = list[index2];
				assetLoader.LoadResourceAsync<global::UnityEngine.Texture>(name: iconCellData.fileName, mb: this, onFinish: (global::UnityEngine.Texture _tex) =>
				{
					CustomProfileSelectIconSubWindow customProfileSelectIconSubWindow = this;
					if (generation == customProfileSelectIconSubWindow._loadGeneration)
					{
						global::System.Collections.Generic.List<global::Sekai.CustomProfile.CustomProfileSelectIconSubWindow.IconCellData> list2 = customProfileSelectIconSubWindow.cellDataList;
						int num3 = captureIndex;
						if (num3 < list2.Count)
						{
							customProfileSelectIconSubWindow.textureTable[num3] = _tex;
							CustomProfileSelectIconSubWindow customProfileSelectIconSubWindow2 = this;
							global::Sekai.FixedSizeReuseScroller fixedSizeReuseScroller = customProfileSelectIconSubWindow2.scroller;
							global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileImageButton> dictionary = customProfileSelectIconSubWindow2.instanceTable;
							if (dictionary == null)
							{
								throw new global::System.NullReferenceException();
							}
							int num4 = captureIndex;
							int poolCount = fixedSizeReuseScroller.PoolCount;
							int num5 = num4;
							int num6 = num4;
							int num7 = poolCount;
							int num8 = num6;
							if (dictionary.ContainsKey(num5 - num7 switch
							{
								0 => 0, 
								-1 => -num8, 
								_ => num8 / num7, 
							} * poolCount))
							{
								global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileImageButton> dictionary2 = instanceTable;
								int num9 = num4;
								int num10 = num4;
								int num11 = poolCount;
								int num12 = num10;
								if (dictionary2[num9 - num11 switch
								{
									0 => 0, 
									-1 => -num12, 
									_ => num12 / num11, 
								} * poolCount].DataIndex == captureIndex)
								{
									global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileImageButton> dictionary3 = instanceTable;
									int num13 = num4;
									int num14 = num4;
									int num15 = poolCount;
									int num16 = num14;
									dictionary3[num13 - num15 switch
									{
										0 => 0, 
										-1 => -num16, 
										_ => num16 / num15, 
									} * poolCount].SetTextureFitScale(_tex);
								}
							}
						}
					}
				});
				int num2 = i;
				i = num2 + 1;
				num = num2 + 1;
			}
		}

		private void DisposeLoaders()
		{
			if (loaders == null)
			{
				return;
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.ExistsInstance)
			{
				foreach (global::Sekai.AssetLoader value in loaders.Values)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(value);
				}
			}
			loaders.Clear();
			loaders = null;
		}
	}
}
