using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class MasterUnitStoryEpisodeGroup
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("unitEpisodeCategory")]
		public string unitEpisodeCategory;

		[global::MessagePack.KeyAttribute("outline")]
		public string outline;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType UnitType => unit.TryGetEnum<UnitType>();

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitEpisodeCategoryType UnitEpisodeCategoryType => unitEpisodeCategory.TryGetEnum<UnitEpisodeCategoryType>();

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsKeyStory => (uint)(UnitType + -2) < 5u;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType EpisodeCategoryToUnitType
		{
			get
			{
				UnitEpisodeCategoryType unitEpisodeCategoryType = UnitEpisodeCategoryType;
				if ((uint)(unitEpisodeCategoryType + -1) <= 5u)
				{
					return (unitEpisodeCategoryType + -1 == UnitEpisodeCategoryType.none) ? UnitType.piapro : ((unitEpisodeCategoryType + -1 == UnitEpisodeCategoryType.piapro) ? UnitType.light_sound : ((unitEpisodeCategoryType + -1 == UnitEpisodeCategoryType.light_sound) ? UnitType.idol : ((unitEpisodeCategoryType + -1 == UnitEpisodeCategoryType.idol) ? UnitType.street : ((unitEpisodeCategoryType + -1 != UnitEpisodeCategoryType.street) ? UnitType.school_refusal : UnitType.theme_park))));
				}
				return UnitType.none;
			}
		}
	}
}
