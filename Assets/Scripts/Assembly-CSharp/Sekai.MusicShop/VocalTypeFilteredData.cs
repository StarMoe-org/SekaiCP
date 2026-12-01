using System.Collections.Generic;
using System.Linq;
using CP;
using MessagePack;

namespace Sekai.MusicShop
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class VocalTypeFilteredData
	{
		[global::MessagePack.KeyAttribute("VirtualSingerGameCharacterIds")]
		public global::System.Collections.Generic.HashSet<int> VirtualSingerGameCharacterIds;

		[global::MessagePack.KeyAttribute("VirtualSingerOutSide")]
		public bool VirtualSingerOutSide = true;

		[global::MessagePack.KeyAttribute("SekaiCharacterIds")]
		public global::System.Collections.Generic.List<int> SekaiCharacterIds;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsAllVirtualSingerCharacter
		{
			get
			{
				if (IsAllVirtualSingerGameCharacter)
				{
					return VirtualSingerOutSide;
				}
				return false;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsAllVirtualSingerGameCharacter
		{
			get
			{
				int[] array = VirtualSingerGameCharacterAllIds;
				return VirtualSingerGameCharacterIds.Count == array.Length;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsAllSekaiCharacter
		{
			get
			{
				int[] array = SekaiCharacterAllIds;
				return SekaiCharacterIds.Count == array.Length;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		private int[] VirtualSingerGameCharacterAllIds { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		private int[] SekaiCharacterAllIds { get; set; }

		public VocalTypeFilteredData()
		{
		}

		public VocalTypeFilteredData(VocalTypeFilteredData filteredData)
		{
			VirtualSingerGameCharacterAllIds = (from x in global::Sekai.CharacterUtility.GetUnitCharacters(global::Sekai.UnitType.piapro)
				select x.id).ToArray();
			SekaiCharacterAllIds = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterList()
				select x.id).ToArray();
			VirtualSingerGameCharacterIds = filteredData.VirtualSingerGameCharacterIds.ToHashSet();
			SekaiCharacterIds = filteredData.SekaiCharacterIds.ToList();
			VirtualSingerOutSide = filteredData.VirtualSingerOutSide;
		}

		public void Setup()
		{
			VirtualSingerGameCharacterAllIds = (from x in global::Sekai.CharacterUtility.GetUnitCharacters(global::Sekai.UnitType.piapro)
				select x.id).ToArray();
			if (VirtualSingerGameCharacterIds == null)
			{
				VirtualSingerGameCharacterIds = VirtualSingerGameCharacterAllIds.ToHashSet();
			}
			SekaiCharacterAllIds = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterList()
				select x.id).ToArray();
			if (SekaiCharacterIds == null)
			{
				SekaiCharacterIds = SekaiCharacterAllIds.ToList();
			}
		}
	}
}
