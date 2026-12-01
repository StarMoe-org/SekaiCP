using System.Reflection;
using CP;
using MessagePack;

namespace Sekai.RankLive
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class MasterRankLiveStartRequest
	{
		[global::MessagePack.KeyAttribute("opponentUserId")]
		public long opponentUserId;

		[global::MessagePack.KeyAttribute("musicDifficultyId")]
		public int musicDifficultyId;

		[global::MessagePack.KeyAttribute("boostCount")]
		public int boostCount;

		[global::MessagePack.KeyAttribute("musicVocalId")]
		public int musicVocalId;

		[global::MessagePack.KeyAttribute("musicCategoryName")]
		public string musicCategoryName = string.Empty;

		public MasterRankLiveStartRequest(long opponentUserId, int musicDifficultyId, int boostCount, int musicVocalId, string musicCategoryName)
		{
			this.opponentUserId = opponentUserId;
			this.musicDifficultyId = musicDifficultyId;
			this.boostCount = boostCount;
			this.musicVocalId = musicVocalId;
			this.musicCategoryName = musicCategoryName;
		}

		public override string ToString()
		{
			return this.ToDebugString(global::System.Reflection.BindingFlags.Default);
		}
	}
}
