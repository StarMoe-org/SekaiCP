using System;
using CP;

namespace Sekai
{
	public class UserCardEpisodeModel
	{
		private UserCardEpisode userData;

		private bool _IsLockedScenario;

		public int CardEpisodeId => userData?.cardEpisodeId ?? 0;

		public bool IsSkipped
		{
			get
			{
				if (ScenarioStatus == EpisodeStatus.already_read)
				{
					UserCardEpisode userCardEpisode = userData;
					if (userCardEpisode != null)
					{
						return !userCardEpisode.isNotSkipped;
					}
					return true;
				}
				return false;
			}
		}

		public EpisodeStatus ScenarioStatus { get; }

		public bool IsReleased => ScenarioStatus == EpisodeStatus.released;

		public bool IsAlreadyRead => ScenarioStatus == EpisodeStatus.already_read;

		public EpisodeStatusReason[] ScenarioStatusReasons { get; private set; }

		public bool IsLockedScenario => _IsLockedScenario;

		public UserCardEpisodeModel(UserCardEpisode userData)
		{
			this.userData = userData;
			if (userData == null)
			{
				return;
			}
			string scenarioStatus = userData.scenarioStatus;
			ScenarioStatus = global::CP.TextUtility.StringToEnum((!string.IsNullOrEmpty((scenarioStatus != null) ? scenarioStatus : "")) ? string.Intern((scenarioStatus != null) ? scenarioStatus : "") : string.Empty, EpisodeStatus.unreleased);
			string[] scenarioStatusReasons = userData.scenarioStatusReasons;
			EpisodeStatusReason[] array;
			if (scenarioStatusReasons != null)
			{
				array = global::System.Array.ConvertAll(scenarioStatusReasons, (string reason) => global::CP.TextUtility.StringToEnum(reason, EpisodeStatusReason.unread_before_scenario));
				if (scenarioStatusReasons == null)
				{
					throw new global::System.NullReferenceException();
				}
			}
			else
			{
				array = global::System.Array.Empty<EpisodeStatusReason>();
			}
			ScenarioStatusReasons = array;
			UserResource[] array2 = ((userData.cardEpisodeId == 0) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardEpisode(userData.cardEpisodeId)?.costs);
			EpisodeStatus episodeStatus = ScenarioStatus;
			if (episodeStatus != EpisodeStatus.can_not_read)
			{
				bool isLockedScenario;
				UserCardEpisodeModel userCardEpisodeModel;
				if (episodeStatus == EpisodeStatus.unreleased)
				{
					isLockedScenario = array2 != null && array2.Length != 0;
					userCardEpisodeModel = ((episodeStatus != EpisodeStatus.can_not_read) ? this : null);
				}
				else
				{
					userCardEpisodeModel = this;
					isLockedScenario = false;
				}
				userCardEpisodeModel._IsLockedScenario = isLockedScenario;
			}
			else
			{
				_IsLockedScenario = true;
			}
		}
	}
}
