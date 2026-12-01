using System;
using System.Collections.Generic;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using Sekai.CustomProfile;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.StoryFavorite
{
	public class StoryFavoriteContentView : global::Sekai.CustomProfile.GeneralContentViewBase, global::Sekai.CustomProfile.IScrollableContent, global::Sekai.CustomProfile.IClickableContent
	{
		[global::UnityEngine.SerializeField]
		private StoryFavoriteSelectListView listView;

		private readonly global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData> eventListAll = new global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData>();

		private global::Sekai.ApplicationLocalSettings applicationLocalSettings;

		private global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData> storyDataList;

		private UserStoryFavorite[] userStoryFavorites;

		private bool isPreview;

		private long? userId;

		private readonly float cellScale = 0.8f;

		private readonly global::UnityEngine.Vector2 commentPos = new global::UnityEngine.Vector2
		{
			x = 16f,
			y = 16f
		};

		public override global::Sekai.CustomProfile.ContentType Type => global::Sekai.CustomProfile.ContentType.General;

		public override bool Rotatable => false;

		public override void Setup(global::Sekai.GetUserProfileResponse source)
		{
			isPreview = false;
			long value = source.user.userGamedata.userId;
			long? num = null;
			userId = value;
			SetupInternal(source.userStoryFavorites);
		}

		public override void Setup(global::Sekai.GetAnotherProfileResponse source)
		{
			isPreview = true;
			long value = source.user.userId;
			long? num = null;
			userId = value;
			SetupInternal(source.userStoryFavorites);
		}

		public void SetEnableVerticalScroll(bool vertical)
		{
			listView.ScrollRect.vertical = vertical;
		}

		public override void Release()
		{
		}

		public void SetEnableButton(bool enable)
		{
			global::Sekai.UI.CustomButton[] componentsInChildren = listView.transform.GetComponentsInChildren<global::Sekai.UI.CustomButton>();
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				componentsInChildren[(nint)num].interactable = enable;
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void LoadCheckedEventStoryIds()
		{
			applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			if (applicationLocalSettings.HasCheckedArchiveEventStoryList.IsNullOrEmpty())
			{
				applicationLocalSettings.HasCheckedArchiveEventStoryList = new global::System.Collections.Generic.List<int>();
			}
		}

		private void CreateEventListData()
		{
			global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData> list = eventListAll;
			int count = list.Count;
			list.Clear();
			int storyFavoriteMax = global::Sekai.ClientConfig.UserProfile.StoryFavoriteMax;
			StoryFavoriteSelectListView.ViewData[] array = new StoryFavoriteSelectListView.ViewData[storyFavoriteMax];
			if (!userStoryFavorites.IsNullOrEmpty())
			{
				UserStoryFavorite[] array2 = userStoryFavorites;
				if (array2.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						UserStoryFavorite userStoryFavorite = array2[(nint)num];
						if (userStoryFavorite.shareNo >= 1)
						{
							if (userStoryFavorite.storyType == global::Sekai.StoryType.event_story.ToString())
							{
								global::Sekai.MasterEventStory masterEventStory = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStory(userStoryFavorite.storyId);
								string comment = userStoryFavorite.comment;
								int shareNo = userStoryFavorite.shareNo;
								StoryFavoriteSelectListView.ViewData viewData = new StoryFavoriteSelectListView.ViewData(masterEventStory, !comment.IsNullOrEmpty());
								if (array == null)
								{
									throw new global::System.NullReferenceException();
								}
								if (!(viewData is StoryFavoriteSelectListView.ViewData))
								{
									throw new global::System.ArrayTypeMismatchException();
								}
								array[shareNo + -1] = viewData;
							}
							if (userStoryFavorite.storyType == global::Sekai.StoryType.unit_story.ToString())
							{
								global::Sekai.MasterUnitStoryEpisodeGroup masterUnitStoryEpisodeGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisodeGroup(userStoryFavorite.storyId);
								string comment2 = userStoryFavorite.comment;
								int shareNo2 = userStoryFavorite.shareNo;
								StoryFavoriteSelectListView.ViewData viewData3 = new StoryFavoriteSelectListView.ViewData(masterUnitStoryEpisodeGroup, !comment2.IsNullOrEmpty());
								if (array == null)
								{
									throw new global::System.NullReferenceException();
								}
								if (!(viewData3 is StoryFavoriteSelectListView.ViewData))
								{
									throw new global::System.ArrayTypeMismatchException();
								}
								array[shareNo2 + -1] = viewData3;
							}
						}
						if (num2 + 1 >= array2.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
			}
			if (storyFavoriteMax >= 1)
			{
				long num3 = 0L;
				while (true)
				{
					if (array[(nint)num3] == null)
					{
						StoryFavoriteSelectListView.ViewData viewData5 = new StoryFavoriteSelectListView.ViewData();
						if (viewData5 != null && !(viewData5 is StoryFavoriteSelectListView.ViewData))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[(nint)num3] = viewData5;
					}
					if ((uint)storyFavoriteMax == num3 + 1L)
					{
						break;
					}
					num3++;
				}
			}
			eventListAll.AddRange(array);
			listView.OnCreateCellAction = OnCreateCell;
			listView.Clear();
			listView.SetContentFirstIndex(0);
			global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData> list2 = eventListAll;
			listView.CreateViewItem(list2.Count, isSnap: false);
		}

		private void OnClickCell(StoryFavoriteListCell cell)
		{
			if (isPreview)
			{
				StoryFavoriteSelectListView.ViewData data = cell.Data;
				if ((data.UnitStoryEpisodeGroupMaster != null || data.EventStoryMaster != null) && ((long?)userId).HasValue)
				{
					if (data.HasComment)
					{
						CreateStoryFavoriteIntroductionDialog(cell);
					}
					else
					{
						CreateStoryOutLineDialogDialog(cell);
					}
				}
			}
			else
			{
				ChangeScreenAddStoryFavorite(cell);
			}
		}

		private void CreateStoryFavoriteIntroductionDialog(StoryFavoriteListCell cell)
		{
			StoryFavoriteSelectListView.ViewData selectData = cell.Data;
			UserStoryFavorite userStoryFavorite = userStoryFavorites.FirstOrDefault((UserStoryFavorite comment) =>
			{
				StoryFavoriteSelectListView.ViewData viewData2 = selectData;
				if (comment.storyType == viewData2.GetStoryType())
				{
					StoryFavoriteSelectListView.ViewData viewData3 = selectData;
					int storyId2 = comment.storyId;
					int? storyId3 = viewData3.GetStoryId();
					return storyId3.HasValue && storyId2 == storyId3.GetValueOrDefault();
				}
				return false;
			});
			FriendStoryFavoriteComment friendStoryFavoriteComment = new FriendStoryFavoriteComment();
			friendStoryFavoriteComment.friendUserId = userId.Value;
			friendStoryFavoriteComment.comment = userStoryFavorite.comment;
			friendStoryFavoriteComment.isSpoiler = userStoryFavorite.isSpoiler;
			StoryFavoriteCommentModel commentModel = new StoryFavoriteCommentModel(friendStoryFavoriteComment, userStoryFavorite.storyType.TryGetEnum<global::Sekai.StoryType>(), cell.Data.GetStoryId().Value);
			bool flag = userStoryFavorite.storyType == global::Sekai.StoryType.unit_story.ToString();
			global::Sekai.MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			int storyId = userStoryFavorite.storyId;
			string outline = ((!flag) ? instance.GetMasterEventStory(storyId).outline : instance.GetMasterUnitStoryEpisodeGroup(storyId).outline);
		}

		private void CreateStoryOutLineDialogDialog(StoryFavoriteListCell cell)
		{
			bool isUnitStory = cell.Data.isUnitStory;
			global::Sekai.MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			int? storyId = cell.Data.GetStoryId();
			string outline = ((!isUnitStory) ? instance.GetMasterEventStory(storyId.GetValueOrDefault()).outline : instance.GetMasterUnitStoryEpisodeGroup(storyId.GetValueOrDefault()).outline);
		}

		private void ChangeScreenAddStoryFavorite(StoryFavoriteListCell cell)
		{
			global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
			ScreenLayerAddStoryFavorite.BootData bootData = new ScreenLayerAddStoryFavorite.BootData();
			bootData.selectedData = cell.Data;
			bootData.shereNo = cell.CurrentIndex + 1;
			instance.BootArgObject = bootData;
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.AddStoryFavorite);
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid ChangeStoryScreen(StoryFavoriteListCell cell)
		{
			StoryFavoriteSelectListView.ViewData data = cell.Data;
			if (data.isUnitStory)
			{
				global::Sekai.MasterUnitStoryEpisodeGroup unitStoryEpisodeGroupMaster = data.UnitStoryEpisodeGroupMaster;
				global::Sekai.MasterUnitStory masterUnitStory = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStory(unitStoryEpisodeGroupMaster.unit);
				global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.StorySelect);
			}
			else
			{
				global::Sekai.EventUtility.CheckEventDownloadAndChangeScreen(this, data.EventStoryMaster.eventId);
			}
		}

		private void OnCreateCell(global::Sekai.UI.ListViewItem item, int index)
		{
			StoryFavoriteListCell storyFavoriteListCell = ((item is not null) ? (item as StoryFavoriteListCell) : null);
			storyFavoriteListCell.Setup(eventListAll[index]);
			bool addIcon;
			if (isPreview)
			{
				addIcon = false;
			}
			else
			{
				StoryFavoriteSelectListView.ViewData data = storyFavoriteListCell.Data;
				addIcon = data.UnitStoryEpisodeGroupMaster == null && data.EventStoryMaster == null;
			}
			storyFavoriteListCell.SetAddIcon(addIcon);
			global::System.Action<global::Sekai.StoryFavorite.StoryFavoriteListCell> onClickAction;
			if (isPreview)
			{
				StoryFavoriteSelectListView.ViewData data2 = storyFavoriteListCell.Data;
				if (data2.UnitStoryEpisodeGroupMaster == null && data2.EventStoryMaster == null)
				{
					onClickAction = null;
					goto IL_01e7;
				}
			}
			onClickAction = OnClickCell;
			IL_01e7:
			storyFavoriteListCell.SetOnClickAction(onClickAction);
			global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData> list = eventListAll;
			if (!storyDataList.Contains(list[index]))
			{
				global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData> list2 = eventListAll;
				storyDataList.Add(list2[index]);
			}
		}

		private void SetupInternal(UserStoryFavorite[] userStoryFavorites)
		{
			SetEnableVerticalScroll(vertical: true);
			storyDataList = new global::System.Collections.Generic.List<global::Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData>();
			this.userStoryFavorites = userStoryFavorites;
			LoadCheckedEventStoryIds();
			CreateEventListData();
		}

		private void OnDestroy()
		{
			listView.Finalize();
		}
	}
}
