using System;
using CP;
using UnityEngine;

namespace Sekai
{
	public class MasterLessonResultSubWindowDialog
	{
		public class DataShip : DataShipBase
		{
			public int MasterRankBefore { get; }

			public int MasterRankAfter { get; }

			public DataShip(int cardId, int masterRankBefore, int masterRankAfter)
				: base(cardId)
			{
				CardDeckCutOutViewDataBase cardViewData = CardViewData;
				MasterRankBefore = masterRankBefore;
				MasterRankAfter = masterRankAfter;
				int masterRankBonus = CardUtility.GetMasterRankBonus(cardViewData.MasterCard, masterRankBefore + 1, masterRankAfter);
				BeforeTotalParam = AfterTotalParam - masterRankBonus;
			}
		}

		[global::UnityEngine.SerializeField]
		private UIPartsMasterLevel[] masterLevels;

		private void SetupRankUpView()
		{
			UIPartsMasterLevel[] array = masterLevels;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num = array.Length;
				if (num2 + 1 >= num)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
