using System;
using System.Linq;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class CustomProfileSelectContentTypeDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private CustomProfileSelectContentView[] customProfileSelectTypeViews;

		public MasterResource SelectedMasterResource { get; private set; }

		public static CustomProfileSelectContentTypeDialog Create(global::System.Action onClickOK)
		{
			return global::Sekai.ScreenManager.Instance.Show2ButtonDialog<CustomProfileSelectContentTypeDialog>(global::Sekai.DialogType.CustomProfileSelectContentTypeDialog, null, null, "WORD_DECIDE", "WORD_CANCEL", onClickOK, null);
		}

		public void Setup(MasterResource[] masterResources)
		{
			foreach (var master in masterResources.Select((MasterResource x, int i) =>
			{
				(MasterResource, int) tuple = default;
				return (value: x, index: i);
			}))
			{
				CustomProfileSelectContentView[] array = customProfileSelectTypeViews;
				int item = master.index;
				CustomProfileSelectContentView customProfileSelectContentView = array[item];
				customProfileSelectContentView.Setup(item, master.value);
				customProfileSelectContentView.OnSelect = ((int selectIndex, MasterResource masterResource) x) =>
				{
					OnSelectContent(master.index, x.masterResource);
				};
			}
			OnSelectContent(0, masterResources[0]);
		}

		private void OnSelectContent(int selectIndex, MasterResource masterResource)
		{
			SelectedMasterResource = masterResource;
			foreach (var item in customProfileSelectTypeViews.Select((CustomProfileSelectContentView x, int i) =>
			{
				(CustomProfileSelectContentView, int) tuple = default;
				return (value: x, index: i);
			}))
			{
				item.value.SetActiveSelectedImage(item.index == selectIndex);
			}
		}
	}
}
