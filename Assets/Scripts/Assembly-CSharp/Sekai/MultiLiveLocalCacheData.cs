using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class MultiLiveLocalCacheData
	{
		private static MultiLiveLocalCacheData cache;

		[global::MessagePack.KeyAttribute("PenaltyJudgeStartAt")]
		public long PenaltyJudgeStartAt;

		[global::MessagePack.KeyAttribute("IsPlaying")]
		public bool IsPlaying { get; set; }

		[global::MessagePack.KeyAttribute("LiveId")]
		public string LiveId { get; set; }

		public MultiLiveLocalCacheData()
		{
			IsPlaying = false;
			LiveId = string.Empty;
		}

		public static MultiLiveLocalCacheData LoadFromStorage()
		{
			MultiLiveLocalCacheData multiLiveLocalCacheData = cache;
			if (multiLiveLocalCacheData == null)
			{
				MultiLiveLocalCacheData multiLiveLocalCacheData2 = PersistentDataUtility.Load<MultiLiveLocalCacheData>();
				if (multiLiveLocalCacheData2 == null)
				{
					multiLiveLocalCacheData2 = new MultiLiveLocalCacheData();
				}
				cache = multiLiveLocalCacheData2;
				multiLiveLocalCacheData = cache;
			}
			return multiLiveLocalCacheData;
		}

		public static void DeleteCache()
		{
			cache = null;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(MultiLiveLocalCacheData data)
		{
			bool flag = PersistentDataUtility.Save(data);
			cache = null;
		}
	}
}
