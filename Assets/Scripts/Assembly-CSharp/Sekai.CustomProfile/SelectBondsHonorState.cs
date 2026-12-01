using System.Collections.Generic;
using Sekai.FSM;

namespace Sekai.CustomProfile
{
	public class SelectBondsHonorState : global::Sekai.FSM.IState
	{
		private readonly CustomProfileSelectHonorSubWindow owner;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileHonorButton.ViewData> viewHonorData;

		public SelectBondsHonorState(CustomProfileSelectHonorSubWindow owner)
		{
			this.owner = owner;
		}

		public void OnEnter()
		{
			global::System.Collections.Generic.List<(global::Sekai.HonorUtility.HonorGroupData, global::Sekai.CustomProfile.ProfileHonorButton.ViewData)> honorListInCurrentState = owner.GetHonorListInCurrentState();
			viewHonorData = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileHonorButton.ViewData>(honorListInCurrentState.Count);
			int count = honorListInCurrentState.Count;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileHonorButton.ViewData> list = viewHonorData;
			if (count >= 1)
			{
				int num = 0;
				while (true)
				{
					list.Add(honorListInCurrentState[num].Item2);
					int count2 = honorListInCurrentState.Count;
					list = viewHonorData;
					if (num + 1 >= count2)
					{
						break;
					}
					num++;
				}
			}
			list.Sort((ProfileHonorButton.ViewData a, ProfileHonorButton.ViewData b) => a.Seq - b.Seq);
			owner.SetUpdateItemCallback((int _dataIndex, int _itemIndex, ProfileHonorButton _instance) =>
			{
				ProfileHonorButton.ViewData viewData = viewHonorData[_dataIndex];
				_instance.OnSelected = OnSelectedItem;
				owner.RefreshItemAsync(_dataIndex, viewData, _instance);
			});
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileHonorButton.ViewData> list2 = viewHonorData;
			owner.RefreshList(list2.Count);
		}

		public void OnExit()
		{
			viewHonorData = null;
		}

		public void OnUpdate()
		{
		}

		private void OnSelectedItem(int index)
		{
			global::Sekai.BondsUtility.OpenBondsHonorRarityAndSizeSelectDialog(viewHonorData[index].BondsGroupId, useSizeSelector: true, (global::Sekai.BondsUtility.BondsHonorStruct data) =>
			{
				owner.SelectHonor(new GenerateHonorData(data.honorId, data.level, 0, data.wordId, data.isFullSize, data.isReverse, data.useUnitVirtualSinger));
			});
		}
	}
}
