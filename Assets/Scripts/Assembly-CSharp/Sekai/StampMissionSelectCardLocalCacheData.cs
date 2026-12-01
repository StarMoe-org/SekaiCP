using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class StampMissionSelectCardLocalCacheData
	{
		private static StampMissionSelectCardLocalCacheData cache;

		[global::MessagePack.KeyAttribute("campain")]
		public UserPanelMissionCampaign campain { get; set; }

		[global::MessagePack.KeyAttribute("selectedCardIds")]
		public global::System.Collections.Generic.List<global::Sekai.UserPanelMissionSheet> selectedCards { get; set; }

		public StampMissionSelectCardLocalCacheData()
		{
			selectedCards = null;
		}

		public bool Equals(global::System.Collections.Generic.List<global::Sekai.UserPanelMissionSheet> cards)
		{
			global::System.Collections.Generic.List<global::Sekai.UserPanelMissionSheet> list = selectedCards;
			if (list == null)
			{
				return list == null && cards == null;
			}
			if (cards == null)
			{
				return list == null && cards == null;
			}
			if (list.Count == cards.Count)
			{
				global::System.Collections.Generic.List<global::Sekai.UserPanelMissionSheet>.Enumerator enumerator = cards.GetEnumerator();
				int num;
				while (true)
				{
					UserPanelMissionSheet userPanelMissionSheet;
					try
					{
						if (enumerator.MoveNext())
						{
							UserPanelMissionSheet card = enumerator.Current;
							userPanelMissionSheet = selectedCards.Find((UserPanelMissionSheet x) =>
							{
								UserPanelMissionSheet userPanelMissionSheet2 = card;
								return x.panelMissionSheetId == userPanelMissionSheet2.panelMissionSheetId;
							});
							goto IL_0191;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							num = 0;
							break;
						}
						throw;
					}
					num = 10;
					IL_01ca:
					enumerator.Dispose();
					break;
					IL_0191:
					if (userPanelMissionSheet != null)
					{
						continue;
					}
					num = 9;
					goto IL_01ca;
				}
				return num != 9;
			}
			return false;
		}

		public static StampMissionSelectCardLocalCacheData LoadFromStorage()
		{
			StampMissionSelectCardLocalCacheData stampMissionSelectCardLocalCacheData = cache;
			if (stampMissionSelectCardLocalCacheData == null)
			{
				StampMissionSelectCardLocalCacheData stampMissionSelectCardLocalCacheData2 = PersistentDataUtility.Load<StampMissionSelectCardLocalCacheData>();
				if (stampMissionSelectCardLocalCacheData2 == null)
				{
					stampMissionSelectCardLocalCacheData2 = new StampMissionSelectCardLocalCacheData();
				}
				cache = stampMissionSelectCardLocalCacheData2;
				stampMissionSelectCardLocalCacheData = cache;
			}
			return stampMissionSelectCardLocalCacheData;
		}

		public static void Delete()
		{
			PersistentDataUtility.Delete<StampMissionSelectCardLocalCacheData>();
			cache = null;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(StampMissionSelectCardLocalCacheData data)
		{
			bool flag = PersistentDataUtility.Save(data);
			cache = null;
		}
	}
}
