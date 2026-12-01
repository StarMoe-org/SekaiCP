using System.Reflection;
using CP;
using MessagePack;

namespace Sekai.RankLive
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class RankLiveFinishRequest
	{
		[global::MessagePack.KeyAttribute("ows")]
		public string ows;

		[global::MessagePack.KeyAttribute("ops")]
		public string ops;

		[global::MessagePack.KeyAttribute("score")]
		public int score;

		[global::MessagePack.KeyAttribute("musicCategoryName")]
		public string musicCategoryName;

		[global::MessagePack.KeyAttribute("isMirrored")]
		public bool isMirrored;

		public RankLiveFinishRequest()
		{
		}

		public RankLiveFinishRequest(string ows, string ops, int score, string musicCategoryName, bool isMirrored)
		{
			this.ows = ows;
			this.ops = ops;
			this.musicCategoryName = musicCategoryName;
			this.score = score;
			this.isMirrored = isMirrored;
		}

		public override string ToString()
		{
			return this.ToDebugString(global::System.Reflection.BindingFlags.Default);
		}
	}
}
