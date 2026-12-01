namespace Sekai.Honor
{
	public class HonorInfo
	{
		public readonly global::Sekai.UserHonorMission userHonorMission;

		public global::Sekai.UserProfileHonor ProfileHonor { get; }

		public bool IsValid => ProfileHonor != null;

		public HonorInfo(global::Sekai.UserProfileHonor userProfileHonor, global::Sekai.UserHonorMission userHonorMission)
		{
			ProfileHonor = userProfileHonor;
			this.userHonorMission = userHonorMission;
		}
	}
}
