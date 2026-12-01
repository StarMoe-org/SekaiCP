namespace Sekai
{
	public static class UserInformationUtility
	{
		public static void UpdateLoginStatus(LoginStatus loginStatus, APICore<PutUserLoginStatusRequest, SuiteUserCommonResponse>.OnAPIEventHandler onFinish = null)
		{
		}

		public static void UpdateUserConfig(bool isDisplay, FriendRequestStatus status)
		{
			PostUserConfigRequest postUserConfigRequest = new PostUserConfigRequest();
			postUserConfigRequest.defaultMusicType = null;
			bool? flag = null;
			postUserConfigRequest.isDisplayLoginStatus = isDisplay;
			postUserConfigRequest.friendRequestScope = status.ToString();
		}
	}
}
