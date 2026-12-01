using System.Collections.Generic;
using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class StreamingLiveLocalCacheData
	{
		private static StreamingLiveLocalCacheData cache;

		[global::MessagePack.KeyAttribute(0)]
		public global::System.Collections.Generic.List<int> EnterCutsceneReadIds { get; set; }

		[global::MessagePack.KeyAttribute(1)]
		public global::System.Collections.Generic.List<int> ExitCutsceneReadIds { get; set; }

		public StreamingLiveLocalCacheData()
		{
			EnterCutsceneReadIds = new global::System.Collections.Generic.List<int>();
			ExitCutsceneReadIds = new global::System.Collections.Generic.List<int>();
		}

		public static StreamingLiveLocalCacheData LoadFromStorage()
		{
			StreamingLiveLocalCacheData streamingLiveLocalCacheData = cache;
			if (streamingLiveLocalCacheData == null)
			{
				StreamingLiveLocalCacheData streamingLiveLocalCacheData2 = PersistentDataUtility.Load<StreamingLiveLocalCacheData>();
				if (streamingLiveLocalCacheData2 == null)
				{
					streamingLiveLocalCacheData2 = new StreamingLiveLocalCacheData();
				}
				cache = streamingLiveLocalCacheData2;
				streamingLiveLocalCacheData = cache;
			}
			return streamingLiveLocalCacheData;
		}

		public static void DeleteCache()
		{
			cache = null;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(StreamingLiveLocalCacheData data)
		{
			bool flag = PersistentDataUtility.Save(data);
			cache = null;
		}
	}
}
