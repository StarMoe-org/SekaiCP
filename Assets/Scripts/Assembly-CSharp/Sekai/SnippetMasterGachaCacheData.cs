using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using MessagePack;
using Sekai.ApiData;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class SnippetMasterGachaCacheData : global::System.IDisposable
	{
		[global::MessagePack.KeyAttribute("gachas")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGacha> gachas;

		[global::MessagePack.KeyAttribute("gachaBonuses")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaBonus> gachaBonuses;

		[global::MessagePack.KeyAttribute("gachaBonusPoints")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaBonusPoint> gachaBonusPoints;

		[global::MessagePack.KeyAttribute("gachaExtras")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaExtra> gachaExtras;

		[global::MessagePack.KeyAttribute("giftGachaExchanges")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGiftGachaExchange> giftGachaExchanges;

		[global::MessagePack.KeyAttribute("gachaTabs")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaTabParent> gachaTabs;

		[global::MessagePack.KeyAttribute("gachaBonusItemReceivableRewards")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup> gachaBonusItemReceivableRewards;

		[global::MessagePack.KeyAttribute("gachaBonusRewardItemGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterGachaBonusRewardItemGroup> gachaBonusRewardItemGroups;

		[global::MessagePack.KeyAttribute("gachaFreebieGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaFreebieGroup> gachaFreebieGroups;

		[global::MessagePack.KeyAttribute("gachaCharacterBonuses")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCharacterBonus> gachaCharacterBonuses;

		[global::MessagePack.KeyAttribute("rateChoiceGachaWishes")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterRateChoiceGachaWish> rateChoiceGachaWishes;

		public void Dispose()
		{
			gachas.Clear();
			gachaBonuses.Clear();
			gachaBonusPoints.Clear();
			gachaExtras.Clear();
			giftGachaExchanges.Clear();
			gachaTabs.Clear();
			gachaBonusItemReceivableRewards.Clear();
			gachaBonusRewardItemGroups.Clear();
			gachaFreebieGroups.Clear();
			gachaCharacterBonuses?.Clear();
			rateChoiceGachaWishes.Clear();
			gachas = null;
			gachaBonuses = null;
			gachaBonusPoints = null;
			gachaExtras = null;
			giftGachaExchanges = null;
			gachaTabs = null;
			gachaBonusRewardItemGroups = null;
			gachaCharacterBonuses = null;
			rateChoiceGachaWishes = null;
		}

		public SnippetMasterGachaCacheData(int gachaCount, int bonusCount, int bonusPointCount, int extraCount, int giftExchangeCount, int tabCount, int bonusItemReceivableRewardGroupCount, int bonusRewardItemGroupCount, int gachaFreebieGroupCount, int characterBonusCount, int rateChoiceGachaWishCount)
		{
			gachas = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGacha>(gachaCount);
			gachaBonuses = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaBonus>(bonusCount);
			gachaBonusPoints = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaBonusPoint>(bonusPointCount);
			gachaExtras = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaExtra>(extraCount);
			giftGachaExchanges = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGiftGachaExchange>(giftExchangeCount);
			gachaTabs = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaTabParent>(tabCount);
			gachaBonusItemReceivableRewards = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup>(bonusItemReceivableRewardGroupCount);
			gachaBonusRewardItemGroups = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterGachaBonusRewardItemGroup>(bonusRewardItemGroupCount);
			gachaFreebieGroups = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaFreebieGroup>(gachaFreebieGroupCount);
			gachaCharacterBonuses = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCharacterBonus>(characterBonusCount);
			rateChoiceGachaWishes = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterRateChoiceGachaWish>(rateChoiceGachaWishCount);
		}

		public SnippetMasterGachaCacheData()
		{
			gachas = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGacha>();
			gachaBonuses = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaBonus>();
			gachaBonusPoints = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaBonusPoint>();
			gachaExtras = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaExtra>();
			giftGachaExchanges = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGiftGachaExchange>();
			gachaTabs = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaTabParent>();
			gachaBonusItemReceivableRewards = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup>();
			gachaBonusRewardItemGroups = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterGachaBonusRewardItemGroup>();
			gachaFreebieGroups = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaFreebieGroup>();
			gachaCharacterBonuses = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGachaCharacterBonus>();
			rateChoiceGachaWishes = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterRateChoiceGachaWish>();
		}
	}
}
