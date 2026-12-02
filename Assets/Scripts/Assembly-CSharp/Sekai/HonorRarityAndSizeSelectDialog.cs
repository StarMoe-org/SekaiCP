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
				if (cellList.Count > 4)
				{
					ScrollHonors();
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		// SekaiCP: the grid is sized for the four rarities of one honor (2 x 2). A full account owns every tier of a
		// rank match season (25) or an event ranking (up to 33), which grew the grid over the whole screen; now they
		// scroll inside the grid's own area.
		private void ScrollHonors()
		{
			if (honorRoot.parent.GetComponent<global::UnityEngine.UI.ScrollRect>() != null)
			{
				return;
			}
			global::UnityEngine.GameObject viewportObject = new global::UnityEngine.GameObject("Viewport", typeof(global::UnityEngine.RectTransform));
			global::UnityEngine.RectTransform viewport = (global::UnityEngine.RectTransform)viewportObject.transform;
			viewport.SetParent(honorRoot.parent, worldPositionStays: false);
			viewport.SetSiblingIndex(honorRoot.GetSiblingIndex());
			viewport.anchorMin = honorRoot.anchorMin;
			viewport.anchorMax = honorRoot.anchorMax;
			viewport.pivot = honorRoot.pivot;
			viewport.anchoredPosition = honorRoot.anchoredPosition;
			viewport.sizeDelta = honorRoot.sizeDelta;
			viewportObject.layer = honorRoot.gameObject.layer;
			viewportObject.AddComponent<global::UnityEngine.UI.RectMask2D>();
			// Transparent, so that dragging between the cells scrolls too.
			viewportObject.AddComponent<global::UnityEngine.UI.Image>().color = new global::UnityEngine.Color(0f, 0f, 0f, 0f);
			honorRoot.SetParent(viewport, worldPositionStays: false);
			honorRoot.anchorMin = new global::UnityEngine.Vector2(0f, 1f);
			honorRoot.anchorMax = new global::UnityEngine.Vector2(1f, 1f);
			honorRoot.pivot = new global::UnityEngine.Vector2(0.5f, 1f);
			honorRoot.anchoredPosition = global::UnityEngine.Vector2.zero;
			honorRoot.sizeDelta = global::UnityEngine.Vector2.zero;
			global::UnityEngine.UI.GridLayoutGroup grid = honorRoot.GetComponent<global::UnityEngine.UI.GridLayoutGroup>();
			if (grid != null)
			{
				grid.childAlignment = global::UnityEngine.TextAnchor.UpperCenter;
			}
			honorRoot.gameObject.AddComponent<global::UnityEngine.UI.ContentSizeFitter>().verticalFit = global::UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;
			global::UnityEngine.UI.ScrollRect scroll = viewportObject.AddComponent<global::UnityEngine.UI.ScrollRect>();
			scroll.viewport = viewport;
			scroll.content = honorRoot;
			scroll.horizontal = false;
			scroll.vertical = true;
			scroll.movementType = global::UnityEngine.UI.ScrollRect.MovementType.Clamped;
			scroll.scrollSensitivity = 40f;
			// The rows fit the area exactly, so nothing shows that more follow: a thin bar right of the cells does.
			global::UnityEngine.GameObject barObject = new global::UnityEngine.GameObject("Scrollbar", typeof(global::UnityEngine.RectTransform));
			global::UnityEngine.RectTransform bar = (global::UnityEngine.RectTransform)barObject.transform;
			bar.SetParent(viewport.parent, worldPositionStays: false);
			barObject.layer = viewportObject.layer;
			bar.anchorMin = viewport.anchorMin;
			bar.anchorMax = viewport.anchorMax;
			bar.pivot = new global::UnityEngine.Vector2(0.5f, 0.5f);
			float cellsRight = grid != null ? grid.cellSize.x + grid.spacing.x / 2f : viewport.rect.width / 2f - 40f;
			bar.anchoredPosition = viewport.anchoredPosition + new global::UnityEngine.Vector2(global::UnityEngine.Mathf.Min(cellsRight + 40f, viewport.rect.width / 2f - 4f), 0f);
			bar.sizeDelta = new global::UnityEngine.Vector2(8f, viewport.rect.height);
			barObject.AddComponent<global::UnityEngine.UI.Image>().color = new global::UnityEngine.Color32(214, 214, 224, 255);
			global::UnityEngine.GameObject handleObject = new global::UnityEngine.GameObject("Handle", typeof(global::UnityEngine.RectTransform));
			global::UnityEngine.RectTransform handle = (global::UnityEngine.RectTransform)handleObject.transform;
			handle.SetParent(bar, worldPositionStays: false);
			handleObject.layer = viewportObject.layer;
			handle.sizeDelta = global::UnityEngine.Vector2.zero;
			global::UnityEngine.UI.Image handleImage = handleObject.AddComponent<global::UnityEngine.UI.Image>();
			handleImage.color = new global::UnityEngine.Color32(142, 141, 162, 255);
			global::UnityEngine.UI.Scrollbar scrollbar = barObject.AddComponent<global::UnityEngine.UI.Scrollbar>();
			scrollbar.handleRect = handle;
			scrollbar.targetGraphic = handleImage;
			scrollbar.direction = global::UnityEngine.UI.Scrollbar.Direction.BottomToTop;
			scroll.verticalScrollbar = scrollbar;
			scroll.verticalScrollbarVisibility = global::UnityEngine.UI.ScrollRect.ScrollbarVisibility.Permanent;
			// Open on the selected honor (the one the list shows, e.g. 1位, which sorts last), as the full grid did.
			int index = selectCell != null ? cellList.IndexOf(selectCell) : -1;
			if (grid != null && index > 0)
			{
				float viewHeight = viewport.rect.height;
				int columns = global::UnityEngine.Mathf.Max(1, global::UnityEngine.Mathf.FloorToInt((viewport.rect.width - grid.padding.horizontal + grid.spacing.x + 0.001f) / (grid.cellSize.x + grid.spacing.x)));
				int rows = (cellList.Count + columns - 1) / columns;
				float rowHeight = grid.cellSize.y + grid.spacing.y;
				float contentHeight = grid.padding.vertical + rows * rowHeight - grid.spacing.y;
				float center = grid.padding.top + index / columns * rowHeight + grid.cellSize.y / 2f;
				honorRoot.anchoredPosition = new global::UnityEngine.Vector2(0f, global::UnityEngine.Mathf.Clamp(center - viewHeight / 2f, 0f, global::UnityEngine.Mathf.Max(0f, contentHeight - viewHeight)));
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
