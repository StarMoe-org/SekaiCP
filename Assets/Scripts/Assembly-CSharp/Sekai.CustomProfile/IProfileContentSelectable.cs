using System;

namespace Sekai.CustomProfile
{
	public interface IProfileContentSelectable
	{
		global::System.Action<global::Sekai.CustomProfile.SelectContentInfo> OnSelected { get; set; }

		void Close();
	}
}
