using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class AllPerfectContentView : GeneralContentViewBase
	{
		private readonly string ZERO = "0";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText easyText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText normalText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText hardText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText expertText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText masterText;

		public override void Setup(global::Sekai.GetUserProfileResponse source)
		{
			global::Sekai.UserMusicResult[] userMusicResults = source.userMusicResults;
			global::Sekai.UI.CustomText customText = easyText;
			string text = userMusicResults?.Count((global::Sekai.UserMusicResult x) => x.MusicDifficulty == global::Sekai.MusicDifficulty.easy && x.fullPerfectFlg).ToString();
			if (text == null)
			{
				text = ZERO;
			}
			customText.text = text;
			global::Sekai.UserMusicResult[] userMusicResults2 = source.userMusicResults;
			global::Sekai.UI.CustomText customText2 = normalText;
			string text2 = userMusicResults2?.Count((global::Sekai.UserMusicResult x) => x.MusicDifficulty == global::Sekai.MusicDifficulty.normal && x.fullPerfectFlg).ToString();
			if (text2 == null)
			{
				text2 = ZERO;
			}
			customText2.text = text2;
			global::Sekai.UserMusicResult[] userMusicResults3 = source.userMusicResults;
			global::Sekai.UI.CustomText customText3 = hardText;
			string text3 = userMusicResults3?.Count((global::Sekai.UserMusicResult x) => x.MusicDifficulty == global::Sekai.MusicDifficulty.hard && x.fullPerfectFlg).ToString();
			if (text3 == null)
			{
				text3 = ZERO;
			}
			customText3.text = text3;
			global::Sekai.UserMusicResult[] userMusicResults4 = source.userMusicResults;
			global::Sekai.UI.CustomText customText4 = expertText;
			string text4 = userMusicResults4?.Count((global::Sekai.UserMusicResult x) => x.MusicDifficulty == global::Sekai.MusicDifficulty.expert && x.fullPerfectFlg).ToString();
			if (text4 == null)
			{
				text4 = ZERO;
			}
			customText4.text = text4;
			global::Sekai.UserMusicResult[] userMusicResults5 = source.userMusicResults;
			global::Sekai.UI.CustomText customText5 = masterText;
			string text5 = userMusicResults5?.Count((global::Sekai.UserMusicResult x) => x.MusicDifficulty == global::Sekai.MusicDifficulty.master && x.fullPerfectFlg).ToString();
			if (text5 == null)
			{
				text5 = ZERO;
			}
			customText5.text = text5;
		}

		public override void Setup(global::Sekai.GetAnotherProfileResponse source)
		{
			global::Sekai.UI.CustomText customText = easyText;
			string text = source.userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.easy.ToString())?.fullCombo.ToString();
			if (text == null)
			{
				text = ZERO;
			}
			customText.text = text;
			global::Sekai.UI.CustomText customText2 = normalText;
			string text2 = source.userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.normal.ToString())?.fullCombo.ToString();
			if (text2 == null)
			{
				text2 = ZERO;
			}
			customText2.text = text2;
			global::Sekai.UI.CustomText customText3 = hardText;
			string text3 = source.userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.hard.ToString())?.fullCombo.ToString();
			if (text3 == null)
			{
				text3 = ZERO;
			}
			customText3.text = text3;
			global::Sekai.UI.CustomText customText4 = expertText;
			string text4 = source.userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.expert.ToString())?.fullCombo.ToString();
			if (text4 == null)
			{
				text4 = ZERO;
			}
			customText4.text = text4;
			global::Sekai.UI.CustomText customText5 = masterText;
			string text5 = source.userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.master.ToString())?.fullCombo.ToString();
			if (text5 == null)
			{
				text5 = ZERO;
			}
			customText5.text = text5;
		}

		public override void Release()
		{
		}
	}
}
