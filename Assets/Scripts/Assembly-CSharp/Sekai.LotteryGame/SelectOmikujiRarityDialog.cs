using System.Collections.Generic;
using Beebyte.Obfuscator;
using UnityEngine;

namespace Sekai.LotteryGame
{
	public class SelectOmikujiRarityDialog : global::Sekai.Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject prefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform prefabRoot;

		private global::System.Collections.Generic.List<global::Sekai.UnitType> orderUnitTypes;

		public SelectOmikujiRarityButton.ClickEvent OnSelected { get; set; } = new SelectOmikujiRarityButton.ClickEvent();

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::System.Collections.Generic.List<global::Sekai.LotteryGame.UserOmikuji>> omikujiTable)
		{
			orderUnitTypes = new global::System.Collections.Generic.List<global::Sekai.UnitType>(omikujiTable.Keys);
			orderUnitTypes.Sort((global::Sekai.UnitType a, global::Sekai.UnitType b) => global::Sekai.UnitUtility.GetSeq(a) - global::Sekai.UnitUtility.GetSeq(b));
			prefab.SetActive(value: false);
			foreach (global::Sekai.UnitType orderUnitType in orderUnitTypes)
			{
				global::UnityEngine.GameObject gameObject = global::UnityEngine.Object.Instantiate(prefab, prefabRoot);
				gameObject.SetActive(value: true);
				SelectOmikujiUnitGroup component = gameObject.GetComponent<SelectOmikujiUnitGroup>();
				global::System.Collections.Generic.List<global::Sekai.LotteryGame.MasterOmikuji> list = new global::System.Collections.Generic.List<global::Sekai.LotteryGame.MasterOmikuji>(omikujiTable[orderUnitType].Count);
				for (int num = 0; num < omikujiTable[orderUnitType].Count; num++)
				{
					list.Add(LotteryGameUtility.GetMasterOmikujOf(omikujiTable[orderUnitType][num].omikujiId));
				}
				component.OnSelected.RemoveAllListeners();
				component.OnSelected.AddListener((MasterOmikuji master) =>
				{
					OnSelected.Invoke(master);
					base.Close();
				});
				component.Refresh(global::Sekai.UnitUtility.GetName(orderUnitType), list);
			}
		}
	}
}
