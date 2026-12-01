using System.Collections.Generic;
using System.Reflection;
using CP;
using MessagePack;

namespace Sekai.RankLive
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class IngameResultJson
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("perfectCount")]
		public int perfectCount;

		[global::MessagePack.KeyAttribute("greatCount")]
		public int greatCount;

		[global::MessagePack.KeyAttribute("goodCount")]
		public int goodCount;

		[global::MessagePack.KeyAttribute("badCount")]
		public int badCount;

		[global::MessagePack.KeyAttribute("missCount")]
		public int missCount;

		[global::MessagePack.KeyAttribute("maxCombo")]
		public int maxCombo;

		[global::MessagePack.IgnoreMemberAttribute]
		public int fastCount;

		[global::MessagePack.IgnoreMemberAttribute]
		public int lateCount;

		[global::MessagePack.IgnoreMemberAttribute]
		public int flickCount;

		[global::MessagePack.KeyAttribute("life")]
		public int life;

		[global::MessagePack.KeyAttribute("tapCount")]
		public int tapCount;

		public IngameResultJson()
		{
		}

		public IngameResultJson(global::Sekai.LivePersonalResultData result, long userId)
		{
			this.userId = userId;
			int num = result.PerfectCount;
			int num2 = result.GreatCount;
			int num3 = result.GoodCount;
			int num4 = result.BadCount;
			perfectCount = num;
			greatCount = num2;
			goodCount = num3;
			badCount = num4;
			int num5 = result.FlickCount;
			int num6 = result.Life;
			flickCount = num5;
			life = num6;
			tapCount = result.TapCount;
			int num7 = result.MissCount;
			int num8 = result.MaxCombo;
			int num9 = result.FastCount;
			int num10 = result.LateCount;
			missCount = num7;
			maxCombo = num8;
			fastCount = num9;
			lateCount = num10;
		}

		public override string ToString()
		{
			return this.ToDebugString(global::System.Reflection.BindingFlags.Default);
		}

		public global::System.Collections.Generic.IEnumerable<(string, object)> EnumerateParameterForJwt()
		{
			yield return ("userId", userId);
			yield return ("perfectCount", perfectCount);
			yield return ("greatCount", greatCount);
			yield return ("goodCount", goodCount);
			yield return ("badCount", badCount);
			yield return ("missCount", missCount);
			yield return ("maxCombo", maxCombo);
			yield return ("life", life);
			yield return ("tapCount", tapCount);
		}
	}
}
