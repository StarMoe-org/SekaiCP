using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PaidLiveSuspendedData
	{
		[global::MessagePack.KeyAttribute("chapter")]
		public int chapter = -1;

		[global::MessagePack.KeyAttribute("startTime")]
		public float startTime;
	}
}
