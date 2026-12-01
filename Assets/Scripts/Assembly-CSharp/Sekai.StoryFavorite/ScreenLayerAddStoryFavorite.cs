using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.StoryFavorite
{
	public class ScreenLayerAddStoryFavorite : global::Sekai.ScreenLayer
	{
		public class BootData
		{
			public StoryFavoriteSelectListView.ViewData selectedData;

			public int shereNo;
		}

		[global::UnityEngine.SerializeField]
		private StoryFavoriteSelectListView listView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsTabGroup tabGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsFilterButton filterButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsSortOrder sortOrder;

		[global::UnityEngine.SerializeField]
		private StoryFavoriteListCell selectedStoryCell;

		[global::UnityEngine.SerializeField]
		private StoryFavoriteListCell selectStoryCell;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton setFavoriteButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton setCommentButton;

		private readonly global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData> unitStoryListAll = new global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData>();

		private readonly global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData> eventStoryListAll = new global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData>();

		private readonly global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData> filteredStoryListAll = new global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData>();

		private global::Sekai.MasterEvent selectedMaster;

		private global::Sekai.CharacterFilterDialog charaFilterDialog;

		private int[] checkedFilterIds;

		private int lastSelectedEventId;

		private bool isBusyToChangeBackground;

		private global::System.Collections.IEnumerator updateFocusCellCoroutine;

		private StoryFavoriteService storyFavoriteService;

		private UserStoryComment[] cachedComments;

		private UserStoryFavorite[] userStoryFavorites;

		private BootData bootData;

		protected override async void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArgBase)
		{
			object bootArgObject = global::Sekai.ScreenManager.Instance.BootArgObject;
			BootData bootData;
			if (bootArgObject != null)
			{
				if (!(bootArgObject is BootData))
				{
					throw new global::System.InvalidCastException();
				}
				bootData = bootArgObject as BootData;
			}
			else
			{
				bootData = this.bootData;
			}
			this.bootData = bootData;
			await InitData();
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			base.OnInitComponent();
			global::Sekai.ScreenManager.Instance.ShowBackground(global::Sekai.ScreenLayerBackground.BackgroundType.Common);
			setFavoriteButton.RemoveAllAndAddListener(OnClickSetButton);
			setCommentButton.RemoveAllAndAddListener(OnClickSetCommentButton);
			CreateStoryListData();
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		protected override void OnExited()
		{
		}

		protected override void OnExitScene()
		{
		}

		private async global::Cysharp.Threading.Tasks.UniTask InitData()
		{
			storyFavoriteService = new StoryFavoriteService();
			cachedComments = await storyFavoriteService.GetMyStoryFavoriteCommentsAsync();
			userStoryFavorites = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userStoryFavorites;
			SetupFilterSettings();
			BootData bootData = this.bootData;
			selectedStoryCell.Setup(bootData.selectedData);
			selectedStoryCell.HideOptions();
			BootData bootData2 = this.bootData;
			selectStoryCell.Setup(bootData2.selectedData);
			selectStoryCell.HideOptions();
			UpdateButtons();
			tabGroup.OnSelectCell = (int _) =>
			{
				OnSelectTab();
			};
			tabGroup.Setup(0);
			filterButton.Setup(IsAppliedFilter(), OnClickFilterButton);
			sortOrder.Setup(global::Sekai.SortOrderBy.Desc, (global::Sekai.SortOrderBy _) =>
			{
				SetFilteredStoryItemList();
			});
		}

		private StoryFavoriteSelectListView.ViewData[] GetFilteredEvents()
		{
			global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData> list = new global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData>();
			if (eventStoryListAll.IsNullOrEmpty() && unitStoryListAll.IsNullOrEmpty())
			{
				global::CP.LogUtility.LogError("Error. フィルタリングを適用するListがnullか要素がありません.");
			}
			else
			{
				global::Sekai.UIPartsSelectorCell currentCell = tabGroup.CurrentCell;
				global::Sekai.UIPartsUnitSelectorCell unitSelectorCell;
				if (currentCell is not null)
				{
					unitSelectorCell = currentCell as global::Sekai.UIPartsUnitSelectorCell;
					if (currentCell is global::Sekai.UIPartsUnitSelectorCell)
					{
						global::Sekai.UIPartsUnitSelectorCell uIPartsUnitSelectorCell = currentCell as global::Sekai.UIPartsUnitSelectorCell;
					}
				}
				else
				{
					unitSelectorCell = null;
				}
				if (!(unitSelectorCell == null))
				{
					global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData> list2 = new global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData>();
					if (unitSelectorCell.UnitType != global::Sekai.UnitType.any)
					{
						global::System.Collections.Generic.List<int> selectedTabUnitStoryIds = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryIdsByUnit(unitSelectorCell.UnitType.ToString());
						list2 = unitStoryListAll.Where((StoryFavoriteSelectListView.ViewData viewData) =>
						{
							global::Sekai.MasterUnitStoryEpisodeGroup unitStoryEpisodeGroupMaster = viewData.UnitStoryEpisodeGroupMaster;
							return selectedTabUnitStoryIds.Contains(unitStoryEpisodeGroupMaster.id);
						}).ToList();
					}
					global::System.Collections.Generic.List<int> masterEventStoryIdsByUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStoryIdsByUnit(unitSelectorCell.UnitType);
					global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData> list3 = eventStoryListAll.Where((StoryFavoriteSelectListView.ViewData viewData) =>
					{
						if (unitSelectorCell.UnitType == global::Sekai.UnitType.any)
						{
							return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStoryUnitByStoryId(viewData.EventStoryMaster.id).Any((global::Sekai.MasterEventStoryUnit x) => x.EventStoryUnitRelation == global::Sekai.EventStoryUnitRelation.sub && x.UnitType == global::Sekai.UnitType.none);
						}
						global::Sekai.MasterEventStory eventStoryMaster = viewData.EventStoryMaster;
						return masterEventStoryIdsByUnit.Contains(eventStoryMaster.id);
					}).ToList();
					if (checkedFilterIds.IsNullOrEmpty())
					{
						list.AddRange(list2);
						list.AddRange(list3);
					}
					else
					{
						foreach (StoryFavoriteSelectListView.ViewData item in list2)
						{
							if (item.IsAppearCharacters(checkedFilterIds))
							{
								list.Add(item);
							}
						}
						foreach (StoryFavoriteSelectListView.ViewData item2 in list3)
						{
							if (item2.IsAppearCharacters(checkedFilterIds))
							{
								list.Add(item2);
							}
						}
					}
				}
			}
			return InternalSort(sortOrder.SortOrderBy == global::Sekai.SortOrderBy.Asc, list);
			static StoryFavoriteSelectListView.ViewData[] InternalSort(bool sortIsOn, global::System.Collections.Generic.IReadOnlyList<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData> viewDataList)
			{
				global::System.Collections.Generic.IEnumerable<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData> source = (from x in viewDataList
					where !x.isUnitStory
					orderby x.GetStoryId() descending
					select x).Concat(from x in viewDataList
					where x.isUnitStory
					orderby x.GetStoryId() descending
					select x);
				global::System.Func<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData, bool> keySelector;
				if (sortIsOn)
				{
					source = source.Reverse();
					keySelector = (StoryFavoriteSelectListView.ViewData x) => x.IsSetting;
				}
				else
				{
					keySelector = (StoryFavoriteSelectListView.ViewData x) => x.IsSetting;
				}
				return source.OrderByDescending(keySelector).ToArray();
			}
		}

		private void SetupFilterSettings()
		{
			int[] array = checkedFilterIds;
			if (array == null)
			{
				checkedFilterIds = global::System.Array.Empty<int>();
				array = checkedFilterIds;
			}
			filterButton.Filter = array.Length != 0;
		}

		private void OnClickFilterButton()
		{
			charaFilterDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.CharacterFilterDialog>(global::Sekai.DialogType.CharacterFilterDialog, OnClickFilterDialogOk, null);
			int[] array = new int[checkedFilterIds.Length];
			int[] array2 = checkedFilterIds;
			global::System.Array.Copy(array2, array, array2.Length);
			charaFilterDialog.Setup(array);
			charaFilterDialog.HideUnit();
		}

		private void OnClickFilterDialogOk()
		{
			int[] checkedIds = charaFilterDialog.GetCheckedIds();
			int num = checkedFilterIds.Length;
			bool flag2;
			if (num == checkedIds.Length)
			{
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						bool flag = global::System.Linq.Enumerable.Contains(value: checkedIds[(nint)num2], source: checkedFilterIds);
						if (flag)
						{
							int num4 = checkedIds.Length;
							if (num2 + 1L < num4)
							{
								num2++;
								num3 = (uint)num4;
								continue;
							}
							flag2 = !flag;
							break;
						}
						flag2 = !flag;
						break;
					}
				}
				else
				{
					flag2 = false;
				}
			}
			else
			{
				flag2 = true;
			}
			checkedFilterIds = checkedIds;
			int[] array = checkedFilterIds;
			filterButton.Filter = array.Length != 0;
			if (flag2)
			{
				SetFilteredStoryItemList();
				listView.SetContentFirstIndex(0);
			}
		}

		private void OnSelectTab()
		{
			SetFilteredStoryItemList();
			listView.SetContentFirstIndex(0);
		}

		private void CreateStoryListData(bool needResetPos = true)
		{
			CreateEventStoryListData();
			CreateUnitStoryListData();
			listView.OnCreateCellAction = OnCreateCell;
			if (needResetPos)
			{
				listView.SetContentFirstIndex(0);
			}
			SetFilteredStoryItemList();
		}

		private void SetFilteredStoryItemList()
		{
			global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData> list = filteredStoryListAll;
			int count = list.Count;
			list.Clear();
			if (count > 0)
			{
				list = filteredStoryListAll;
			}
			list.Add(new StoryFavoriteSelectListView.ViewData());
			filteredStoryListAll.AddRange(GetFilteredEvents());
			listView.Clear();
			listView.OnExcuteAllCell((global::Sekai.UI.ListViewItem cell, int index) =>
			{
				if (cell is not null && cell is StoryFavoriteListCell)
				{
					(cell as StoryFavoriteListCell).Setup(null);
				}
			});
			listView.ListViewItemPrefab.gameObject.SetActive(value: true);
			global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData> list2 = filteredStoryListAll;
			listView.CreateViewItem(list2.Count, isSnap: false);
			listView.ListViewItemPrefab.gameObject.SetActive(value: false);
		}

		private void CreateEventStoryListData()
		{
			global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData> list = eventStoryListAll;
			int count = list.Count;
			list.Clear();
			if (count > 0)
			{
				list = eventStoryListAll;
			}
			list.AddRange((from eventMaster in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetFinishedMasterEvents()
				where global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStory(eventMaster.id) != null
				orderby eventMaster.startAt descending
				select eventMaster).Select((global::Sekai.MasterEvent eventMaster) =>
			{
				global::Sekai.MasterEventStory eventStory = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStory(eventMaster.id);
				return new StoryFavoriteSelectListView.ViewData(hasComment: HasComment(global::Sekai.StoryType.event_story.ToString(), eventStory.id), isSetting: userStoryFavorites?.Any((UserStoryFavorite favorite) =>
				{
					if (favorite.storyType == global::Sekai.StoryType.event_story.ToString())
					{
						global::Sekai.MasterEventStory masterEventStory = eventStory;
						return favorite.storyId == masterEventStory.id;
					}
					return false;
				}) ?? false, eventStory: eventStory);
			}));
		}

		private void CreateUnitStoryListData()
		{
			global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData> list = unitStoryListAll;
			int count = list.Count;
			list.Clear();
			if (count > 0)
			{
				list = unitStoryListAll;
			}
			list.AddRange(from master in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisodeGroupAll()
				select new StoryFavoriteSelectListView.ViewData(hasComment: HasComment(global::Sekai.StoryType.unit_story.ToString(), master.id), isSetting: userStoryFavorites?.Any((UserStoryFavorite favorite) =>
				{
					if (!(favorite.storyType == global::Sekai.StoryType.unit_story.ToString()))
					{
						return false;
					}
					global::Sekai.MasterUnitStoryEpisodeGroup masterUnitStoryEpisodeGroup = master;
					return favorite.storyId == masterUnitStoryEpisodeGroup.id;
				}) ?? false, unitStoryEpisodeGroupMaster: master));
		}

		private bool HasComment(string storyType, int storyId)
		{
			return cachedComments.Where((UserStoryComment userStoryComment) => userStoryComment.storyType == storyType).Any((UserStoryComment userStoryComment) => userStoryComment.storyId == storyId && !string.IsNullOrWhiteSpace(userStoryComment.comment));
		}

		private void OnCreateCell(global::Sekai.UI.ListViewItem item, int index)
		{
			StoryFavoriteSelectListView.ViewData viewData = filteredStoryListAll[index];
			bool isSelect = viewData.Equals(selectStoryCell.Data);
			StoryFavoriteListCell storyFavoriteListCell = item as StoryFavoriteListCell;
			storyFavoriteListCell.Setup(viewData, isSelect);
			storyFavoriteListCell.SetActiveEmptyText(storyFavoriteListCell.Data.IsEmpty);
			storyFavoriteListCell.SetOnClickAction(OnClickCell);
		}

		private void OnClickCell(StoryFavoriteListCell cell)
		{
			listView.OnSelectItem(cell);
			selectStoryCell.Setup(cell.Data);
			selectStoryCell.HideOptions();
			UpdateButtons();
		}

		private void UpdateButtons()
		{
			setFavoriteButton.enabled = CheckSetButtonActive();
			StoryFavoriteSelectListView.ViewData data = selectStoryCell.Data;
			setCommentButton.enabled = !data.IsEmpty;
		}

		private bool CheckSetButtonActive()
		{
			StoryFavoriteListCell storyFavoriteListCell = selectStoryCell;
			StoryFavoriteListCell storyFavoriteListCell2 = selectedStoryCell;
			StoryFavoriteSelectListView.ViewData data = storyFavoriteListCell.Data;
			StoryFavoriteSelectListView.ViewData data2 = storyFavoriteListCell2.Data;
			if (!data.IsEmpty)
			{
				if (data2.IsEmpty)
				{
					return data.IsEmpty != data2.IsEmpty;
				}
				int num2;
				bool flag;
				int num3;
				int? num;
				if (data.isUnitStory && data2.isUnitStory)
				{
					global::Sekai.MasterUnitStoryEpisodeGroup unitStoryEpisodeGroupMaster = data.UnitStoryEpisodeGroupMaster;
					if (unitStoryEpisodeGroupMaster != null)
					{
						int id = unitStoryEpisodeGroupMaster.id;
						num = null;
						num = id;
						num2 = num.GetValueOrDefault();
					}
					else
					{
						num2 = 0;
						num = null;
					}
					global::Sekai.MasterUnitStoryEpisodeGroup unitStoryEpisodeGroupMaster2 = data2.UnitStoryEpisodeGroupMaster;
					if (unitStoryEpisodeGroupMaster2 == null)
					{
						flag = false;
						num3 = 0;
					}
					else
					{
						int id2 = unitStoryEpisodeGroupMaster2.id;
						int? num4 = null;
						num4 = id2;
						bool hasValue = num4.HasValue;
						num3 = num4.GetValueOrDefault();
						flag = hasValue;
					}
				}
				else
				{
					global::Sekai.MasterEventStory eventStoryMaster = data.EventStoryMaster;
					if (eventStoryMaster != null)
					{
						int id3 = eventStoryMaster.id;
						num = null;
						num = id3;
						num2 = num.GetValueOrDefault();
					}
					else
					{
						num2 = 0;
						num = null;
					}
					global::Sekai.MasterEventStory eventStoryMaster2 = data2.EventStoryMaster;
					if (eventStoryMaster2 == null)
					{
						flag = false;
						num3 = 0;
					}
					else
					{
						int id4 = eventStoryMaster2.id;
						int? num5 = null;
						num5 = id4;
						bool hasValue2 = num5.HasValue;
						num3 = num5.GetValueOrDefault();
						flag = hasValue2;
					}
				}
				return num.HasValue != flag || num2 != num3;
			}
			return data.IsEmpty != data2.IsEmpty;
		}

		private async void OnClickSetButton()
		{
			StoryFavoriteSelectListView.ViewData data = selectStoryCell.Data;
			global::Sekai.MasterUnitStoryEpisodeGroup unitStoryEpisodeGroupMaster = data.UnitStoryEpisodeGroupMaster;
			global::Sekai.StoryType storyType;
			int reference;
			if (unitStoryEpisodeGroupMaster != null)
			{
				if (data.isUnitStory)
				{
					int id = unitStoryEpisodeGroupMaster.id;
					storyType = global::Sekai.StoryType.unit_story;
					reference = id;
					goto IL_0192;
				}
			}
			else
			{
				if (data.EventStoryMaster == null)
				{
					BootData bootData = this.bootData;
					await storyFavoriteService.DeleteShareStoryFavoriteAsync(bootData.shereNo);
					goto IL_0350;
				}
				if (data.isUnitStory)
				{
					throw new global::System.NullReferenceException();
				}
			}
			int id2 = data.EventStoryMaster.id;
			storyType = global::Sekai.StoryType.event_story;
			reference = id2;
			goto IL_0192;
			IL_0350:
			global::Sekai.ScreenManager.Instance.BackUIScreen();
			return;
			IL_0192:
			BootData bootData2 = this.bootData;
			int storyId = reference;
			await storyFavoriteService.PostShareStoryFavoriteAsync(bootData2.shereNo, storyType.ToString(), storyId);
			goto IL_0350;
		}

		private void OnClickSetCommentButton()
		{
			global::Sekai.StoryFavoriteCommentSettingDialog dialog = null;
			dialog = global::Sekai.StoryFavoriteCommentSettingDialog.Create(() =>
			{
				SetStoryFavoriteComment(dialog);
			});
			StoryFavoriteSelectListView.ViewData selectData = selectStoryCell.Data;
			UserStoryComment userStoryComment = cachedComments.Where((UserStoryComment x) =>
			{
				StoryFavoriteSelectListView.ViewData viewData2 = selectData;
				return x.storyType == viewData2.GetStoryType();
			}).Where((UserStoryComment x) =>
			{
				StoryFavoriteSelectListView.ViewData viewData2 = selectData;
				int storyId = x.storyId;
				int? storyId2 = viewData2.GetStoryId();
				return storyId2.HasValue && storyId == storyId2.GetValueOrDefault();
			}).FirstOrDefault();
			global::Sekai.StoryFavoriteCommentSettingDialog.ViewData viewData = new global::Sekai.StoryFavoriteCommentSettingDialog.ViewData();
			viewData.cellData = selectData;
			bool lastIsSpoiler;
			if (userStoryComment != null)
			{
				viewData.LastInputComment = userStoryComment.comment;
				lastIsSpoiler = userStoryComment.isSpoiler;
			}
			else
			{
				viewData.LastInputComment = null;
				lastIsSpoiler = false;
			}
			viewData.LastIsSpoiler = lastIsSpoiler;
			dialog.Setup(viewData);
			WaitResetVerticalNormalizedPositionAsync(dialog);
		}

		private async void WaitResetVerticalNormalizedPositionAsync(global::Sekai.StoryFavoriteCommentSettingDialog dialog)
		{
			await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1);
			global::UnityEngine.Transform transform = dialog.transform;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.LayoutRebuilder).TypeHandle);
			global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
			dialog.ResetVerticalNormalizedPosition();
		}

		private async void SetStoryFavoriteComment(global::Sekai.StoryFavoriteCommentSettingDialog dialog)
		{
			StoryFavoriteSelectListView.ViewData data = selectStoryCell.Data;
			int? storyId = data.GetStoryId();
			string storyType = data.GetStoryType();
			(string comment, bool isSpoiler) commentData = dialog.GetCommentData();
			if (!string.IsNullOrEmpty(commentData.comment) && global::Sekai.NGWordChecker.CheckNGWords(commentData.comment))
			{
				global::Sekai.NGWordChecker.ShowNGWordSubWindow(() =>
				{
					global::Sekai.StoryFavoriteCommentSettingDialog dialog2 = null;
					dialog2 = global::Sekai.StoryFavoriteCommentSettingDialog.Create(() =>
					{
						SetStoryFavoriteComment(dialog2);
					});
					StoryFavoriteSelectListView.ViewData data2 = selectStoryCell.Data;
					global::Sekai.StoryFavoriteCommentSettingDialog.ViewData viewData = new global::Sekai.StoryFavoriteCommentSettingDialog.ViewData
					{
						cellData = data2,
						LastInputComment = commentData.comment,
						LastIsSpoiler = commentData.isSpoiler
					};
					dialog2.Setup(viewData);
					global::UnityEngine.Transform transform = dialog2.transform;
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.LayoutRebuilder).TypeHandle);
					global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate((transform is not null) ? (transform as global::UnityEngine.RectTransform) : null);
					dialog2.ResetVerticalNormalizedPosition();
				});
				return;
			}
			UserStoryComment userStoryComment = new UserStoryComment();
			userStoryComment.comment = commentData.comment;
			userStoryComment.isSpoiler = commentData.isSpoiler;
			int value = storyId.Value;
			userStoryComment.storyType = storyType;
			userStoryComment.storyId = value;
			RegisterCommentCache(userStoryComment);
			CreateStoryListData(needResetPos: false);
			StoryFavoriteService storyFavoriteService = this.storyFavoriteService;
			global::Sekai.StoryType storyType2 = storyType.TryGetEnum<global::Sekai.StoryType>();
			int value2 = storyId.Value;
			if (storyFavoriteService == null)
			{
				throw new global::System.NullReferenceException();
			}
			await storyFavoriteService.PostMyStoryFavoriteCommentsAsync(storyType2, value2, commentData.comment, commentData.isSpoiler);
		}

		private bool IsAppliedFilter()
		{
			return checkedFilterIds.Length != 0;
		}

		private void RegisterCommentCache(UserStoryComment addComment)
		{
			global::System.Collections.Generic.List<global::Sekai.StoryFavorite.UserStoryComment> list = new global::System.Collections.Generic.List<global::Sekai.StoryFavorite.UserStoryComment>(cachedComments);
			(UserStoryComment, int) tuple = cachedComments.Select((UserStoryComment x, int i) =>
			{
				(UserStoryComment, int) tuple2 = default;
				return (cache: x, index: i);
			}).FirstOrDefault(((UserStoryComment cache, int index) x) =>
			{
				UserStoryComment userStoryComment2 = addComment;
				return x.cache.storyId == userStoryComment2.storyId && x.cache.storyType == userStoryComment2.storyType;
			});
			UserStoryComment userStoryComment = addComment;
			if (tuple.Item1 == null && tuple.Item2 == 0)
			{
				list.Add(userStoryComment);
			}
			else
			{
				list[tuple.Item2] = userStoryComment;
			}
			cachedComments = list.ToArray();
		}
	}
}
