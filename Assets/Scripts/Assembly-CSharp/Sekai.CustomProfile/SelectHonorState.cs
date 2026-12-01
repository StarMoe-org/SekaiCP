using System;
using System.Collections.Generic;
using Sekai.FSM;

namespace Sekai.CustomProfile
{
	public class SelectHonorState : global::Sekai.FSM.IState
	{
		private readonly CustomProfileSelectHonorSubWindow owner;

		private global::System.Collections.Generic.List<(global::Sekai.HonorUtility.HonorGroupData groupData, global::Sekai.CustomProfile.ProfileHonorButton.ViewData viewData)> viewHonorGroupList;

		public SelectHonorState(CustomProfileSelectHonorSubWindow owner)
		{
			this.owner = owner;
		}

		public void OnEnter()
		{
			viewHonorGroupList = owner.GetHonorListInCurrentState();
			owner.SetUpdateItemCallback((int _dataIndex, int _itemIndex, ProfileHonorButton _instance) =>
			{
				(global::Sekai.HonorUtility.HonorGroupData, ProfileHonorButton.ViewData) tuple = viewHonorGroupList[_dataIndex];
				_instance.OnSelected = OnSelectedItem;
				owner.RefreshItemAsync(_dataIndex, tuple.Item2, _instance);
			});
			global::System.Collections.Generic.List<(global::Sekai.HonorUtility.HonorGroupData, global::Sekai.CustomProfile.ProfileHonorButton.ViewData)> list = viewHonorGroupList;
			owner.RefreshList(list.Count);
		}

		public void OnExit()
		{
			viewHonorGroupList = null;
		}

		public void OnUpdate()
		{
		}

		private void OnSelectedItem(int index)
		{
			global::Sekai.HonorUtility.HonorGroupData groupData = viewHonorGroupList[index].groupData;
			bool flag = global::Sekai.HonorUtility.CanSelectHonorBackgroundAndWord(groupData);
			global::Sekai.HonorUtility.HonorGroupData groupData2 = groupData;
			if (flag)
			{
				CustomProfileUtility.OpenHonorBackgroundAndWordSelectDialog(groupData2, (global::Sekai.HonorUtility.HonorCustomizeSelect _select) =>
				{
					global::Sekai.HonorUtility.ViewData viewData = groupData.Honors.Find((global::Sekai.HonorUtility.ViewData x) =>
					{
						global::Sekai.MasterHonor masterData = x.MasterData;
						return masterData != null && masterData.id == _select.honorId;
					});
					global::Sekai.UserHonorMission[] array;
					global::Sekai.MasterHonor masterHonor;
					if (viewData != null)
					{
						array = viewData.UserHonorMissions;
						masterHonor = viewData.MasterData;
						if (array == null)
						{
							array = global::System.Array.Empty<global::Sekai.UserHonorMission>();
						}
					}
					else
					{
						masterHonor = null;
						array = global::System.Array.Empty<global::Sekai.UserHonorMission>();
					}
					int missionProgress = global::Sekai.HonorUtility.TryFindUserHonorMissionProgress(masterHonor, array);
					owner.SelectHonor(new GenerateHonorData(fullSize: _select.isFullSize, id: _select.honorId, level: _select.level, missionProgress: missionProgress, honorBackgroundId: _select.honorBackgroundId, honorWordId: _select.honorWordId));
				});
			}
			else
			{
				CustomProfileUtility.OpenHonorRaityAndSizeSelectDialog(groupData2, (global::Sekai.HonorUtility.ViewData _viewData, global::Sekai.HonorSlot _slot) =>
				{
					int missionProgress = global::Sekai.HonorUtility.TryFindUserHonorMissionProgress(_viewData.MasterData, _viewData.UserHonorMissions);
					SelectHonorState selectHonorState = this;
					global::Sekai.MasterHonor masterData = _viewData.MasterData;
					global::Sekai.UserHonor userData = _viewData.UserData;
					selectHonorState.owner.SelectHonor(new GenerateHonorData(masterData.id, userData.level, missionProgress, _slot == global::Sekai.HonorSlot.main));
				});
			}
		}
	}
}
