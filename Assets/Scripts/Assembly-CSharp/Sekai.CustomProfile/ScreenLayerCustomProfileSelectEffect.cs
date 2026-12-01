using System.Collections.Generic;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class ScreenLayerCustomProfileSelectEffect : ScreenLayerCustomProfileSelectBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView listView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.CustomProfileEffectCell cellPrefab;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfileEffectCell.ViewData> cellDataList;

		private global::Sekai.CustomProfileEffectCell.ViewData selectedData;

		private void OnSetupCell(global::Sekai.UI.ListViewItem item, int index)
		{
			(item as global::Sekai.CustomProfileEffectCell).Setup(cellDataList[index], null);
		}

		private void OnInstantiateCell(global::Sekai.UI.ListViewItem item)
		{
			(item as global::Sekai.CustomProfileEffectCell).OnClick = OnClickCell;
		}

		private void OnClickCell(global::Sekai.CustomProfileEffectCell cell)
		{
			selectedData = cell.Data;
			CloseWindow();
			OnSelected(default);
		}

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			ScreenBootDone();
			selectedData = null;
		}

		protected override void OnInitComponent()
		{
			OpenWindow();
			listView.OnCreateCell = OnSetupCell;
			listView.OnInstantiate = OnInstantiateCell;
			global::System.Collections.Generic.List<global::Sekai.CustomProfileEffectCell.ViewData> list = cellDataList;
			listView.CreateViewItem(list.Count);
			listView.SetContentPosition(global::UnityEngine.Vector2.zero);
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
		}

		protected override void OnExitScene()
		{
		}
	}
}
