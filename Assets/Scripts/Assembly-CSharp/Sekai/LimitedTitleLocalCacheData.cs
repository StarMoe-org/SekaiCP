using System.Collections.Generic;
using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class LimitedTitleLocalCacheData
	{
		private static LimitedTitleLocalCacheData cache;

		[global::MessagePack.KeyAttribute("limitedTitles")]
		public global::System.Collections.Generic.List<global::Sekai.MasterLimitedTitleScreen> limitedTitles { get; set; }

		public LimitedTitleLocalCacheData()
		{
			limitedTitles = null;
		}

		public static LimitedTitleLocalCacheData LoadFromStorage()
		{
			LimitedTitleLocalCacheData limitedTitleLocalCacheData = cache;
			if (limitedTitleLocalCacheData == null)
			{
				LimitedTitleLocalCacheData limitedTitleLocalCacheData2 = PersistentDataUtility.Load<LimitedTitleLocalCacheData>();
				if (limitedTitleLocalCacheData2 == null)
				{
					limitedTitleLocalCacheData2 = new LimitedTitleLocalCacheData();
				}
				cache = limitedTitleLocalCacheData2;
				limitedTitleLocalCacheData = cache;
			}
			return limitedTitleLocalCacheData;
		}

		public static void DeleteCache()
		{
			cache = null;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(LimitedTitleLocalCacheData data)
		{
			bool flag = PersistentDataUtility.Save(data);
			cache = null;
		}
	}
}
