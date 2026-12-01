using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class SnippetMasterVirtualLiveCacheData : global::System.IDisposable
	{
		[global::MessagePack.KeyAttribute("virtualLives")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLive> virtualLives;

		[global::MessagePack.KeyAttribute("virtualLiveSchedules")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveSchedule> virtualLiveSchedules;

		[global::MessagePack.KeyAttribute("virtualLiveBeginnerSchedules")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveBeginnerSchedule> virtualLiveBeginnerSchedules;

		public void Dispose()
		{
			virtualLives?.Clear();
			virtualLiveSchedules?.Clear();
			virtualLiveBeginnerSchedules?.Clear();
			virtualLives = null;
			virtualLiveSchedules = null;
			virtualLiveBeginnerSchedules = null;
		}

		public SnippetMasterVirtualLiveCacheData(int virtualLiveCount)
		{
			virtualLives = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLive>(virtualLiveCount);
			virtualLiveSchedules = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveSchedule>();
			virtualLiveBeginnerSchedules = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveBeginnerSchedule>();
		}

		public SnippetMasterVirtualLiveCacheData()
		{
			virtualLives = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLive>();
			virtualLiveSchedules = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveSchedule>();
			virtualLiveBeginnerSchedules = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveBeginnerSchedule>();
		}
	}
}
