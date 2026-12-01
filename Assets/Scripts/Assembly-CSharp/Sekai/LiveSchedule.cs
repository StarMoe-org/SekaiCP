namespace Sekai
{
	public struct LiveSchedule
	{
		public int ScheduleId;

		public int LiveId;

		public VirtualLiveType VirtualLiveType;

		public LiveSchedule(int scheduleId, int liveId, VirtualLiveType virtualLiveType)
		{
			this.ScheduleId = scheduleId;
			this.LiveId = liveId;
			this.VirtualLiveType = virtualLiveType;
		}
	}
}
