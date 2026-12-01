using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugReleaseChallengeLiveAPIData
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;
	}
}
