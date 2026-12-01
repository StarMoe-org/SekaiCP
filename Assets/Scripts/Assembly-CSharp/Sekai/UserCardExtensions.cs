namespace Sekai
{
	public static class UserCardExtensions
	{
		public static UserCardEpisode UserCardEpisodeFirst(this UserCard self)
		{
			if (self != null)
			{
				UserCardEpisode[] episodes = self.episodes;
				if (episodes == null)
				{
					return new UserCardEpisode();
				}
				int value = episodes.Length;
				int? num = null;
				if (new int?(value).GetValueOrDefault() <= 0)
				{
					return new UserCardEpisode();
				}
				return self.episodes[0];
			}
			return new UserCardEpisode();
		}

		public static UserCardEpisode UserCardEpisodeSecond(this UserCard self)
		{
			if (self != null)
			{
				UserCardEpisode[] episodes = self.episodes;
				if (episodes == null)
				{
					return new UserCardEpisode();
				}
				int value = episodes.Length;
				int? num = null;
				if (new int?(value).GetValueOrDefault() <= 1)
				{
					return new UserCardEpisode();
				}
				return self.episodes[1];
			}
			return new UserCardEpisode();
		}

		public static bool IsSkipOrFast(this UserCard self)
		{
			int num = ((self.UserCardEpisodeFirst().ScenarioStatus == Sekai.EpisodeStatus.already_read) ? ((self.UserCardEpisodeFirst().isNotSkipped ? 1 : 0) ^ 1) : 0);
			return (((self.UserCardEpisodeSecond().ScenarioStatus == Sekai.EpisodeStatus.already_read) ? ((self.UserCardEpisodeSecond().isNotSkipped ? 1 : 0) ^ 1) : 0) | num) != 0;
		}

		public static CardEpisodeStatus EpisodeStatus(this UserCard self)
		{
			EpisodeStatus scenarioStatus = self.UserCardEpisodeFirst().ScenarioStatus;
			EpisodeStatus scenarioStatus2 = self.UserCardEpisodeSecond().ScenarioStatus;
			if (scenarioStatus != Sekai.EpisodeStatus.already_read && scenarioStatus2 != Sekai.EpisodeStatus.already_read)
			{
				return CardEpisodeStatus.UnreadAll;
			}
			return (scenarioStatus == Sekai.EpisodeStatus.already_read && scenarioStatus2 != Sekai.EpisodeStatus.already_read) ? CardEpisodeStatus.UnreadOnlySecond : CardEpisodeStatus.ReadAll;
		}
	}
}
