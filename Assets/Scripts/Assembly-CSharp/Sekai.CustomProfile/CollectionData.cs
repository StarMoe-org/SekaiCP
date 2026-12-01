using System;
using MessagePack;

namespace Sekai.CustomProfile
{
	[global::System.SerializableAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class CollectionData
	{
		[global::MessagePack.KeyAttribute("objectData")]
		public ObjectData objectData;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("targetId")]
		public int targetId;

		public CollectionData()
		{
			objectData = new ObjectData();
			id = 0;
		}

		public CollectionData(ProfileContentViewBase content)
		{
			objectData = new ObjectData(content);
			if (content is not null)
			{
				if (content is ImageContentView)
				{
					id = (content as ImageContentView).DataId;
				}
				else if (content is CollectionCustomPrefabContentView)
				{
					GenerateCollectionData collectionData = (content as CollectionCustomPrefabContentView).CollectionData;
					int num = collectionData.id;
					int num2 = collectionData.targetId;
					id = num;
					targetId = num2;
				}
			}
		}
	}
}
