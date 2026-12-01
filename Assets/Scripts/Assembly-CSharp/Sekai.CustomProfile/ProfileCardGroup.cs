using System.Collections.Generic;

namespace Sekai.CustomProfile
{
	public class ProfileCardGroup
	{
		public string name = string.Empty;

		public global::System.Collections.Generic.List<(int cardId, string thumbnailPath, global::Sekai.CustomProfile.ProfileCardData data)> cardInfoTuples;

		public ProfileCardGroup(string name, global::System.Collections.Generic.List<(int cardId, string thumbnailPath, global::Sekai.CustomProfile.ProfileCardData data)> cardInfoTuples)
		{
			this.name = name;
			this.cardInfoTuples = cardInfoTuples;
		}

		public ProfileCardGroup()
		{
			name = string.Empty;
			cardInfoTuples = new global::System.Collections.Generic.List<(int, string, global::Sekai.CustomProfile.ProfileCardData)>();
		}
	}
}
