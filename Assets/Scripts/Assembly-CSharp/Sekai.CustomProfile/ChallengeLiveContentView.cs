using System.Linq;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class ChallengeLiveContentView : GeneralContentViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCharacterIcon soloIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh soloHighScore;

		public override void Setup(global::Sekai.GetUserProfileResponse source)
		{
			global::Sekai.UserChallengeLiveSoloResult userChallengeLiveSoloResult = source.userChallengeLiveSoloResults?.OrderByDescending((global::Sekai.UserChallengeLiveSoloResult x) => x.highScore).FirstOrDefault();
			global::UnityEngine.GameObject gameObject = soloIcon.gameObject;
			global::Sekai.UI.CustomTextMesh customTextMesh;
			string value;
			if (userChallengeLiveSoloResult != null)
			{
				gameObject.SetActive(value: true);
				soloIcon.CharacterId = userChallengeLiveSoloResult.characterId;
				customTextMesh = soloHighScore;
				value = userChallengeLiveSoloResult.highScore.ToString();
			}
			else
			{
				gameObject.SetActive(value: false);
				customTextMesh = soloHighScore;
				value = "0";
			}
			customTextMesh.SetText(value);
			soloHighScore.gameObject.SetActive(value: true);
		}

		public override void Setup(global::Sekai.GetAnotherProfileResponse source)
		{
			global::Sekai.UIPartsCharacterIcon uIPartsCharacterIcon = soloIcon;
			global::Sekai.UserChallengeLiveSoloResult userChallengeLiveSoloResult = source.userChallengeLiveSoloResult;
			global::UnityEngine.GameObject gameObject = uIPartsCharacterIcon.gameObject;
			global::Sekai.UI.CustomTextMesh customTextMesh;
			string value;
			if (userChallengeLiveSoloResult != null)
			{
				gameObject.SetActive(value: true);
				soloIcon.CharacterId = userChallengeLiveSoloResult.characterId;
				customTextMesh = soloHighScore;
				value = userChallengeLiveSoloResult.highScore.ToString();
			}
			else
			{
				gameObject.SetActive(value: false);
				customTextMesh = soloHighScore;
				value = "0";
			}
			customTextMesh.SetText(value);
			soloHighScore.gameObject.SetActive(value: true);
		}

		public override void Release()
		{
		}
	}
}
