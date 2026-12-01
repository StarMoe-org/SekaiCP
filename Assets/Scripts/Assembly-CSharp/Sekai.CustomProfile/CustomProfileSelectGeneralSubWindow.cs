using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class CustomProfileSelectGeneralSubWindow : CustomProfileSelectorSubWindowBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton buttonPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform buttonListRoot;

		private global::System.Collections.Generic.List<global::Sekai.UI.CustomButton> buttons;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> resources;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.GeneralContentViewBase> placedList;

		public override void Setup(CustomProfileSubWindowData data)
		{
			resources = CustomProfileUtility.GetAllGeneralMasterData();
			resources.Sort((MasterResource a, MasterResource b) => a.seq - b.seq);
			placedList = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.GeneralContentViewBase>(data.Contents.Count);
			foreach (ProfileContentViewBase content in data.Contents)
			{
				if (content.Type == ContentType.General && content.IsValid)
				{
					placedList.Add(content as GeneralContentViewBase);
				}
			}
			buttonPrefab.SetActive(isActive: true);
			buttons = new global::System.Collections.Generic.List<global::Sekai.UI.CustomButton>(resources.Count);
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> list = resources;
			for (int num = 0; num < list.Count; num++)
			{
				MasterResource resource = resources[num];
				if (hashSet.Add(resource.name))
				{
					global::UnityEngine.Transform parent = buttonListRoot;
					buttons.Add(UnityEngine.Object.Instantiate(buttonPrefab, parent));
					buttons[num].GetComponentInChildren<global::Sekai.UI.CustomTextMesh>().SetText(resource.name);
					int captureIndex = num;
					buttons[num].onClick.AddListener(() =>
					{
						OnSelectedItemAsync(captureIndex).Forget();
					});
					int num2 = placedList.FindIndex((GeneralContentViewBase placed) =>
					{
						MasterResource masterResource = resource;
						int id = masterResource.id;
						int groupId = masterResource.groupId;
						MasterResource masterResource2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable[ResourceType.player_info].Find((MasterResource masterResource3) =>
						{
							GeneralContentViewBase generalContentViewBase = placed;
							return masterResource3.id == generalContentViewBase.PlayerInfoResourceId;
						});
						if (masterResource2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						int playerInfoResourceId = placed.PlayerInfoResourceId;
						return (groupId != 0) ? ((groupId == masterResource2.groupId) | (playerInfoResourceId == id)) : (playerInfoResourceId == id);
					});
					buttons[num].enabled = (uint)num2 >> 31 != 0;
				}
				list = resources;
			}
			buttonPrefab.SetActive(isActive: false);
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid OnSelectedItemAsync(int dataIndex)
		{
			MasterResource resource = resources[dataIndex];
			MasterResource[] array = resources.Where((MasterResource x) =>
			{
				MasterResource masterResource2 = resource;
				return x.groupId == masterResource2.groupId;
			}).ToArray();
			MasterResource masterResource = resource;
			if (masterResource.groupId != 0 && array.Length >= 2)
			{
				global::Cysharp.Threading.Tasks.UniTaskCompletionSource awaiter = new global::Cysharp.Threading.Tasks.UniTaskCompletionSource();
				CustomProfileSelectContentTypeDialog dialog = CustomProfileSelectContentTypeDialog.Create(() =>
				{
					awaiter.TrySetResult();
				});
				dialog.Setup(array);
				await awaiter.Task;
				global::System.Action<global::Sekai.CustomProfile.SelectContentInfo> onSelected = OnSelected;
				MasterResource selectedMasterResource = dialog.SelectedMasterResource;
				onSelected(BuildData(selectedMasterResource.resourceLoadVal, selectedMasterResource.fileName, selectedMasterResource.name, selectedMasterResource.id));
			}
			else
			{
				OnSelected(((CustomProfileSelectGeneralSubWindow)(object)array).BuildData(masterResource.resourceLoadVal, masterResource.fileName, masterResource.name, masterResource.id));
			}
		}

		private SelectContentInfo BuildData(string resourceFolderPath, string fileName, string viewName, int resourceID)
		{
			byte[] data = global::CP.BinarySerializer.Serialize(new GenerateGeneralData(resourceFolderPath, fileName, viewName, resourceID));
			SelectContentInfo selectContentInfo = default;
			return new SelectContentInfo(ContentType.General, data);
		}
	}
}
