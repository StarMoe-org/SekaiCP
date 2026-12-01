using System.Collections.Generic;
using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class InheritLimitData
	{
		private static InheritLimitData cache;

		[global::MessagePack.KeyAttribute("DetailMap")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.InheritLimitDetail> DetailMap { get; set; }

		private void Initialize()
		{
			if (DetailMap == null)
			{
				DetailMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.InheritLimitDetail>();
			}
		}

		public static void Add(int? eventId, long endAt, int count, bool isWorldBloomChapter, long restrictRank, int? gameCharacterId)
		{
			if (eventId.HasValue)
			{
				InheritLimitData inheritLimitData = LoadFromStorage();
				global::System.Collections.Generic.Dictionary<int, global::Sekai.InheritLimitDetail> dictionary = inheritLimitData.DetailMap;
				int? num = eventId;
				if (!dictionary.ContainsKey(num.Value))
				{
					global::System.Collections.Generic.Dictionary<int, global::Sekai.InheritLimitDetail> dictionary2 = inheritLimitData.DetailMap;
					int value = num.Value;
					InheritLimitDetail inheritLimitDetail = new InheritLimitDetail();
					inheritLimitDetail.eventId = num.Value;
					inheritLimitDetail.endAt = endAt;
					inheritLimitDetail.count = count;
					inheritLimitDetail.isWorldBloomChapter = isWorldBloomChapter;
					inheritLimitDetail.restrictRank = restrictRank;
					inheritLimitDetail.gameCharacterId = gameCharacterId;
					dictionary2.Add(value, inheritLimitDetail);
					SaveToStorage(inheritLimitData);
				}
			}
		}

		public static void Remove(int eventId)
		{
			InheritLimitData inheritLimitData = LoadFromStorage();
			if (inheritLimitData.DetailMap.ContainsKey(eventId))
			{
				bool flag = inheritLimitData.DetailMap.Remove(eventId);
				SaveToStorage(inheritLimitData);
			}
		}

		public static bool Exists(int eventId)
		{
			return LoadFromStorage().DetailMap.ContainsKey(eventId);
		}

		public static InheritLimitDetail Get(int eventId)
		{
			InheritLimitData inheritLimitData = LoadFromStorage();
			if (inheritLimitData.DetailMap.ContainsKey(eventId))
			{
				return inheritLimitData.DetailMap[eventId];
			}
			return null;
		}

		public static InheritLimitData LoadFromStorage()
		{
			InheritLimitData inheritLimitData = cache;
			if (inheritLimitData == null)
			{
				InheritLimitData inheritLimitData2 = PersistentDataUtility.Load<InheritLimitData>();
				if (inheritLimitData2 == null)
				{
					inheritLimitData2 = new InheritLimitData();
				}
				cache = inheritLimitData2;
				inheritLimitData = cache;
			}
			inheritLimitData.Initialize();
			return cache;
		}

		public static void DeleteCache()
		{
			cache = null;
		}

		public static void Delete()
		{
			PersistentDataUtility.Delete<InheritLimitData>();
			DeleteCache();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(InheritLimitData data)
		{
			bool flag = PersistentDataUtility.Save(data);
			cache = null;
		}
	}
}
