using System;
using System.Collections;
using System.Collections.Generic;
using CP;
using Sekai.LotteryGame;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai.CustomProfile
{
	public class CustomProfileSelectCollectionSubWindow : CustomProfileSelectorSubWindowBase
	{
		private readonly string COUNT_FORMAT = "×{0}";

		[global::UnityEngine.SerializeField]
		private global::Sekai.FixedSizeReuseScroller scroller;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject emptyRoot;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.UserCustomProfileResource> userResourceTable;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> masterResources;

		private global::System.Collections.Generic.Dictionary<int, (global::Sekai.CustomProfile.ProfileImageButton button, global::Sekai.UI.CustomTextMesh countText)> instanceTable;

		private global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Texture> textureTable;

		public override void Setup(CustomProfileSubWindowData data)
		{
			global::Sekai.FixedSizeReuseScroller fixedSizeReuseScroller;
			int allDataCount;
			if (data != null)
			{
				if (!data.UserResourcesTable.TryGetValue(ResourceType.collection, out var _))
				{
					fixedSizeReuseScroller = scroller;
					allDataCount = 0;
				}
				else
				{
					global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> list = data.UserResourcesTable[ResourceType.collection];
					userResourceTable = CustomProfileUtility.GetValidateRemainCollectionResources(data.UserResourcesTable[ResourceType.collection], data.Contents);
					masterResources = CustomProfileUtility.GetAllCollectionMasterData();
					int num = masterResources.RemoveAll((MasterResource x) => !userResourceTable.ContainsKey(x.id));
					masterResources.Sort((MasterResource a, MasterResource b) => a.seq - b.seq);
					instanceTable = new global::System.Collections.Generic.Dictionary<int, (global::Sekai.CustomProfile.ProfileImageButton, global::Sekai.UI.CustomTextMesh)>(list.Count);
					textureTable = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Texture>(list.Count);
					scroller.onUpdateItem.AddListener(OnUpdateItem);
					global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> list2 = masterResources;
					fixedSizeReuseScroller = scroller;
					allDataCount = list2.Count;
				}
			}
			else
			{
				fixedSizeReuseScroller = scroller;
				allDataCount = 0;
			}
			fixedSizeReuseScroller.Refresh(allDataCount);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> list3 = masterResources;
			emptyRoot.SetActive(list3.Count < 1);
			global::UnityEngine.Coroutine coroutine = StartCoroutine(LoadCoroutine());
		}

		public override void Close()
		{
			StopAllCoroutines();
			base.Close();
		}

		private void OnUpdateItem(int dataIndex, int itemIndex, global::UnityEngine.GameObject instance)
		{
			(ProfileImageButton, global::Sekai.UI.CustomTextMesh) tuple;
			if (instanceTable.TryGetValue(itemIndex, out (ProfileImageButton, global::Sekai.UI.CustomTextMesh) value))
			{
				tuple = value;
			}
			else
			{
				ProfileImageButton component = instance.GetComponent<ProfileImageButton>();
				global::Sekai.UI.CustomTextMesh componentInChildren = instance.GetComponentInChildren<global::Sekai.UI.CustomTextMesh>();
				global::System.Collections.Generic.Dictionary<int, (global::Sekai.CustomProfile.ProfileImageButton, global::Sekai.UI.CustomTextMesh)> dictionary = instanceTable;
				(ProfileImageButton, global::Sekai.UI.CustomTextMesh) tuple2 = default;
				dictionary.Add(itemIndex, (component, componentInChildren));
				(ProfileImageButton, global::Sekai.UI.CustomTextMesh) tuple3 = instanceTable[itemIndex];
				global::System.Action<int> onSelected = OnSelectedItem;
				tuple3.Item1.OnSelected = onSelected;
				tuple = instanceTable[itemIndex];
			}
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> list = masterResources;
			UserCustomProfileResource userCustomProfileResource = userResourceTable[list[dataIndex].id];
			int quantity = userCustomProfileResource.quantity;
			global::UnityEngine.Color color = global::Sekai.PaletteUtility.GetColor((global::uPalette.Generated.ColorEntry)((((quantity < 1) ? 1 : 0) & 1) << 2));
			instanceTable[itemIndex].countText.color = color;
			(ProfileImageButton, global::Sekai.UI.CustomTextMesh) tuple4 = instanceTable[itemIndex];
			int quantity2 = userCustomProfileResource.quantity;
			string text = string.Format(COUNT_FORMAT, quantity2 & ~((int)((uint)quantity2 >> 31 << 31) >> 31));
			tuple4.Item2.text = text;
			tuple.Item1.Refresh(dataIndex, quantity > 0);
			tuple.Item1.EnableButton = true;
			if (textureTable.TryGetValue(dataIndex, out var value2))
			{
				tuple.Item1.SetTexture(value2);
			}
			ResourceCollectionType resourceCollectionType = masterResources[dataIndex].ResourceCollectionType;
			tuple.Item1.PlaySeType = ((resourceCollectionType != ResourceCollectionType.none) ? global::Sekai.UI.SeType.Decide : global::Sekai.UI.SeType.Other);
		}

		private void OnSelectedItem(int dataIndex)
		{
			MasterResource masterResource = masterResources[dataIndex];
			MasterResource masterResource2 = masterResource;
			if (userResourceTable[masterResource2.id].quantity > 0)
			{
				ResourceCollectionType resourceCollectionType = masterResource.ResourceCollectionType;
				MasterResource masterResource3 = masterResource;
				if (resourceCollectionType == ResourceCollectionType.omikuji)
				{
					CustomProfileUtility.OpenSelectOmikujiDaialog(global::Sekai.LotteryGame.LotteryGameUtility.GetUserOmikujis(masterResource3.groupId), (global::Sekai.LotteryGame.MasterOmikuji _selected) =>
					{
						OnCreateItem(masterResource, _selected.id);
					}, () =>
					{
					});
				}
				else
				{
					OnCreateItem(masterResource3, 0);
				}
			}
			else
			{
				CustomProfileUtility.OpenCollectionUseLimitDialog(null);
			}
		}

		private void OnCreateItem(MasterResource masterResource, int targetId)
		{
			OnSelected(BuildData(masterResource.id, masterResource.ResourceCollectionType, targetId));
		}

		private SelectContentInfo BuildData(int dataId, ResourceCollectionType collectionType, int targetId)
		{
			byte[] data = global::CP.BinarySerializer.Serialize(new GenerateCollectionData(dataId, targetId));
			SelectContentInfo selectContentInfo = default;
			return new SelectContentInfo(ContentType.Collection, collectionType, data);
		}

		private global::System.Collections.IEnumerator LoadCoroutine()
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetLoader> loaders = new global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetLoader>();
			int i = 0;
			int num = 0;
			while (num < masterResources.Count)
			{
				string bundleName = global::Sekai.AssetBundleNames.GetCustomProfileCollectionThumbnailName();
				string loadFileName = masterResources[i].fileName;
				if (masterResources[i].ResourceCollectionType == ResourceCollectionType.omikuji)
				{
					loadFileName = "omikuji_tmb";
					bundleName = masterResources[i].resourceLoadVal;
				}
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
				bool isLoading = true;
				int captureIndex = i;
				loader.LoadResourceAsync(loadFileName, this, (global::UnityEngine.Texture _tex) =>
				{
					textureTable.Add(captureIndex, _tex);
					CustomProfileSelectCollectionSubWindow customProfileSelectCollectionSubWindow = this;
					global::Sekai.FixedSizeReuseScroller fixedSizeReuseScroller = customProfileSelectCollectionSubWindow.scroller;
					global::System.Collections.Generic.Dictionary<int, (global::Sekai.CustomProfile.ProfileImageButton, global::Sekai.UI.CustomTextMesh)> dictionary = customProfileSelectCollectionSubWindow.instanceTable;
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
						global::System.Collections.Generic.Dictionary<int, (global::Sekai.CustomProfile.ProfileImageButton button, global::Sekai.UI.CustomTextMesh countText)> dictionary2 = instanceTable;
						int num8 = num3;
						int num9 = num3;
						int num10 = poolCount;
						int num11 = num9;
						int dataIndex = dictionary2[num8 - num10 switch
						{
							0 => 0, 
							-1 => -num11, 
							_ => num11 / num10, 
						} * poolCount].button.DataIndex;
						if (dataIndex != captureIndex)
						{
							isLoading = false;
							return;
						}
						CustomProfileSelectCollectionSubWindow customProfileSelectCollectionSubWindow2 = this;
						global::System.Collections.Generic.Dictionary<int, (global::Sekai.CustomProfile.ProfileImageButton button, global::Sekai.UI.CustomTextMesh countText)> dictionary3 = customProfileSelectCollectionSubWindow2.instanceTable;
						int num12 = num3;
						int num13 = num3;
						int num14 = poolCount;
						int num15 = num13;
						global::UnityEngine.GameObject instance = dictionary3[num12 - num14 switch
						{
							0 => 0, 
							-1 => -num15, 
							_ => num15 / num14, 
						} * poolCount].button.gameObject;
						int num16 = num3;
						int num17 = num3;
						int num18 = poolCount;
						int num19 = num17;
						customProfileSelectCollectionSubWindow2.OnUpdateItem(dataIndex, num16 - num18 switch
						{
							0 => 0, 
							-1 => -num19, 
							_ => num19 / num18, 
						} * poolCount, instance);
						global::System.Collections.Generic.Dictionary<int, (global::Sekai.CustomProfile.ProfileImageButton button, global::Sekai.UI.CustomTextMesh countText)> dictionary4 = instanceTable;
						int num20 = num3;
						int num21 = num3;
						int num22 = poolCount;
						int num23 = num21;
						dictionary4[num20 - num22 switch
						{
							0 => 0, 
							-1 => -num23, 
							_ => num23 / num22, 
						} * poolCount].button.SetTexture(_tex);
					}
					isLoading = false;
				});
				while (isLoading)
				{
					yield return null;
				}
				int num2 = i;
				i = num2 + 1;
				num = num2 + 1;
			}
		}
	}
}
