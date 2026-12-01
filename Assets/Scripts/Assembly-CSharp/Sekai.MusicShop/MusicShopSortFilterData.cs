using MessagePack;

namespace Sekai.MusicShop
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MusicShopSortFilterData
	{
		public enum FilterType
		{
			MusicShop,
			AnotherVocalShop,
			MusicScoreMakerMusicSelectForCreate
		}

		[global::MessagePack.KeyAttribute("FilteredData")]
		public FilteredData FilteredData = new FilteredData();

		[global::MessagePack.IgnoreMemberAttribute]
		private FilterType _type;

		public void Setup(FilterType type)
		{
			_type = type;
			Load();
			FilteredData.VocalTypeData.Setup();
		}

		public void Load()
		{
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			MusicShopSortFilterData musicShopSortFilterData;
			switch (_type)
			{
			default:
				return;
			case FilterType.MusicShop:
				break;
			case FilterType.AnotherVocalShop:
				break;
			case FilterType.MusicScoreMakerMusicSelectForCreate:
				break;
			}
		}

		public void Save()
		{
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			switch (_type)
			{
			case FilterType.MusicShop:
				break;
			case FilterType.AnotherVocalShop:
				break;
			case FilterType.MusicScoreMakerMusicSelectForCreate:
				break;
			}
			global::Sekai.ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
		}
	}
}
