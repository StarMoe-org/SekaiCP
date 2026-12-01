namespace Sekai
{
	public interface IUserEpisodeStatus
	{
		StoryType StoryType { get; }

		int EpisodeId { get; }

		EpisodeStatus Status { get; }

		bool IsNotSkipped { get; }
	}
}
