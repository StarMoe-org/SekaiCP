using Beebyte.Obfuscator;
using Sekai.UI;
using UnityEngine;

namespace Sekai.LotteryGame
{
	public class OmikujiRateContent : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh nameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh rateText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lineObj;

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(string name, string rate, bool activeLine)
		{
			nameText.SetText(name);
			rateText.SetText(rate);
			lineObj.SetActive(activeLine);
		}
	}
}
