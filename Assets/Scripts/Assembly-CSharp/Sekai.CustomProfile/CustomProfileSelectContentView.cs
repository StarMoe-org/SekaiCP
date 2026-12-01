using System;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class CustomProfileSelectContentView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage selectedImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton selectButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform selectContentViewParent;

		public global::System.Action<(int selectIndex, global::Sekai.CustomProfile.MasterResource masterResource)> OnSelect { get; set; }

		private global::UnityEngine.GameObject instantiatedSelectContentView { get; set; }

		public void Setup(int index, MasterResource masterResource)
		{
			selectButton.RemoveAllAndAddListener(() =>
			{
				global::System.Action<(int, global::Sekai.CustomProfile.MasterResource)> action = OnSelect;
				if (action != null)
				{
					int item = index;
					MasterResource item2 = masterResource;
					(int, MasterResource) tuple = default;
					action((item, item2));
				}
			});
			CreateContent(masterResource);
		}

		public void SetActiveSelectedImage(bool active)
		{
			selectedImage.gameObject.SetActive(active);
		}

		private void CreateContent(MasterResource masterResource)
		{
			if (instantiatedSelectContentView != null)
			{
				UnityEngine.Object.Destroy(instantiatedSelectContentView.gameObject);
				instantiatedSelectContentView = null;
			}
			byte[] data = global::CP.BinarySerializer.Serialize(new GenerateGeneralData(masterResource.resourceLoadVal, masterResource.fileName, masterResource.name, masterResource.id));
			SelectContentInfo selectContentInfo = default;
			GeneralContentViewBase generalContentViewBase = CustomProfileUtility.InstantiateGeneralContent(global::CP.BinarySerializer.Deserialize<GenerateGeneralData>(new SelectContentInfo(ContentType.General, data).data), CustomProfileUtility.GetClientUserProfileData());
			generalContentViewBase.transform.SetParent(selectContentViewParent, worldPositionStays: false);
			generalContentViewBase.Interactable = false;
			generalContentViewBase.RectTransform.localScale = new global::UnityEngine.Vector3
			{
				x = 0.5f,
				y = 0.5f
			};
			generalContentViewBase.RectTransform.anchoredPosition = global::UnityEngine.Vector2.zero;
		}
	}
}
