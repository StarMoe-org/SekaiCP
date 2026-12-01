using System;

namespace Sekai
{
	[global::System.FlagsAttribute]
	public enum GachaDetailWishType
	{
		NORMAL = 1,
		LIMITED = 2,
		FIXED = 4,
		NOT_TYPE = 8,
		ALL = NORMAL | LIMITED | FIXED
	}
}
