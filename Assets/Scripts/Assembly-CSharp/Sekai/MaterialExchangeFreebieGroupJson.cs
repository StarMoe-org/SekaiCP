using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MaterialExchangeFreebieGroupJson
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("materialExchangeFreebieType")]
		public string materialExchangeFreebieType;

		[global::MessagePack.IgnoreMemberAttribute]
		public ExchangeFreebieType MaterialExchangeFreebieType => materialExchangeFreebieType.TryGetEnum<ExchangeFreebieType>();
	}
}
