using System;
using CP;

namespace Sekai
{
	public class MasterEventMissionModel
	{
		private readonly MasterEventMission _master;

		public int Id => _master.id;

		public int EventId => _master.eventId;

		public int EventMissionSelectableRewardGroupId => _master.eventMissionSelectableRewardGroupId;

		public int Seq => _master.seq;

		public EventMissionType MissionType { get; }

		public EventMissionCategory MissionCategory { get; }

		public int Requirement1 => _master.requirement1;

		public int Requirement2 => _master.requirement2;

		public string Sentence => _master.sentence;

		public MasterMissionReward[] Rewards => _master.rewards;

		public bool IsExist => _master != null;

		public bool IsCompleteSelectableReward => MissionCategory == EventMissionCategory.complete_selectable_reward;

		public MasterEventMissionModel(int id)
			: this(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventMission(id))
		{
		}

		public MasterEventMissionModel(MasterEventMission master)
		{
			_master = master;
			if (_master != null)
			{
				MissionType = ConvertEventMissionType();
				MissionCategory = ConvertEventMissionCategory();
			}
			else
			{
				global::CP.LogUtility.LogError("MasterEventMissionが存在しません");
			}
		}

		private EventMissionType ConvertEventMissionType()
		{
			if (global::System.Enum.TryParse<EventMissionType>(_master.eventMissionType, out var result))
			{
				return result;
			}
			global::CP.LogUtility.LogError("不正なタグ種別です > " + _master.eventMissionType);
			return EventMissionType.none;
		}

		private EventMissionCategory ConvertEventMissionCategory()
		{
			if (global::System.Enum.TryParse<EventMissionCategory>(_master.eventMissionCategory, out var result))
			{
				return result;
			}
			global::CP.LogUtility.LogError("不正なタグ種別です > " + _master.eventMissionCategory);
			return EventMissionCategory.none;
		}
	}
}
