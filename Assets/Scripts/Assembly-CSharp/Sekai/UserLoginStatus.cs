using System;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserLoginStatus
	{
		[global::MessagePack.KeyAttribute("loginStatus")]
		public string loginStatus;

		[global::MessagePack.KeyAttribute("loginStatusUpdatedAt")]
		public long loginStatusUpdatedAt;

		[global::MessagePack.IgnoreMemberAttribute]
		public LoginStatus LoginStatus
		{
			get
			{
				LoginStatus result;
				return global::System.Enum.TryParse<LoginStatus>(loginStatus, out result) ? result : LoginStatus.offline;
			}
		}
	}
}
