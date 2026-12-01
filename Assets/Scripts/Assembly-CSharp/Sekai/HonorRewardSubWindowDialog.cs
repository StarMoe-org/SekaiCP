using System.Linq;
using Beebyte.Obfuscator;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class HonorRewardSubWindowDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform imageRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonBalloon balloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		private MasterHonor master;

		public override void OpenFromChain()
		{
			base.Open();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
		}

		public void Setup(MasterHonor master, int level)
		{
			if (master != null)
			{
				this.master = master;
				balloon.Initialize();
				button.RemoveAllAndAddListener(OnClick);
				IUIPartsHonor iUIPartsHonor = HonorUtility.Instantiate(master, level, GetLiveMasterHonorMissionProgress(master, level), HonorSlot.main, imageRoot, UIPartsHonorImage.Size.M);
				if (!IsChain)
				{
					base.Open();
				}
			}
		}

		public void Setup(UserResource resource)
		{
			Setup(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(resource.resourceId), resource.resourceLevel);
			if (!IsChain)
			{
				base.Open();
			}
		}

		public void Setup(UserResource resource, OpenSE se)
		{
			openSE = se;
			Setup(resource);
		}

		private void OnClick()
		{
			balloon.Setup(string.Format(WordingManager.Get("WORD_HONOR_GET_HOLDER"), master.name));
		}

		private int GetLiveMasterHonorMissionProgress(MasterHonor masterHonor, int level)
		{
			MasterHonor masterHonor2 = masterHonor;
			int level2 = level;
			if (masterHonor2.IsLiveMasterHonor())
			{
				return (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorMissions().Values.Where((MasterHonorMission x) =>
					{
						MasterHonor masterHonor3 = masterHonor;
						return x.honorMissionType == masterHonor3.honorMissionType;
					})
					orderby x.seq
					select x).First((MasterHonorMission x) => x.seq == level2).requirement;
			}
			return 0;
		}
	}
}
