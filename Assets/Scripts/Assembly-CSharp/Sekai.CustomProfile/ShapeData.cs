using System;
using MessagePack;
using Sekai.UI;

namespace Sekai.CustomProfile
{
	[global::System.SerializableAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ShapeData
	{
		[global::MessagePack.KeyAttribute("objectData")]
		public ObjectData objectData;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("colorId")]
		public int colorId;

		[global::MessagePack.KeyAttribute("outlineColorId")]
		public int outlineColorId;

		[global::MessagePack.KeyAttribute("alpha")]
		public float alpha;

		[global::MessagePack.KeyAttribute("outlineAlpha")]
		public float outlineAlpha;

		[global::MessagePack.KeyAttribute("outlineSize")]
		public float outlineSize;

		public ShapeData()
		{
			objectData = new ObjectData();
			id = 0;
		}

		public ShapeData(ColorShapeContentViewBase content)
		{
			objectData = new ObjectData(content);
			id = content.DataId;
			int mainColorId = content.MainColorId;
			int num = content.OutlineColorId;
			colorId = mainColorId;
			outlineColorId = num;
			alpha = content.MainAlpha;
			global::Sekai.UI.DistanceFieldImage image = content.image;
			outlineAlpha = image.OutlineColor.a;
			outlineSize = image.OutlineFillRatio / 0.95f;
		}
	}
}
