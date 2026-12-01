using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class SnippetMasterIngameCutinCharactersData : global::System.IDisposable
	{
		[global::MessagePack.KeyAttribute("ingameCutinCharacters")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameCutinCharacters> ingameCutinCharacters;

		public void Dispose()
		{
			ingameCutinCharacters?.Clear();
			ingameCutinCharacters = null;
		}

		public SnippetMasterIngameCutinCharactersData()
		{
			ingameCutinCharacters = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameCutinCharacters>();
		}
	}
}
