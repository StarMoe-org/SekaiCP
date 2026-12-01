using UnityEngine;

namespace Sekai.CustomProfile
{
	public class MusicClearInfoContentView : GeneralContentViewBase
	{
		[global::UnityEngine.SerializeField]
		private GeneralContentViewBase[] children;

		public override void Setup(global::Sekai.GetUserProfileResponse source)
		{
			GeneralContentViewBase[] array = children;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				array[(nint)num2].Setup(source);
				array = children;
				num++;
				num2++;
			}
		}

		public override void Setup(global::Sekai.GetAnotherProfileResponse source)
		{
			GeneralContentViewBase[] array = children;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				array[(nint)num2].Setup(source);
				array = children;
				num++;
				num2++;
			}
		}

		public override void Release()
		{
			GeneralContentViewBase[] array = children;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				array[(nint)num2].Release();
				array = children;
				num++;
				num2++;
			}
		}
	}
}
