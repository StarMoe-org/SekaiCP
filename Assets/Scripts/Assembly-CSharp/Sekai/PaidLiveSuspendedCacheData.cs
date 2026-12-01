using System.Collections.Generic;
using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class PaidLiveSuspendedCacheData
	{
		private static PaidLiveSuspendedCacheData cache;

		[global::MessagePack.KeyAttribute("paidLiveSuspendedData")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.PaidLiveSuspendedData> paidLiveSuspendedData { get; set; }

		public PaidLiveSuspendedCacheData()
		{
			paidLiveSuspendedData = new global::System.Collections.Generic.Dictionary<int, global::Sekai.PaidLiveSuspendedData>();
		}

		public static PaidLiveSuspendedCacheData LoadFromStorage()
		{
			PaidLiveSuspendedCacheData paidLiveSuspendedCacheData = cache;
			if (paidLiveSuspendedCacheData == null)
			{
				cache = PersistentDataUtility.Load<PaidLiveSuspendedCacheData>();
				paidLiveSuspendedCacheData = cache;
				if (paidLiveSuspendedCacheData != null)
				{
					return paidLiveSuspendedCacheData;
				}
				paidLiveSuspendedCacheData = (cache = new PaidLiveSuspendedCacheData());
			}
			return paidLiveSuspendedCacheData;
		}

		public static void SetData(PaidLiveSuspendedData data, int masterStreamingLiveArchiveId)
		{
			PaidLiveSuspendedCacheData paidLiveSuspendedCacheData = LoadFromStorage();
			bool flag = paidLiveSuspendedCacheData.paidLiveSuspendedData.ContainsKey(masterStreamingLiveArchiveId);
			global::System.Collections.Generic.Dictionary<int, global::Sekai.PaidLiveSuspendedData> dictionary = paidLiveSuspendedCacheData.paidLiveSuspendedData;
			if (flag)
			{
				dictionary[masterStreamingLiveArchiveId] = data;
			}
			else
			{
				dictionary.Add(masterStreamingLiveArchiveId, data);
			}
			SaveToStorage(paidLiveSuspendedCacheData);
		}

		public static PaidLiveSuspendedData GetData(int masterStreamingLiveArchiveId)
		{
			PaidLiveSuspendedCacheData paidLiveSuspendedCacheData = LoadFromStorage();
			if (paidLiveSuspendedCacheData.paidLiveSuspendedData.ContainsKey(masterStreamingLiveArchiveId))
			{
				return paidLiveSuspendedCacheData.paidLiveSuspendedData[masterStreamingLiveArchiveId];
			}
			return null;
		}

		public static void RemoveData(int masterStreamingLiveArchiveId)
		{
			PaidLiveSuspendedCacheData paidLiveSuspendedCacheData = LoadFromStorage();
			if (paidLiveSuspendedCacheData.paidLiveSuspendedData.ContainsKey(masterStreamingLiveArchiveId))
			{
				bool flag = paidLiveSuspendedCacheData.paidLiveSuspendedData.Remove(masterStreamingLiveArchiveId);
			}
			SaveToStorage(paidLiveSuspendedCacheData);
		}

		public static void DeleteCache()
		{
			cache = null;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(PaidLiveSuspendedCacheData data)
		{
			bool flag = PersistentDataUtility.Save(data);
			cache = null;
		}
	}
}
