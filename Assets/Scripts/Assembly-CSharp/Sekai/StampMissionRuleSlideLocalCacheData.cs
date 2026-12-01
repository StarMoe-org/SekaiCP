using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class StampMissionRuleSlideLocalCacheData
	{
		private static StampMissionRuleSlideLocalCacheData cache;

		[global::MessagePack.KeyAttribute("id")]
		public int id { get; set; }

		public static StampMissionRuleSlideLocalCacheData LoadFromStorage()
		{
			StampMissionRuleSlideLocalCacheData stampMissionRuleSlideLocalCacheData = cache;
			if (stampMissionRuleSlideLocalCacheData == null)
			{
				StampMissionRuleSlideLocalCacheData stampMissionRuleSlideLocalCacheData2 = PersistentDataUtility.Load<StampMissionRuleSlideLocalCacheData>();
				if (stampMissionRuleSlideLocalCacheData2 == null)
				{
					stampMissionRuleSlideLocalCacheData2 = new StampMissionRuleSlideLocalCacheData();
				}
				cache = stampMissionRuleSlideLocalCacheData2;
				stampMissionRuleSlideLocalCacheData = cache;
			}
			return stampMissionRuleSlideLocalCacheData;
		}

		public static void Delete()
		{
			PersistentDataUtility.Delete<StampMissionRuleSlideLocalCacheData>();
			cache = null;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(StampMissionRuleSlideLocalCacheData data)
		{
			bool flag = PersistentDataUtility.Save(data);
			cache = null;
		}

		public static void DeleteCache()
		{
			cache = null;
		}
	}
}
