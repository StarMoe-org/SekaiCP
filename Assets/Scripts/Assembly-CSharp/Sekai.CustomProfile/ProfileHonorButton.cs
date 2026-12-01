using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.RankLive;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class ProfileHonorButton : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public int Seq { get; }

			public global::Sekai.HonorType HonorType { get; }

			public int Id { get; }

			public int BondsGroupId { get; set; }

			public int Level { get; }

			public global::Sekai.HonorViewType BondsHonorViewType { get; }

			public int BondsHonorWordId { get; }

			public ViewData(int seq, int id, int level)
			{
				HonorType = global::Sekai.HonorType.normal;
				Id = id;
				Seq = seq;
				Level = level;
			}

			public ViewData(int seq, int id, int level, global::Sekai.HonorViewType bondsHonorViewType, int bondsHonorWordId)
			{
				HonorType = global::Sekai.HonorType.bonds;
				Id = id;
				Level = level;
				BondsHonorViewType = bondsHonorViewType;
				Seq = seq;
				BondsHonorWordId = bondsHonorWordId;
				BondsGroupId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondsHonor(id).bondsGroupId;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform honorParent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsLoadingCircle loadIndicator;

		private int dataIndex;

		private global::Sekai.IUIPartsHonor activeHonor;

		private global::System.Collections.Generic.Dictionary<global::Sekai.HonorType, global::System.Collections.Generic.Dictionary<string, global::Sekai.IUIPartsHonor>> instanceTable = new global::System.Collections.Generic.Dictionary<global::Sekai.HonorType, global::System.Collections.Generic.Dictionary<string, global::Sekai.IUIPartsHonor>>();

		public global::System.Action<int> OnSelected { get; set; }

		public global::Sekai.IUIPartsHonor ActiveHonor => activeHonor;

		public async global::Cysharp.Threading.Tasks.UniTask RefreshAsync(int dataIndex, ViewData viewData, bool enableButton)
		{
			global::Sekai.UI.CustomButton customButton = button;
			this.dataIndex = dataIndex;
			customButton.enabled = enableButton;
			global::Sekai.IUIPartsHonor iUIPartsHonor = activeHonor;
			if (iUIPartsHonor != null)
			{
				iUIPartsHonor.KillIfLoading();
				activeHonor.SetActive(active: false);
			}
			global::System.Collections.Generic.Dictionary<string, global::Sekai.IUIPartsHonor> dictionary;
			if (instanceTable.TryGetValue(viewData.HonorType, out var value))
			{
				dictionary = value;
			}
			else
			{
				global::Sekai.HonorType honorType = viewData.HonorType;
				instanceTable.Add(honorType, new global::System.Collections.Generic.Dictionary<string, global::Sekai.IUIPartsHonor>());
				dictionary = instanceTable[viewData.HonorType];
			}
			switch (viewData.HonorType)
			{
			case global::Sekai.HonorType.bonds:
			{
				global::Sekai.MasterBondsHonor masterBondsHonor = global::Sekai.BondsUtility.GetMasterBondsHonor(viewData.Id);
				if (!dictionary.TryGetValue(string.Empty, out activeHonor))
				{
					dictionary.Add(key: string.Empty, value: global::Sekai.HonorUtility.Instantiate(level: viewData.Level, master: masterBondsHonor, viewType: viewData.BondsHonorViewType, wordId: viewData.BondsHonorWordId, transform: honorParent, slot: global::Sekai.HonorSlot.main, size: global::Sekai.UIPartsHonorImage.Size.L, emitEffect: false));
					activeHonor = dictionary[string.Empty];
				}
				global::Sekai.IUIPartsHonor iUIPartsHonor2 = activeHonor;
				if (iUIPartsHonor2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (iUIPartsHonor2 is global::Sekai.UIPartsBondsHonorImage)
				{
					global::Sekai.UIPartsBondsHonorImage uIPartsBondsHonorImage = iUIPartsHonor2 as global::Sekai.UIPartsBondsHonorImage;
					uIPartsBondsHonorImage.Refresh(masterBondsHonor, viewData.BondsHonorViewType, viewData.BondsHonorWordId, viewData.Level, global::Sekai.HonorSlot.main);
				}
				break;
			}
			case global::Sekai.HonorType.normal:
			{
				global::Sekai.MasterHonor masterHonor = global::Sekai.HonorUtility.GetMasterHonor(viewData.Id);
				global::Sekai.MasterHonorGroup masterHonorGroup = global::Sekai.HonorUtility.GetMasterHonorGroup(masterHonor.groupId);
				int num = global::Sekai.HonorUtility.TryFindUserHonorMissionProgress(masterHonor, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetHonorMissionMap().Values.ToArray());
				if (!dictionary.TryGetValue(masterHonorGroup.honorType, out activeHonor))
				{
					dictionary.Add(masterHonorGroup.honorType, global::Sekai.HonorUtility.Instantiate(masterHonor, viewData.Level, num, global::Sekai.HonorSlot.main, honorParent));
					activeHonor = dictionary[masterHonorGroup.honorType];
				}
				global::Sekai.IUIPartsHonor iUIPartsHonor3 = activeHonor;
				if (iUIPartsHonor3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (iUIPartsHonor3 is global::Sekai.RankLive.UIPartsRankLiveHonorImage)
				{
					(iUIPartsHonor3 as global::Sekai.RankLive.UIPartsRankLiveHonorImage).Refresh(masterHonor, global::Sekai.RankMatchUtility.GetMasterRankMatchTier(masterHonor.honorTypeId), global::Sekai.HonorSlot.main);
				}
				else if (iUIPartsHonor3 is global::Sekai.UIPartsHonorImage)
				{
					(iUIPartsHonor3 as global::Sekai.UIPartsHonorImage).Refresh(masterHonor, viewData.Level, num, global::Sekai.HonorSlot.main);
				}
				break;
			}
			case global::Sekai.HonorType.empty:
				if (!dictionary.TryGetValue(string.Empty, out activeHonor))
				{
					dictionary.Add(key: string.Empty, value: global::Sekai.HonorUtility.InstantiateEmpty(isText: false, global::Sekai.HonorSlot.main, honorParent));
					activeHonor = dictionary[string.Empty];
				}
				break;
			}
			activeHonor.SetActive(active: true);
			SetShowLoadIndicator(show: true);
			while (activeHonor.IsLoading)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			SetShowLoadIndicator(show: false);
		}

		public void SetShowLoadIndicator(bool show)
		{
			honorParent.gameObject.SetActive(!show);
			loadIndicator.gameObject.SetActive(show);
		}

		private void Awake()
		{
			button.onClick.AddListener(() =>
			{
				global::CP.SystemUtility.SafeCallback(OnSelected, dataIndex);
			});
		}
	}
}
