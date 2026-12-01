using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.FSM;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class CustomProfileSelectMemberSubWindow : CustomProfileSelectorSubWindowBase
	{
		private enum StateType
		{
			Card,
			Stand,
			Icon
		}

		public class FilterSortData
		{
			public global::System.Collections.Generic.List<int> CharacterIdFilter = global::Sekai.CharacterUtility.GetAllCharacterIds();

			public global::Sekai.CardRarityFilterType[] RarityFilter = global::Sekai.EnumUtility.GetValues<global::Sekai.CardRarityFilterType>();

			public global::System.Collections.Generic.List<int> StandImageCharacterIdFilter = global::Sekai.CharacterUtility.GetAllCharacterIds();

			public CustomProfileUtility.SortType SortType;

			public global::Sekai.SortOrderBy SortOrderBy = global::Sekai.SortOrderBy.Desc;
		}

		private const int STATE_MACHINE_CAPACITY = 4;

		[global::UnityEngine.SerializeField]
		private global::Sekai.FixedSizeReuseScroller cardListView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.FixedSizeReuseScroller standImageListView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.FixedSizeReuseScroller iconListView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsTabGroup tabGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsFilterButton filterButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject emptyObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsSortOrder sortOrderButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsSortFilterButton sortTypeButton;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfileEffectCell.ViewData> cellDataList;

		private global::Sekai.CustomProfileEffectCell.ViewData selectedData;

		private global::Sekai.FSM.StateMachine<global::Sekai.CustomProfile.CustomProfileSelectMemberSubWindow.StateType> stateMachine;

		private FilterSortData _filterSortData;

		private bool resetSortOption;

		private global::System.Action<global::Sekai.CustomProfile.CustomProfileSelectMemberSubWindow.FilterSortData> _onUpdateFilterSort;

		public global::System.Action onUpdateSortOption;

		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> PlacedContents { get; private set; }

		public global::System.Collections.Generic.List<int> CharacterIdFilter => _filterSortData.CharacterIdFilter;

		public global::System.Collections.Generic.List<int> StandImageCharacterIdFilter => _filterSortData.StandImageCharacterIdFilter;

		public global::Sekai.CardRarityFilterType[] RarityFilter => _filterSortData.RarityFilter;

		public CustomProfileUtility.SortType SortType => _filterSortData.SortType;

		public global::Sekai.SortOrderBy SortOrderBy => _filterSortData.SortOrderBy;

		public bool ActiveEmpty
		{
			set
			{
				emptyObject.SetActive(value);
			}
		}

		public void SetActiveSortOptions(bool active)
		{
			sortTypeButton.transform.parent.gameObject.SetActive(active);
			sortOrderButton.gameObject.SetActive(active);
		}

		public override void Setup(CustomProfileSubWindowData data)
		{
			PlacedContents = data.Contents;
			selectedData = null;
			stateMachine = new global::Sekai.FSM.StateMachine<global::Sekai.CustomProfile.CustomProfileSelectMemberSubWindow.StateType>();
			stateMachine.Add(StateType.Card, new SelectCardState(this, cardListView));
			stateMachine.Add(StateType.Stand, new SelectStandImageState(this, standImageListView));
			stateMachine.Add(StateType.Icon, new SelectMemberIconState(this, iconListView));
			global::Sekai.UIPartsFilterButton uIPartsFilterButton = filterButton;
			uIPartsFilterButton.Setup(uIPartsFilterButton.Filter, ShowFilterDialog);
			cardListView.gameObject.SetActive(value: false);
			standImageListView.gameObject.SetActive(value: false);
			iconListView.gameObject.SetActive(value: false);
			tabGroup.Setup(0);
			tabGroup.OnSelectCell = (int index) =>
			{
				OnUpdateSelectList((StateType)index);
			};
		}

		public void SetupFilterSortData(FilterSortData filterSortData, global::System.Action<global::Sekai.CustomProfile.CustomProfileSelectMemberSubWindow.FilterSortData> onUpdateFilterSort)
		{
			_filterSortData = filterSortData;
			_onUpdateFilterSort = onUpdateFilterSort;
			FilterSortData filterSortData2 = _filterSortData;
			sortOrderButton.Setup(filterSortData2.SortOrderBy, (global::Sekai.SortOrderBy orderBy) =>
			{
				OnUpdateSortOption(_filterSortData.SortType, orderBy);
			});
			sortTypeButton.Setup(() =>
			{
				FilterSortData filterSortData4 = _filterSortData;
				OnUpdateSortOption((CustomProfileUtility.SortType)(((filterSortData4.SortType == CustomProfileUtility.SortType.Get) ? 1 : 0) & 1), filterSortData4.SortOrderBy);
			});
			FilterSortData filterSortData3 = _filterSortData;
			OnUpdateSortOption(filterSortData3.SortType, filterSortData3.SortOrderBy);
			OnUpdateSelectList((StateType)tabGroup.CurrentSelectedIndex);
			UpdateFilterView();
		}

		private void OnUpdateSelectList(StateType type)
		{
			stateMachine.ChangeTo(type);
			SetActiveSortOptions(type == StateType.Card);
			filterButton.gameObject.SetActive(type != StateType.Icon);
			UpdateFilterView();
		}

		private void ShowFilterDialog()
		{
			global::Sekai.CustomProfileMemberFilterDialog dialog = null;
			dialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.CustomProfileMemberFilterDialog>(global::Sekai.DialogType.CustomProfileMemberFilterDialog, () =>
			{
				CustomProfileSelectMemberSubWindow customProfileSelectMemberSubWindow = this;
				StateType currentKey2 = customProfileSelectMemberSubWindow.stateMachine.CurrentKey;
				switch (currentKey2)
				{
				case StateType.Card:
				{
					global::Sekai.CustomProfileMemberFilterDialog customProfileMemberFilterDialog2 = dialog;
					customProfileSelectMemberSubWindow._filterSortData.CharacterIdFilter = new global::System.Collections.Generic.List<int>(customProfileMemberFilterDialog2.GetCheckedIds());
					CustomProfileSelectMemberSubWindow customProfileSelectMemberSubWindow2 = this;
					global::Sekai.CustomProfileMemberFilterDialog customProfileMemberFilterDialog3 = dialog;
					customProfileSelectMemberSubWindow2._filterSortData.RarityFilter = customProfileMemberFilterDialog3.GetFilterRarityTypes();
					break;
				}
				default:
					global::CP.LogUtility.LogError($"{currentKey2} is not supported.");
					break;
				case StateType.Stand:
				{
					global::Sekai.CustomProfileMemberFilterDialog customProfileMemberFilterDialog = dialog;
					customProfileSelectMemberSubWindow._filterSortData.StandImageCharacterIdFilter = new global::System.Collections.Generic.List<int>(customProfileMemberFilterDialog.GetCheckedIds());
					break;
				}
				}
				CustomProfileSelectMemberSubWindow customProfileSelectMemberSubWindow3 = this;
				global::System.Action<global::Sekai.CustomProfile.CustomProfileSelectMemberSubWindow.FilterSortData> onUpdateFilterSort = customProfileSelectMemberSubWindow3._onUpdateFilterSort;
				if (onUpdateFilterSort != null)
				{
					onUpdateFilterSort(customProfileSelectMemberSubWindow3._filterSortData);
					customProfileSelectMemberSubWindow3 = this;
				}
				customProfileSelectMemberSubWindow3.UpdateFilterView();
				global::Sekai.FSM.StateMachine<global::Sekai.CustomProfile.CustomProfileSelectMemberSubWindow.StateType> stateMachine = this.stateMachine;
				stateMachine.ChangeTo(stateMachine.CurrentKey);
			}, () =>
			{
			});
			StateType currentKey = stateMachine.CurrentKey;
			switch (currentKey)
			{
			case StateType.Card:
			{
				global::System.Collections.Generic.List<int> characterIdFilter = _filterSortData.CharacterIdFilter;
				dialog.Setup(characterIdFilter.ToArray());
				global::Sekai.CardRarityFilterType[] rarityFilter = _filterSortData.RarityFilter;
				dialog.SetFilterRarityTypes(rarityFilter.ToArray());
				break;
			}
			default:
				global::CP.LogUtility.LogError($"{currentKey} is not supported.");
				break;
			case StateType.Stand:
			{
				global::System.Collections.Generic.List<int> standImageCharacterIdFilter = _filterSortData.StandImageCharacterIdFilter;
				dialog.Setup(standImageCharacterIdFilter.ToArray());
				dialog.SetActiveRarityFilter(active: false);
				break;
			}
			}
		}

		private void UpdateFilterView()
		{
			StateType currentKey = stateMachine.CurrentKey;
			global::Sekai.UIPartsFilterButton uIPartsFilterButton;
			bool filter;
			switch (currentKey)
			{
			case StateType.Card:
			{
				global::System.Collections.Generic.List<int> characterIdFilter = _filterSortData.CharacterIdFilter;
				uIPartsFilterButton = filterButton;
				if (characterIdFilter.Count == global::Sekai.CharacterUtility.GetAllCharacterIds().Count)
				{
					global::Sekai.CardRarityFilterType[] rarityFilter = _filterSortData.RarityFilter;
					if (rarityFilter == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Sekai.CardRarityFilterType[] values = global::Sekai.EnumUtility.GetValues<global::Sekai.CardRarityFilterType>();
					filter = rarityFilter.Length != values.Length;
				}
				else
				{
					filter = true;
				}
				break;
			}
			default:
				global::CP.LogUtility.LogError($"{currentKey} is not supported.");
				return;
			case StateType.Stand:
			{
				global::System.Collections.Generic.List<int> standImageCharacterIdFilter = _filterSortData.StandImageCharacterIdFilter;
				uIPartsFilterButton = filterButton;
				filter = standImageCharacterIdFilter.Count != global::Sekai.CharacterUtility.GetAllCharacterIds().Count;
				break;
			}
			case StateType.Icon:
				uIPartsFilterButton = filterButton;
				filter = false;
				break;
			}
			uIPartsFilterButton.Filter = filter;
		}

		private void OnUpdateSortOption(CustomProfileUtility.SortType type, global::Sekai.SortOrderBy orderBy)
		{
			FilterSortData filterSortData = _filterSortData;
			filterSortData.SortType = type;
			filterSortData.SortOrderBy = orderBy;
			global::System.Action<global::Sekai.CustomProfile.CustomProfileSelectMemberSubWindow.FilterSortData> onUpdateFilterSort;
			switch (type)
			{
			case CustomProfileUtility.SortType.Rarity:
				sortTypeButton.TextKey = "WORD_RARITY";
				global::CP.SystemUtility.SafeCallback(onUpdateSortOption);
				onUpdateFilterSort = _onUpdateFilterSort;
				if (onUpdateFilterSort != null)
				{
					break;
				}
				return;
			default:
				sortTypeButton.TextKey = string.Empty;
				global::CP.SystemUtility.SafeCallback(onUpdateSortOption);
				onUpdateFilterSort = _onUpdateFilterSort;
				if (onUpdateFilterSort != null)
				{
					break;
				}
				return;
			case CustomProfileUtility.SortType.Get:
				sortTypeButton.TextKey = "WORD_DEFAULT";
				global::CP.SystemUtility.SafeCallback(onUpdateSortOption);
				onUpdateFilterSort = _onUpdateFilterSort;
				if (onUpdateFilterSort != null)
				{
					break;
				}
				return;
			}
			onUpdateFilterSort(_filterSortData);
		}
	}
}
