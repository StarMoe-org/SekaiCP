using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class SnippetMasterCostume3DShopItem : global::System.IDisposable
	{
		[global::MessagePack.KeyAttribute("costume3dShopItems")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DShopItem> costume3dShopItems;

		public void Dispose()
		{
			costume3dShopItems?.Clear();
			costume3dShopItems = null;
		}

		public SnippetMasterCostume3DShopItem()
		{
			costume3dShopItems = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DShopItem>();
		}
	}
}
