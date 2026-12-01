using System;
using MessagePack;

namespace Sekai.CustomProfile
{
	[global::System.SerializableAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ObjectData
	{
		[global::MessagePack.KeyAttribute("position")]
		public Float3 position;

		[global::MessagePack.KeyAttribute("scale")]
		public Float3 scale;

		[global::MessagePack.KeyAttribute("rotation")]
		public Float4 rotation;

		[global::MessagePack.KeyAttribute("layer")]
		public int layer;

		[global::MessagePack.KeyAttribute("lock")]
		public bool isLock;

		[global::MessagePack.KeyAttribute("visible")]
		public bool visible;

		public ObjectData()
		{
			position = new Float3(default);
			scale = new Float3(default);
			rotation = new Float4(default);
			layer = 0;
			isLock = false;
			visible = false;
		}

		public ObjectData(ProfileContentViewBase content)
		{
			position = new Float3(content.RectTransform.localPosition);
			scale = new Float3(content.RectTransform.localScale);
			rotation = new Float4(content.RectTransform.rotation);
			layer = content.Layer;
			isLock = content.Lock;
			visible = content.Visible;
		}
	}
}
