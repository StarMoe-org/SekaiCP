using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MaterialExchangeFreebie
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("materialExchangeFreebieGroupId")]
		public int materialExchangeFreebieGroupId;

		[global::MessagePack.KeyAttribute("materialExchangeFreebieTypeId")]
		public int materialExchangeFreebieTypeId;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;
	}
}
