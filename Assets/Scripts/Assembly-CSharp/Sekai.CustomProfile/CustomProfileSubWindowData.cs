using System.Collections.Generic;

namespace Sekai.CustomProfile
{
	public class CustomProfileSubWindowData
	{
		public global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.ResourceType, global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource>> UserResourcesTable { get; }

		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> Contents { get; }

		public ScreenLayerCustomProfileCardEditor Editor { get; }

		public ProfileContentViewBase EditTarget { get; }

		public CustomProfileSubWindowData(global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.ResourceType, global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource>> userResourcesTable = null, global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> contents = null, ScreenLayerCustomProfileCardEditor editor = null, ProfileContentViewBase editTarget = null)
		{
			UserResourcesTable = ((userResourcesTable == null) ? new global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.ResourceType, global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource>>() : userResourcesTable);
			Contents = contents;
			Editor = editor;
			EditTarget = editTarget;
		}
	}
}
