using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class SelectStandImageState : global::Sekai.FSM.IState
	{
		private readonly float BASE_TEXTURE_WIDTH = 1500f;

		private readonly float BASE_TEXTURE_HEIGHT = 1750f;

		private CustomProfileSelectMemberSubWindow owner;

		private global::Sekai.FixedSizeReuseScroller scrollView;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileImageButton> instanceTable;

		private global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Texture> textureTable;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageContentView> placedList;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> resources;

		private int loadGeneration;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetLoader> loaders;

		public SelectStandImageState(CustomProfileSelectMemberSubWindow owner, global::Sekai.FixedSizeReuseScroller scrollView)
		{
			this.owner = owner;
			this.scrollView = scrollView;
		}

		public void OnEnter()
		{
			scrollView.gameObject.SetActive(value: true);
			resources = CustomProfileUtility.GetAllStandMemberImageData(owner.StandImageCharacterIdFilter);
			resources.Sort((MasterResource a, MasterResource b) => a.seq - b.seq);
			instanceTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileImageButton>(resources.Count);
			textureTable = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Texture>(resources.Count);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> list = owner.PlacedContents.FindAll((ProfileContentViewBase x) => x.Type == ContentType.StandMember && x.IsValid);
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
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> list2 = resources;
			scrollView.Refresh(list2.Count, resetContentPosition: false);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> list3 = resources;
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
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> list = resources;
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
			if (instanceTable.TryGetValue(itemIndex, out var value))
			{
				profileImageButton = value;
			}
			else
			{
				instanceTable.Add(itemIndex, instance.GetComponent<ProfileImageButton>());
				instanceTable[itemIndex].OnSelected = OnSelected;
				profileImageButton = instanceTable[itemIndex];
			}
			profileImageButton.Refresh(dataIndex, (uint)placedList.FindIndex((ImageContentView x) =>
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> list = resources;
				int index = dataIndex;
				return x.DataId == list[index].id;
			}) >> 31 != 0);
			if (textureTable.TryGetValue(dataIndex, out var value2))
			{
				profileImageButton.SetTextureFitScale(value2);
			}
		}

		private void OnSelected(int dataIndex)
		{
			MasterResource masterResource = resources[dataIndex];
			CustomProfileSelectMemberSubWindow customProfileSelectMemberSubWindow = owner;
			int id = masterResource.id;
			string resourceLoadVal = masterResource.resourceLoadVal;
			string fileName = masterResource.fileName;
			string name = masterResource.name;
			customProfileSelectMemberSubWindow.OnSelected(this.BuildData(id, resourceLoadVal, fileName, name));
		}

		private SelectContentInfo BuildData(int dataId, string assetBundleName, string fileName, string viewName)
		{
			byte[] data = global::CP.BinarySerializer.Serialize(new GenerateImageData(dataId, assetBundleName, fileName, viewName));
			SelectContentInfo selectContentInfo = default;
			return new SelectContentInfo(ContentType.StandMember, data);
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
						SelectStandImageState selectStandImageState = this;
						if (generation == selectStandImageState.loadGeneration)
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
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> list = resources;
				loader.LoadResourceAsync(list[i].fileName + "_tmb", owner, (global::UnityEngine.Texture _tex) =>
				{
					SelectStandImageState selectStandImageState = this;
					if (generation == selectStandImageState.loadGeneration)
					{
						selectStandImageState.textureTable.Add(captureIndex, _tex);
						ProfileImageButton profileImageButton = instanceTable.Values.FirstOrDefault((ProfileImageButton ins) => ins.DataIndex == captureIndex);
						if (profileImageButton != null)
						{
							profileImageButton.SetTextureFitScale(_tex);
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
