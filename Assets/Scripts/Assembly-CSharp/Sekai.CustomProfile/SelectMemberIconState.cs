using System;
using System.Collections;
using System.Collections.Generic;
using CP;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class SelectMemberIconState : global::Sekai.FSM.IState
	{
		private CustomProfileSelectMemberSubWindow owner;

		private global::Sekai.FixedSizeReuseScroller scrollView;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileImageButton> instanceTable;

		private global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Texture> textureTable;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageContentView> placedList;

		private global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileCharacterIconResource> resources;

		private int loadGeneration;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetLoader> loaders;

		public SelectMemberIconState(CustomProfileSelectMemberSubWindow owner, global::Sekai.FixedSizeReuseScroller scrollView)
		{
			this.owner = owner;
			this.scrollView = scrollView;
		}

		public void OnEnter()
		{
			scrollView.gameObject.SetActive(value: true);
			resources = ((global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileCharacterIconResources == null) ? new global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileCharacterIconResource>() : new global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileCharacterIconResource>(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileCharacterIconResources));
			resources.Sort((global::Sekai.MasterCustomProfileCharacterIconResource a, global::Sekai.MasterCustomProfileCharacterIconResource b) => a.seq - b.seq);
			instanceTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileImageButton>(resources.Count);
			textureTable = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Texture>(resources.Count);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> list = owner.PlacedContents.FindAll((ProfileContentViewBase x) => x.Type == ContentType.MemberIcon && x.IsValid);
			placedList = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageContentView>(list.Count);
			if (list.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					ProfileContentViewBase profileContentViewBase = list[num];
					ImageContentView imageContentView = ((profileContentViewBase is null || !(profileContentViewBase is ImageContentView)) ? null : (profileContentViewBase as ImageContentView));
					if (imageContentView != null)
					{
						placedList.Add(imageContentView);
					}
					if (num + 1 >= list.Count)
					{
						break;
					}
					num++;
				}
			}
			scrollView.onUpdateItem.AddListener(OnUpdateItem);
			global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileCharacterIconResource> list2 = resources;
			scrollView.Refresh(list2.Count, resetContentPosition: false);
			global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileCharacterIconResource> list3 = resources;
			owner.ActiveEmpty = list3.Count < 1;
			owner.StartCoroutine(LoadTextureCoroutine());
		}

		public void OnExit()
		{
			int num = loadGeneration;
			CustomProfileSelectMemberSubWindow customProfileSelectMemberSubWindow = owner;
			loadGeneration = num + 1;
			customProfileSelectMemberSubWindow.ActiveEmpty = false;
			owner.StopAllCoroutines();
			if (loaders != null)
			{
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
			textureTable.Clear();
			global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileCharacterIconResource> list = resources;
			int count = list.Count;
			list.Clear();
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.CustomProfile.ProfileImageButton> item in instanceTable)
			{
				item.Value.OnSelected = null;
			}
			instanceTable.Clear();
			scrollView.onUpdateItem.RemoveAllListeners();
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageContentView> list2 = placedList;
			int count2 = list2.Count;
			list2.Clear();
			placedList = null;
			resources = null;
			scrollView.gameObject.SetActive(value: false);
		}

		public void OnUpdate()
		{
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
				instanceTable[itemIndex].OnSelected = OnSelected;
				profileImageButton = instanceTable[itemIndex];
				profileImageButton2 = profileImageButton;
			}
			profileImageButton.Refresh(dataIndex, enableButton: true);
			if (textureTable.TryGetValue(dataIndex, out var value2))
			{
				profileImageButton2.SetTextureFitScale(value2);
			}
		}

		private void OnSelected(int dataIndex)
		{
			global::Sekai.MasterCustomProfileCharacterIconResource masterCustomProfileCharacterIconResource = resources[dataIndex];
			byte[] data = global::CP.BinarySerializer.Serialize(new GenerateImageData(viewName: CustomProfileUtility.BuildIconViewName(ContentType.MemberIcon, masterCustomProfileCharacterIconResource.name, null), id: masterCustomProfileCharacterIconResource.id, assetBundleName: masterCustomProfileCharacterIconResource.resourceLoadVal, fileName: masterCustomProfileCharacterIconResource.fileName));
			SelectContentInfo selectContentInfo = default;
			selectContentInfo = new SelectContentInfo(ContentType.MemberIcon, data);
			owner.OnSelected(selectContentInfo);
		}

		private global::System.Collections.IEnumerator LoadTextureCoroutine()
		{
			int generation = loadGeneration;
			loaders = new global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetLoader>();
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
						SelectMemberIconState selectMemberIconState = this;
						if (generation == selectMemberIconState.loadGeneration)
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
				global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileCharacterIconResource> list = resources;
				loader.LoadResourceAsync(list[i].fileName, owner, (global::UnityEngine.Texture _tex) =>
				{
					SelectMemberIconState selectMemberIconState = this;
					if (generation == selectMemberIconState.loadGeneration)
					{
						selectMemberIconState.textureTable[captureIndex] = _tex;
						SelectMemberIconState selectMemberIconState2 = this;
						global::Sekai.FixedSizeReuseScroller fixedSizeReuseScroller = selectMemberIconState2.scrollView;
						global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileImageButton> dictionary = selectMemberIconState2.instanceTable;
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
						if (dictionary.TryGetValue(num4 - num6 switch
						{
							0 => 0, 
							-1 => -num7, 
							_ => num7 / num6, 
						} * poolCount, out var value) && value.DataIndex == captureIndex)
						{
							value.SetTextureFitScale(_tex);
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
