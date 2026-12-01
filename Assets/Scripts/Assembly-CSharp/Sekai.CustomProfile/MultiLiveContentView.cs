using System.Linq;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class MultiLiveContentView : GeneralContentViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh mvpCount;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh superStarCount;

		public override void Setup(global::Sekai.GetUserProfileResponse source)
		{
			string text = source.userMusicResults?.Sum((global::Sekai.UserMusicResult x) => x.mvpCount).ToString();
			if (text == null)
			{
				text = string.Empty;
			}
			mvpCount.SetText(global::Sekai.WordingManager.GetFormat("WORD_COUNT", text));
			string text2 = source.userMusicResults?.Sum((global::Sekai.UserMusicResult x) => x.superStarCount).ToString();
			if (text2 == null)
			{
				text2 = string.Empty;
			}
			global::Sekai.UI.CustomTextMesh customTextMesh = superStarCount;
			object[] array = new object[1];
			if (text2 != null)
			{
				array[0] = text2;
				customTextMesh.SetText(global::Sekai.WordingManager.GetFormat("WORD_COUNT", array));
			}
			else
			{
				array[0] = text2;
				customTextMesh.SetText(global::Sekai.WordingManager.GetFormat("WORD_COUNT", array));
			}
		}

		public override void Setup(global::Sekai.GetAnotherProfileResponse source)
		{
			string text = source.userMultiLiveTopScoreCount?.mvp.ToString();
			if (text == null)
			{
				text = string.Empty;
			}
			mvpCount.SetText(global::Sekai.WordingManager.GetFormat("WORD_COUNT", text));
			string text2 = source.userMultiLiveTopScoreCount?.superStar.ToString();
			if (text2 == null)
			{
				text2 = string.Empty;
			}
			global::Sekai.UI.CustomTextMesh customTextMesh = superStarCount;
			object[] array = new object[1];
			if (text2 != null)
			{
				array[0] = text2;
				customTextMesh.SetText(global::Sekai.WordingManager.GetFormat("WORD_COUNT", array));
			}
			else
			{
				array[0] = text2;
				customTextMesh.SetText(global::Sekai.WordingManager.GetFormat("WORD_COUNT", array));
			}
		}

		public override void Release()
		{
		}
	}
}
