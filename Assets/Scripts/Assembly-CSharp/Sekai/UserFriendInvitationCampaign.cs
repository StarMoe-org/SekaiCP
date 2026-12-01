using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserFriendInvitationCampaign
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("missionType")]
		public string missionType;

		[global::MessagePack.KeyAttribute("invitationCode")]
		public string invitationCode;

		[global::MessagePack.KeyAttribute("missions")]
		public UserFriendInvitationMission[] missions;

		[global::MessagePack.IgnoreMemberAttribute]
		public FriendInvitationType InvitationType => global::CP.TextUtility.StringToEnum(missionType, FriendInvitationType.host);
	}
}
