using Beebyte.Obfuscator;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Sekai.LotteryGame
{
	public class SelectOmikujiRarityButton : global::UnityEngine.MonoBehaviour
	{
		public class ClickEvent : global::UnityEngine.Events.UnityEvent<global::Sekai.LotteryGame.MasterOmikuji>
		{
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh text;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		private MasterOmikuji cacheData;

		public ClickEvent OnClick { get; private set; } = new ClickEvent();

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(MasterOmikuji masterData)
		{
			cacheData = masterData;
			string text = masterData.fortuneType.ToUpper();
			this.text.SetWordingText("WORD_" + text);
		}

		private void OnEnable()
		{
			button.onClick.AddListener(() =>
			{
				OnClick.Invoke(cacheData);
			});
		}

		private void OnDisable()
		{
			button.onClick.RemoveAllListeners();
		}
	}
}
