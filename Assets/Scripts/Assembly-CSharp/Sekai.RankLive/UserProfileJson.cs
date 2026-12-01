using CP;
using MessagePack;

namespace Sekai.RankLive
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class UserProfileJson
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("word")]
		public string word;

		[global::MessagePack.KeyAttribute("honorId1")]
		public int honorId1;

		[global::MessagePack.KeyAttribute("honorLevel1")]
		public int honorLevel1;

		[global::MessagePack.KeyAttribute("honorId2")]
		public int honorId2;

		[global::MessagePack.KeyAttribute("honorLevel2")]
		public int honorLevel2;

		[global::MessagePack.KeyAttribute("honorId3")]
		public int honorId3;

		[global::MessagePack.KeyAttribute("honorLevel3")]
		public int honorLevel3;

		[global::MessagePack.KeyAttribute("twitterId")]
		public string twitterId;

		[global::MessagePack.KeyAttribute("profileImageType")]
		public string profileImageType;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.ProfileImageType ProfileImageType => global::CP.TextUtility.StringToEnum(profileImageType, global::Sekai.ProfileImageType.leader);
	}
}
