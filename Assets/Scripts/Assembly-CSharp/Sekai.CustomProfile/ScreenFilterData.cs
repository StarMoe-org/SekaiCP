using System;
using MessagePack;

namespace Sekai.CustomProfile
{
	[global::System.SerializableAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ScreenFilterData
	{
		[global::MessagePack.KeyAttribute("objectData")]
		public ObjectData objectData;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		public ScreenFilterData()
		{
			objectData = new ObjectData();
			id = 0;
		}

		public ScreenFilterData(EffectContentView content)
		{
			objectData = new ObjectData(content);
			id = content.DataId;
		}
	}
}
