namespace Sekai.CustomProfile
{
	public interface IEditParameterViewController
	{
		void Setup(ScreenLayerCustomProfileCardEditor editor, CustomProfileEditParameterSubWindow parent);

		void UpdateParameter(ProfileContentViewBase content);

		void Release();
	}
}
