namespace Sekai.CustomProfile
{
	public struct SelectContentInfo
	{
		public ContentType contentType;

		public ResourceCollectionType resourceCollectionType;

		public byte[] data;

		public bool IsValid
		{
			get
			{
				if (contentType != ContentType.Invalid)
				{
					return data != null;
				}
				return false;
			}
		}

		public SelectContentInfo(ContentType type, byte[] data)
		{
			this = default;
			this.contentType = type;
			this.data = data;
		}

		public SelectContentInfo(ContentType type, ResourceCollectionType resourceCollectionType, byte[] data)
		{
			this.contentType = type;
			this.resourceCollectionType = resourceCollectionType;
			this.data = data;
		}
	}
}
