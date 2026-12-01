namespace Sekai.Api
{
	public sealed class MusicScoreSearchConditionRequest
	{
		public readonly int MusicId;

		public readonly int MusicScoreTagId;

		public readonly global::Sekai.MusicDifficulty Difficulty;

		public readonly global::Sekai.CustomMusicScoreSearchDisplayOrderCategory DisplayOrderCategory;

		public MusicScoreSearchConditionRequest(int musicId = -1, int musicScoreTagId = -1, global::Sekai.MusicDifficulty difficulty = global::Sekai.MusicDifficulty.none, global::Sekai.CustomMusicScoreSearchDisplayOrderCategory displayOrderCategory = global::Sekai.CustomMusicScoreSearchDisplayOrderCategory.popular)
		{
			MusicId = musicId;
			MusicScoreTagId = musicScoreTagId;
			Difficulty = difficulty;
			DisplayOrderCategory = displayOrderCategory;
		}
	}
}
