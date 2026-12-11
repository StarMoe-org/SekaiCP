using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class CustomProfileSelectStampSubWindow : CustomProfileSelectorSubWindowBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.FixedSizeReuseScroller scroller;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsTextSelector _tabGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsSelectorCell[] _tabCells;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsFilterButton _filterButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsSortFilterButton sortTypeButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsSortOrder sortOrderButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh emptyText;

		private global::Sekai.StampUtility.StampViewPage _currentPage;

		private global::System.Collections.Generic.List<global::Sekai.StampSettingCell.ViewData> cellDataList;

		private global::Sekai.CharacterFilterDialog _filterDialog;

		private int[] _filteringCharacterIds;

		private bool _isOtherChecked;

		private global::Sekai.MasterStampModel[] _stampModels;

		private global::Sekai.StampUtility.StampSortMode _currentSortMode;

		private global::Sekai.SortOrderBy _currentSortOrder;

		private readonly global::Sekai.StampListDataService stampListDataService = new global::Sekai.StampListDataService();

		private bool _isFiltering
		{
			get
			{
				if (_filteringCharacterIds.Length == 26)
				{
					return !_isOtherChecked;
				}
				return true;
			}
		}

		public override void Setup(CustomProfileSubWindowData data)
		{
			emptyText.gameObject.SetActive(value: false);
			scroller.onUpdateItem.AddListener(OnUpdateItem);
			_stampModels = (from stamp in global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetStamps()
				select new global::Sekai.MasterStampModel(stamp.stampId)).ToArray();
			LoadStampViewSetting();
			SetupSortData();
			SetupTabGroup();
		}

		private void LoadStampViewSetting()
		{
			global::Sekai.StampViewLocalSetting stampViewLocalSetting = global::Sekai.StampViewLocalSetting.LoadFromStorage();
			global::Sekai.StampLocalSetting customProfileStampSetting = stampViewLocalSetting.CustomProfileStampSetting;
			_currentPage = customProfileStampSetting.ViewPage;
			_filteringCharacterIds = customProfileStampSetting.FilteringCharacterIds;
			global::Sekai.StampLocalSetting customProfileStampSetting2 = stampViewLocalSetting.CustomProfileStampSetting;
			_isOtherChecked = customProfileStampSetting2.IsOtherChecked;
			global::Sekai.StampUtility.StampSortMode sortMode = customProfileStampSetting2.SortMode;
			global::Sekai.SortOrderBy sortOrder = customProfileStampSetting2.SortOrder;
			_currentSortMode = sortMode;
			_currentSortOrder = sortOrder;
		}

		private void SetupSortData()
		{
			int num = _filteringCharacterIds.Length;
			_filterButton.Setup(num != 26 || !_isOtherChecked, OnClickFilterButton);
			sortOrderButton.Setup(_currentSortOrder, (global::Sekai.SortOrderBy _) =>
			{
				ToggleSort();
			});
			sortTypeButton.Setup(ToggleSortBy);
			SetSortModeText();
		}

		private void SetupTabGroup()
		{
			global::Sekai.UIPartsSelectorCell[] tabCells = _tabCells;
			if (tabCells == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Sekai.UIPartsTextSelector tabGroup = _tabGroup;
			global::Sekai.StampUtility.StampViewPage currentPage = _currentPage;
			tabGroup.Setup(cellList: tabCells.ToList(), defaultNumber: (int)(currentPage + 1), viewCellCount: tabCells.Length);
			_tabGroup.OnSelectCell = (int page) =>
			{
				OnToggleChange(page);
			};
			global::Sekai.StampListDataService stampListDataService = this.stampListDataService;
			global::System.Collections.Generic.List<global::Sekai.UIPartsSelectorCell> list = new global::System.Collections.Generic.List<global::Sekai.UIPartsSelectorCell>();
			global::Sekai.UIPartsSelectorCell[] tabCells2 = _tabCells;
			int num = tabCells2.Length;
			list.Add(tabCells2[2]);
			global::Sekai.UIPartsSelectorCell[] tabCells3 = _tabCells;
			int num2 = tabCells3.Length;
			list.Add(tabCells3[3]);
			global::Sekai.UIPartsSelectorCell[] tabCells4 = _tabCells;
			int num3 = tabCells4.Length;
			list.Add(tabCells4[4]);
			stampListDataService.SetupFavoriteStampTabsName(list);
			OnToggleChange((int)(_currentPage + 1));
		}

		private void OnToggleChange(int page)
		{
			SaveTabScrollPosition((int)_currentPage, scroller);
			_currentPage = (global::Sekai.StampUtility.StampViewPage)(page + -1);
			SortAllStamps();
			ButtonViewUpdate();
			RefreshList(resetScroll: false);
			RestoreTabScrollPosition((int)_currentPage, scroller);
		}

		private void OnUpdateItem(int dataIndex, int itemIndex, global::UnityEngine.GameObject instance)
		{
			global::Sekai.StampSettingCell component = instance.GetComponent<global::Sekai.StampSettingCell>();
			component.OnClickCallback = (global::Sekai.StampSettingCell.ViewData _) =>
			{
				OnSelectedItem(dataIndex);
			};
			component.Setup(cellDataList[dataIndex]);
		}

		private void OnSelectedItem(int dataIndex)
		{
			global::Sekai.StampSettingCell.ViewData viewData = cellDataList[dataIndex];
			byte[] data = global::CP.BinarySerializer.Serialize(new GenerateStampData(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(viewData.StampId).id));
			SelectContentInfo selectContentInfo = default;
			global::CP.SystemUtility.SafeCallback(OnSelected, new SelectContentInfo(ContentType.Stamp, data));
		}

		private void SortAllStamps()
		{
			global::Sekai.StampUtility.StampViewPage currentPage = _currentPage;
			cellDataList = (((uint)currentPage > 4u) ? new global::System.Collections.Generic.List<global::Sekai.UserStamp>() : (currentPage switch
			{
				global::Sekai.StampUtility.StampViewPage.Favorite3 => (global::System.Collections.Generic.IEnumerable<global::Sekai.UserStamp>)stampListDataService.CollectValidUserFavoriteStamps(2), 
				global::Sekai.StampUtility.StampViewPage.Favorite2 => stampListDataService.CollectValidUserFavoriteStamps(1), 
				global::Sekai.StampUtility.StampViewPage.Favorite1 => stampListDataService.CollectValidUserFavoriteStamps(0), 
				global::Sekai.StampUtility.StampViewPage.Text => stampListDataService.CollectUserTextStamps(_stampModels, _currentSortMode, _currentSortOrder, true), 
				_ => stampListDataService.CollectUserCharacterStamps(_stampModels, _filteringCharacterIds, _isOtherChecked, _currentSortMode, _currentSortOrder), 
			})).Where(x => global::Sekai.CPEditor.CPServer.Has("stamps", x.stampId)).Select((global::Sekai.UserStamp x) =>
			{
				global::Sekai.StampSettingCell.ViewData viewData = new global::Sekai.StampSettingCell.ViewData
				{
					StampId = x.stampId
				};
				ulong obtainedAt = x.obtainedAt;
				viewData.FavoriteFlg = false;
				viewData.ObtainedAt = obtainedAt;
				return viewData;
			}).ToList();
			global::System.Collections.Generic.List<global::Sekai.StampSettingCell.ViewData> list = cellDataList;
			scroller.Refresh(list.Count);
			UpdateEmptyText();
		}

		private void UpdateEmptyText()
		{
			global::Sekai.StampUtility.StampViewPage currentPage = _currentPage;
			if ((uint)(currentPage + -2) < 3u)
			{
				emptyText.gameObject.SetActive(cellDataList.Count < 1);
				emptyText.text = global::Sekai.WordingManager.Get("MSG_EMPTY_STAMP_FAVORITE");
				return;
			}
			switch (currentPage)
			{
			case global::Sekai.StampUtility.StampViewPage.Character:
				emptyText.gameObject.SetActive(cellDataList.Count < 1);
				emptyText.text = global::Sekai.WordingManager.Get("MSG_EMPTY_STAMP_DEFAULT");
				break;
			default:
				global::CP.LogUtility.LogError($"無効なタイプ：{currentPage}");
				emptyText.gameObject.SetActive(cellDataList.Count < 1);
				emptyText.text = global::Sekai.WordingManager.Get("MSG_EMPTY_STAMP_DEFAULT");
				break;
			case global::Sekai.StampUtility.StampViewPage.Text:
				emptyText.gameObject.SetActive(value: false);
				break;
			}
		}

		private void OnTabSelectIndexChanged(int index)
		{
			_currentPage = (global::Sekai.StampUtility.StampViewPage)index;
			SortAllStamps();
			ButtonViewUpdate();
		}

		private void ButtonViewUpdate()
		{
			global::Sekai.StampUtility.StampViewPage currentPage = _currentPage;
			global::UnityEngine.GameObject gameObject;
			bool active;
			if (currentPage != global::Sekai.StampUtility.StampViewPage.Text)
			{
				if (currentPage != global::Sekai.StampUtility.StampViewPage.Character)
				{
					_filterButton.Hide();
					sortOrderButton.Hide();
					gameObject = sortTypeButton.gameObject;
					active = false;
					goto IL_00fc;
				}
				_filterButton.Show();
			}
			else
			{
				_filterButton.Hide();
			}
			sortOrderButton.Show();
			gameObject = sortTypeButton.gameObject;
			active = true;
			IL_00fc:
			gameObject.SetActive(active);
		}

		private void OnClickFilterButton()
		{
			_filterDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.CharacterFilterDialog>(global::Sekai.DialogType.CharacterFilterDialog, OnCloseFilterDialog, null);
			_filterDialog.Setup(isOtherChecked: _isOtherChecked, enableCharacterIds: _filteringCharacterIds);
		}

		private void OnCloseFilterDialog()
		{
			if ((bool)_filterDialog)
			{
				_filteringCharacterIds = _filterDialog.GetCheckedIds();
				_isOtherChecked = _filterDialog.GetOtherChecked();
				ClearTabScrollPositionCache();
				SortAllStamps();
				int num = _filteringCharacterIds.Length;
				_filterButton.Filter = num != 26 || !_isOtherChecked;
			}
		}

		private void ToggleSortBy()
		{
			global::Sekai.StampUtility.StampSortMode stampSortMode = _currentSortMode;
			switch (stampSortMode)
			{
			case global::Sekai.StampUtility.StampSortMode.Get:
				stampSortMode = global::Sekai.StampUtility.StampSortMode.Default;
				break;
			case global::Sekai.StampUtility.StampSortMode.Default:
				stampSortMode = global::Sekai.StampUtility.StampSortMode.Get;
				break;
			}
			_currentSortMode = stampSortMode;
			ClearTabScrollPositionCache();
			SetSortModeText();
			RefreshList();
		}

		private void ToggleSort()
		{
			if (cellDataList != null)
			{
				_currentSortOrder = (global::Sekai.SortOrderBy)(((_currentSortOrder == global::Sekai.SortOrderBy.Asc) ? 1 : 0) & 1);
				ClearTabScrollPositionCache();
				RefreshList();
			}
		}

		private void RefreshList(bool resetScroll = true)
		{
			cellDataList = stampListDataService.SortAllStamps(cellDataList, _currentSortMode, _currentSortOrder);
			global::System.Collections.Generic.List<global::Sekai.StampSettingCell.ViewData> list = cellDataList;
			scroller.Refresh(list.Count, resetScroll);
		}

		private void SetSortModeText()
		{
			global::Sekai.StampUtility.StampSortMode currentSortMode = _currentSortMode;
			sortTypeButton.TextKey = currentSortMode switch
			{
				global::Sekai.StampUtility.StampSortMode.Get => "WORD_GET_ORDER", 
				global::Sekai.StampUtility.StampSortMode.Default => "WORD_DEFAULT", 
				_ => string.Empty, 
			};
		}

		public override void Close()
		{
			global::Sekai.StampViewLocalSetting stampViewLocalSetting = global::Sekai.StampViewLocalSetting.LoadFromStorage();
			stampViewLocalSetting.CustomProfileStampSetting.Set(_currentPage, _filteringCharacterIds, _isOtherChecked, _currentSortMode, _currentSortOrder);
			global::Sekai.StampViewLocalSetting.SaveToStorage(stampViewLocalSetting);
			base.Close();
		}
	}
}
