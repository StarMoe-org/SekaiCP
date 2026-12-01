using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class HonorRarityAndSizeSelectDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform honorRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject honorCellPrefab;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle fullSizeToggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle miniSizeToggle;

		private HonorUtility.HonorGroupData groupData;

		private global::System.Collections.Generic.List<global::Sekai.HonorSettingCell> cellList;

		private HonorSettingCell selectCell;

		public global::System.Action<global::Sekai.HonorUtility.ViewData, global::Sekai.HonorSlot> OnSelected { get; set; }

		public void Setup(HonorUtility.HonorGroupData data)
		{
			groupData = data;
			try
			{
				cellList = new global::System.Collections.Generic.List<global::Sekai.HonorSettingCell>();
				using global::System.Collections.Generic.IEnumerator<global::Sekai.HonorUtility.ViewData> enumerator = data.Honors.OrderByDescending((HonorUtility.ViewData x) => x.MasterData.seq).GetEnumerator();
				float num = 0f;
				while (enumerator.MoveNext())
				{
					HonorUtility.ViewData current = enumerator.Current;
					MasterHonor masterData = current.MasterData;
					current.EquipSlot = HonorSlot.none;
					HonorSettingCell honorSettingCell = global::CP.GameObjectUtility.Instantiate<HonorSettingCell>(honorCellPrefab, honorRoot, masterData.id.ToString());
					honorSettingCell.Setup(data, current, current.EquipSlot, fullSizeToggle.isOn);
					honorSettingCell.OnClick = OnSelectHonor;
					if (num <= 0f)
					{
						num = honorSettingCell.SizeY;
					}
					if (honorSettingCell.Data.MasterData.id == data.MainViewData.MasterData.id)
					{
						honorSettingCell.IsSelected = true;
						selectCell = honorSettingCell;
					}
					cellList.Add(honorSettingCell);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void OnSelectHonor(HonorSettingCell cell)
		{
			global::System.Collections.Generic.List<global::Sekai.HonorSettingCell> list = cellList;
			try
			{
				list.ForEach((HonorSettingCell x) =>
				{
					x.IsSelected = false;
				});
				cell.IsSelected = true;
				selectCell = cell;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		protected override void OnClickOK()
		{
			base.OnClickOK();
			global::Sekai.UI.CustomToggle customToggle = fullSizeToggle;
			HonorSettingCell honorSettingCell = selectCell;
			global::CP.SystemUtility.SafeCallback(action: OnSelected, param1: honorSettingCell.Data, param2: customToggle.isOn ? HonorSlot.main : HonorSlot.sub1);
		}

		protected override void Awake()
		{
			base.Awake();
			fullSizeToggle.isOn = true;
			miniSizeToggle.isOn = false;
			fullSizeToggle.enabled = false;
			miniSizeToggle.enabled = true;
			fullSizeToggle.onValueChanged.AddListener((bool _val) =>
			{
				OnToggleValueChanged(fullSizeToggle, _val);
				if (!_val)
				{
					return;
				}
				using global::System.Collections.Generic.IEnumerator<global::Sekai.HonorUtility.ViewData> enumerator = groupData.Honors.OrderByDescending((HonorUtility.ViewData x) => x.MasterData.seq).GetEnumerator();
				int num = 0;
				while (enumerator.MoveNext())
				{
					HonorUtility.ViewData current = enumerator.Current;
					current.EquipSlot = HonorSlot.none;
					bool isSelected = cellList[num].IsSelected;
					cellList[num].Setup(groupData, current, current.EquipSlot);
					cellList[num].IsSelected = isSelected;
					num++;
				}
			});
			miniSizeToggle.onValueChanged.AddListener((bool _val) =>
			{
				OnToggleValueChanged(miniSizeToggle, _val);
				if (!_val)
				{
					return;
				}
				using global::System.Collections.Generic.IEnumerator<global::Sekai.HonorUtility.ViewData> enumerator = groupData.Honors.OrderByDescending((HonorUtility.ViewData x) => x.MasterData.seq).GetEnumerator();
				int num = 0;
				while (enumerator.MoveNext())
				{
					HonorUtility.ViewData current = enumerator.Current;
					current.EquipSlot = HonorSlot.none;
					bool isSelected = cellList[num].IsSelected;
					cellList[num].Setup(groupData, current, current.EquipSlot, fullSize: false);
					cellList[num].IsSelected = isSelected;
					num++;
				}
			});
		}

		private void OnToggleValueChanged(global::Sekai.UI.CustomToggle toggle, bool value)
		{
			toggle.enabled = !value;
			global::Sekai.UI.CustomToggle customToggle;
			if (toggle == fullSizeToggle)
			{
				miniSizeToggle.isOn = !value;
				customToggle = miniSizeToggle;
			}
			else
			{
				if (!(toggle == miniSizeToggle))
				{
					return;
				}
				fullSizeToggle.isOn = !value;
				customToggle = fullSizeToggle;
			}
			customToggle.enabled = value;
		}

		public void ChangeDecideButtonSE(string seName)
		{
			positiveButton.ChangeOtherSE(seName);
		}
	}
}
