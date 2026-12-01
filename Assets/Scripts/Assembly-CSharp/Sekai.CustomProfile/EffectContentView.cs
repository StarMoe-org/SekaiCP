namespace Sekai.CustomProfile
{
	public class EffectContentView : ProfileContentViewBase
	{
		public override float Alpha
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public override bool Editable { get; set; }

		public override ContentType Type => ContentType.Invalid;

		public int DataId { get; set; }
	}
}
