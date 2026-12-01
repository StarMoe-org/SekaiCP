using System.Collections.Generic;
using Beebyte.Obfuscator;
using Sekai.UI;
using UnityEngine;

namespace Sekai.LotteryGame
{
	public class SelectOmikujiUnitGroup : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh text;

		[global::UnityEngine.SerializeField]
		private SelectOmikujiRarityButton rarityButtonPrefab;

		private global::System.Collections.Generic.List<global::Sekai.LotteryGame.SelectOmikujiRarityButton> buttons = new global::System.Collections.Generic.List<global::Sekai.LotteryGame.SelectOmikujiRarityButton>(12);

		public SelectOmikujiRarityButton.ClickEvent OnSelected { get; private set; } = new SelectOmikujiRarityButton.ClickEvent();

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(string unitName, global::System.Collections.Generic.List<global::Sekai.LotteryGame.MasterOmikuji> omikujis)
		{
			text.SetText(unitName);
			rarityButtonPrefab.gameObject.SetActive(value: true);
			if (omikujis.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					global::System.Collections.Generic.List<global::Sekai.LotteryGame.SelectOmikujiRarityButton> list = buttons;
					if (list.Count <= num)
					{
						SelectOmikujiRarityButton selectOmikujiRarityButton = rarityButtonPrefab;
						list.Add(global::UnityEngine.Object.Instantiate(selectOmikujiRarityButton, selectOmikujiRarityButton.transform.parent));
					}
					buttons[num].gameObject.SetActive(value: true);
					buttons[num].OnClick.RemoveAllListeners();
					buttons[num].OnClick.AddListener(OnSelected.Invoke);
					buttons[num].Refresh(omikujis[num]);
					if (num + 1 >= omikujis.Count)
					{
						break;
					}
					num++;
				}
			}
			rarityButtonPrefab.gameObject.SetActive(value: false);
			global::System.Collections.Generic.List<global::Sekai.LotteryGame.SelectOmikujiRarityButton> list2 = buttons;
			for (int num2 = omikujis.Count; num2 < list2.Count; num2++)
			{
				list2[num2].gameObject.SetActive(value: false);
				list2 = buttons;
			}
		}
	}
}
