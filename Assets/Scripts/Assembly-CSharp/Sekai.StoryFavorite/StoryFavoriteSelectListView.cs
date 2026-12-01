using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.StoryFavorite
{
	public class StoryFavoriteSelectListView : global::Sekai.UI.ListView
	{
		public class ViewData
		{
			public bool isUnitStory;

			public global::Sekai.MasterEventStory EventStoryMaster;

			public global::Sekai.MasterUnitStoryEpisodeGroup UnitStoryEpisodeGroupMaster;

			public bool HasComment;

			public bool IsSetting;

			private global::System.Collections.Generic.List<int> charaList;

			public bool IsEmpty
			{
				get
				{
					if (UnitStoryEpisodeGroupMaster != null)
					{
						return false;
					}
					return EventStoryMaster == null;
				}
			}

			public ViewData(global::Sekai.MasterEventStory eventStory, bool hasComment, bool isSetting = false)
			{
				EventStoryMaster = eventStory;
				isUnitStory = false;
				HasComment = hasComment;
				IsSetting = isSetting;
			}

			public ViewData(global::Sekai.MasterUnitStoryEpisodeGroup unitStoryEpisodeGroupMaster, bool hasComment, bool isSetting = false)
			{
				UnitStoryEpisodeGroupMaster = unitStoryEpisodeGroupMaster;
				isUnitStory = true;
				HasComment = hasComment;
				IsSetting = isSetting;
			}

			public ViewData()
			{
			}

			public override bool Equals(object target)
			{
				if (target != null)
				{
					if (!(target is ViewData))
					{
						return false;
					}
					ViewData viewData = target as ViewData;
					if (GetStoryType() != viewData.GetStoryType())
					{
						return false;
					}
					int? storyId = GetStoryId();
					int? storyId2 = viewData.GetStoryId();
					return storyId.GetValueOrDefault() == storyId2.GetValueOrDefault() && !storyId.HasValue != storyId2.HasValue;
				}
				return false;
			}

			public string GetStoryType()
			{
				return ((!isUnitStory) ? global::Sekai.StoryType.event_story : global::Sekai.StoryType.unit_story).ToString();
			}

			public int? GetStoryId()
			{
				int? num;
				if (isUnitStory)
				{
					global::Sekai.MasterUnitStoryEpisodeGroup unitStoryEpisodeGroupMaster = UnitStoryEpisodeGroupMaster;
					if (unitStoryEpisodeGroupMaster == null)
					{
						num = null;
						return num;
					}
					int id = unitStoryEpisodeGroupMaster.id;
					num = null;
					num = id;
				}
				else
				{
					global::Sekai.MasterEventStory eventStoryMaster = EventStoryMaster;
					if (eventStoryMaster == null)
					{
						num = null;
						return num;
					}
					int id2 = eventStoryMaster.id;
					num = null;
					num = id2;
				}
				return num;
			}

			private void SetupCharaList()
			{
				charaList = new global::System.Collections.Generic.List<int>();
				if (EventStoryMaster != null)
				{
					global::Sekai.EventStoryEpisode[] eventStoryEpisodes = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStory(EventStoryMaster.id).eventStoryEpisodes;
					if (eventStoryEpisodes.Length >= 1)
					{
						long num = 0L;
						int num2 = 0;
						while (true)
						{
							global::Sekai.EventStoryEpisode eventStoryEpisode = eventStoryEpisodes[(nint)num];
							global::System.Collections.Generic.IEnumerable<int> collection = from c in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEpisodeCharacters(global::Sekai.StoryType.event_story, eventStoryEpisode.id)
								select global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(c.character2dId) into c
								select global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(c.characterId).id;
							charaList.AddRange(collection);
							if (num2 + 1 >= eventStoryEpisodes.Length)
							{
								break;
							}
							num = (uint)(num2 + 1);
							num2++;
						}
					}
				}
				if (UnitStoryEpisodeGroupMaster == null)
				{
					return;
				}
				global::Sekai.MasterUnitStoryEpisode[] array = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStory(UnitStoryEpisodeGroupMaster.unit).chapters.SelectMany((global::Sekai.MasterUnitStoryChapter chapter) => chapter.episodes).ToArray();
				if (array.Length < 1)
				{
					return;
				}
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					global::Sekai.MasterUnitStoryEpisode masterUnitStoryEpisode = array[(nint)num3];
					global::Sekai.MasterUnitStoryEpisodeGroup unitStoryEpisodeGroupMaster = UnitStoryEpisodeGroupMaster;
					if (masterUnitStoryEpisode.unitStoryEpisodeGroupId == unitStoryEpisodeGroupMaster.id)
					{
						global::System.Collections.Generic.IEnumerable<int> collection2 = from c in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEpisodeCharacters(global::Sekai.StoryType.unit_story, masterUnitStoryEpisode.id)
							select global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(c.character2dId) into c
							select global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(c.characterId).id;
						charaList.AddRange(collection2);
					}
					if (num4 + 1 >= array.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}

			public bool IsAppearCharacters(int[] charaIds)
			{
				SetupCharaList();
				int num = charaIds.Length;
				if (num < 1)
				{
					return num <= 0;
				}
				bool flag = num > 0;
				uint num2 = (uint)num;
				long num3 = 0L;
				int num4;
				while (true)
				{
					if ((uint)num3 >= num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Collections.Generic.List<int> list = charaList;
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (!list.Contains(charaIds[(nint)num3]))
					{
						return !flag;
					}
					num4 = charaIds.Length;
					if (num3 + 1L >= num4)
					{
						break;
					}
					long num5 = num3 + 1L;
					flag = num3 + 1L < num4;
					num2 = (uint)num4;
					num3 = num5;
				}
				return num3 + 1L >= num4;
			}
		}

		public global::System.Action<global::Sekai.UI.ListViewItem, int> OnCreateCellAction;

		protected override void Initialize()
		{
			base.Initialize();
			RegisterListViewEvent();
		}

		public void RegisterListViewEvent()
		{
			OnCreateCell = OnCreateAction;
		}

		public void Finalize()
		{
			OnInstantiate = null;
			OnCreateCell = null;
			OnExecuteSnapEnd = null;
			OnExecuteSnapStart = null;
		}

		protected override void CheckData()
		{
			base.CheckData();
			global::UnityEngine.RectTransform content = scrollRect.content;
			global::UnityEngine.Vector2 sizeDelta = content.sizeDelta;
			float sizeY = ListViewItemPrefab.SizeY;
			content.sizeDelta = new global::UnityEngine.Vector2
			{
				x = sizeDelta.x + 0f,
				y = sizeDelta.y + (sizeY / 0.7f - sizeY)
			};
			UpdateEnabledScroll();
		}

		private void OnCreateAction(global::Sekai.UI.ListViewItem item, int index)
		{
			global::CP.SystemUtility.SafeCallback(OnCreateCellAction, item, index);
		}

		public void OnSelectItem(StoryFavoriteListCell cell)
		{
			foreach (global::Sekai.UI.ListViewItem listViewItem in listViewItems)
			{
				if (listViewItem is not null && listViewItem is StoryFavoriteListCell)
				{
					StoryFavoriteListCell storyFavoriteListCell = listViewItem as StoryFavoriteListCell;
					storyFavoriteListCell.selectObject.SetActive(storyFavoriteListCell.CurrentIndex == cell.CurrentIndex);
				}
			}
		}
	}
}
