using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.FSM;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class CustomProfileSelectHonorSubWindow : CustomProfileSelectorSubWindowBase
	{
		public enum TabIndex
		{
			Character,
			Bonds,
			Achievement,
			Event,
			_Max
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.FixedSizeReuseScroller honorListView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsTabGroup tabGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject emptyMessage;

		private global::System.Collections.Generic.List<global::Sekai.HonorUtility.HonorGroupData> orderedHonorGroupList;

		private global::Sekai.FSM.StateMachine<global::Sekai.CustomProfile.CustomProfileSelectHonorSubWindow.TabIndex> stateMachine;

		private global::System.Action<int, int, global::Sekai.CustomProfile.ProfileHonorButton> onUpdateItemCallback;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileHonorButton> cachedInstanceTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileHonorButton>();

		private global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.CustomProfileSelectHonorSubWindow.TabIndex, global::System.Collections.Generic.List<(global::Sekai.HonorUtility.HonorGroupData groupData, global::Sekai.CustomProfile.ProfileHonorButton.ViewData viewData)>> viewDataTable;

		private TabIndex latestRefreshState;

		private global::System.Collections.Generic.HashSet<global::Sekai.CustomProfile.CustomProfileSelectHonorSubWindow.TabIndex> startedLoadAssetCahceSet = new global::System.Collections.Generic.HashSet<global::Sekai.CustomProfile.CustomProfileSelectHonorSubWindow.TabIndex>();

		private global::System.Collections.Generic.List<global::Sekai.AssetBundleLoader> cacheLoaders;

		private int scrollItemRefreshCounter;

		public void RefreshList(int dataCount)
		{
			global::Sekai.FSM.StateMachine<global::Sekai.CustomProfile.CustomProfileSelectHonorSubWindow.TabIndex> stateMachine = this.stateMachine;
			TabIndex tabIndex = latestRefreshState;
			TabIndex currentKey = stateMachine.CurrentKey;
			global::Sekai.FixedSizeReuseScroller fixedSizeReuseScroller = honorListView;
			if (tabIndex == currentKey)
			{
				fixedSizeReuseScroller.Refresh(dataCount, resetContentPosition: false);
			}
			else
			{
				SaveTabScrollPosition((int)tabIndex, fixedSizeReuseScroller);
				honorListView.Refresh(dataCount);
				RestoreTabScrollPosition((int)this.stateMachine.CurrentKey, honorListView);
			}
			TabIndex currentKey2 = this.stateMachine.CurrentKey;
			global::UnityEngine.GameObject gameObject = emptyMessage;
			latestRefreshState = currentKey2;
			gameObject.SetActive(dataCount < 1);
		}

		public void SetUpdateItemCallback(global::System.Action<int, int, global::Sekai.CustomProfile.ProfileHonorButton> callback)
		{
			onUpdateItemCallback = callback;
		}

		public void SelectHonor(GenerateHonorData generateData)
		{
			byte[] data = global::CP.BinarySerializer.Serialize(generateData);
			SelectContentInfo selectContentInfo = default;
			global::CP.SystemUtility.SafeCallback(OnSelected, new SelectContentInfo(ContentType.Honor, data));
		}

		public global::System.Collections.Generic.List<(global::Sekai.HonorUtility.HonorGroupData groupData, global::Sekai.CustomProfile.ProfileHonorButton.ViewData viewData)> GetHonorListInCurrentState()
		{
			global::Sekai.FSM.StateMachine<global::Sekai.CustomProfile.CustomProfileSelectHonorSubWindow.TabIndex> stateMachine = this.stateMachine;
			global::System.Collections.Generic.List<(global::Sekai.HonorUtility.HonorGroupData, global::Sekai.CustomProfile.ProfileHonorButton.ViewData)> list;
			if (viewDataTable.TryGetValue(stateMachine.CurrentKey, out global::System.Collections.Generic.List<(global::Sekai.HonorUtility.HonorGroupData, global::Sekai.CustomProfile.ProfileHonorButton.ViewData)> value))
			{
				list = value;
			}
			else
			{
				TabIndex currentKey = this.stateMachine.CurrentKey;
				if ((uint)currentKey <= 3u)
				{
					switch (currentKey)
					{
					case TabIndex.Event:
						list = CreateHonorViewDataBy("event");
						list.AddRange(CreateHonorViewDataBy("rank_match"));
						list.AddRange(CreateHonorViewDataBy("birthday"));
						break;
					case TabIndex.Achievement:
						list = CreateHonorViewDataBy("achievement");
						break;
					case TabIndex.Bonds:
						list = CreateBondsViewData();
						break;
					default:
						list = CreateHonorViewDataBy("character");
						break;
					}
				}
				else
				{
					list = new global::System.Collections.Generic.List<(global::Sekai.HonorUtility.HonorGroupData, global::Sekai.CustomProfile.ProfileHonorButton.ViewData)>();
				}
				global::Sekai.FSM.StateMachine<global::Sekai.CustomProfile.CustomProfileSelectHonorSubWindow.TabIndex> stateMachine2 = this.stateMachine;
				if (!startedLoadAssetCahceSet.Add(stateMachine2.CurrentKey))
				{
					return list;
				}
				global::Sekai.FSM.StateMachine<global::Sekai.CustomProfile.CustomProfileSelectHonorSubWindow.TabIndex> stateMachine3 = this.stateMachine;
				viewDataTable.Add(stateMachine3.CurrentKey, list);
				global::UnityEngine.Coroutine coroutine = StartCoroutine(CreateAssetCacheCoroutine(this.stateMachine.CurrentKey));
			}
			return list;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> RefreshItemAsync(int dataIndex, ProfileHonorButton.ViewData viewData, ProfileHonorButton instance)
		{
			scrollItemRefreshCounter++;
			instance.SetShowLoadIndicator(show: true);
			if (currentState != global::Sekai.DialogState.PlayCloseAnimation)
			{
				await instance.RefreshAsync(dataIndex, viewData, enableButton: true);
			}
			scrollItemRefreshCounter += -1;
			return true;
		}

		public override void Setup(CustomProfileSubWindowData data)
		{
			startedLoadAssetCahceSet = new global::System.Collections.Generic.HashSet<global::Sekai.CustomProfile.CustomProfileSelectHonorSubWindow.TabIndex>();
			global::System.Collections.Generic.List<global::Sekai.HonorUtility.ViewData> list = (from x in CustomProfileUtility.GetSelectableUserHonor()
				where global::Sekai.CPEditor.CPServer.Has("honors", x.MasterData.id)
				orderby x.MasterData.seq descending, x.GetHonorRarity()
				select x).ToList();
			global::System.Collections.Generic.Dictionary<int, global::Sekai.HonorUtility.HonorGroupData> dictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.HonorUtility.HonorGroupData>(list.Count);
			foreach (global::Sekai.HonorUtility.ViewData item in list)
			{
				if (!dictionary.ContainsKey(item.MasterData.groupId))
				{
					dictionary.Add(item.MasterData.groupId, new global::Sekai.HonorUtility.HonorGroupData());
				}
				dictionary[item.MasterData.groupId].AddHonor(item);
			}
			orderedHonorGroupList = dictionary.Values.ToList();
			honorListView.onUpdateItem.AddListener(OnUpdateItem);
			cacheLoaders = new global::System.Collections.Generic.List<global::Sekai.AssetBundleLoader>();
			viewDataTable = new global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.CustomProfileSelectHonorSubWindow.TabIndex, global::System.Collections.Generic.List<(global::Sekai.HonorUtility.HonorGroupData, global::Sekai.CustomProfile.ProfileHonorButton.ViewData)>>();
			stateMachine = new global::Sekai.FSM.StateMachine<global::Sekai.CustomProfile.CustomProfileSelectHonorSubWindow.TabIndex>();
			stateMachine.Add(TabIndex.Character, new SelectHonorState(this));
			stateMachine.Add(TabIndex.Event, new SelectHonorState(this));
			stateMachine.Add(TabIndex.Achievement, new SelectHonorState(this));
			stateMachine.Add(TabIndex.Bonds, new SelectBondsHonorState(this));
			tabGroup.OnSelectCell = OnToggleChange;
			tabGroup.Setup(0);
			OnToggleChange(tabGroup.CurrentSelectedIndex);
		}

		public override void Close()
		{
			StopAllCoroutines();
			base.Close();
		}

		private global::System.Collections.IEnumerator CreateAssetCacheCoroutine(TabIndex tab)
		{
			int maxLoadCount = 5;
			int currentLoadCount = 0;
			global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.CustomProfileSelectHonorSubWindow.TabIndex, global::System.Collections.Generic.List<(global::Sekai.HonorUtility.HonorGroupData, global::Sekai.CustomProfile.ProfileHonorButton.ViewData)>> dictionary = viewDataTable;
			global::System.Collections.Generic.List<(global::Sekai.HonorUtility.HonorGroupData groupData, global::Sekai.CustomProfile.ProfileHonorButton.ViewData viewData)> honors;
			int i;
			if (tab == TabIndex.Bonds)
			{
				honors = dictionary[TabIndex.Bonds];
				i = 0;
				int num = 0;
				while (num < honors.Count)
				{
					yield return null;
					global::Sekai.MasterBondsHonor masterBondsHonor = global::Sekai.BondsUtility.GetMasterBondsHonor(honors[i].viewData.Id);
					global::Sekai.MasterBondsHonorWord masterBondsHonorWord = global::Sekai.BondsUtility.GetMasterHonorWord(honors[i].viewData.BondsHonorWordId);
					currentLoadCount++;
					cacheLoaders.Add(global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(global::Sekai.BondsUtility.GetCharacterIconAssetBundleName(masterBondsHonor.gameCharacterUnitId1), (global::Sekai.AssetBundleLoader _loader) =>
					{
						currentLoadCount += -1;
					}));
					int num2;
					while (true)
					{
						num2 = currentLoadCount;
						if (num2 <= maxLoadCount)
						{
							break;
						}
						yield return null;
					}
					currentLoadCount = num2 + 1;
					cacheLoaders.Add(global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(global::Sekai.BondsUtility.GetCharacterIconAssetBundleName(masterBondsHonor.gameCharacterUnitId2), (global::Sekai.AssetBundleLoader _loader) =>
					{
						currentLoadCount += -1;
					}));
					int num3;
					while (true)
					{
						num3 = currentLoadCount;
						if (num3 <= maxLoadCount)
						{
							break;
						}
						yield return null;
					}
					global::Sekai.MasterBondsHonor masterBondsHonor2 = masterBondsHonor;
					if (masterBondsHonor2.configurableUnitVirtualSinger)
					{
						global::Sekai.UnitType characterUnitType = global::Sekai.CharacterUtility.GetCharacterUnitType(masterBondsHonor2.gameCharacterUnitId1);
						global::Sekai.UnitType characterUnitType2 = global::Sekai.CharacterUtility.GetCharacterUnitType(masterBondsHonor.gameCharacterUnitId2);
						global::Sekai.MasterBondsHonor masterBondsHonor3 = masterBondsHonor;
						int gameCharacterUnitId = masterBondsHonor3.gameCharacterUnitId1;
						int gameCharacterUnitId2 = masterBondsHonor3.gameCharacterUnitId2;
						int id = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(gameCharacterUnitId, (characterUnitType >= global::Sekai.UnitType.theme_park) ? characterUnitType : ((characterUnitType2 >= global::Sekai.UnitType.theme_park) ? characterUnitType2 : characterUnitType)).id;
						gameCharacterUnitId2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(gameCharacterUnitId2, (characterUnitType >= global::Sekai.UnitType.theme_park) ? characterUnitType : characterUnitType2).id;
						currentLoadCount++;
						cacheLoaders.Add(global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(global::Sekai.BondsUtility.GetCharacterIconAssetBundleName(id), (global::Sekai.AssetBundleLoader _loader) =>
						{
							currentLoadCount += -1;
						}));
						int num4;
						while (true)
						{
							num4 = currentLoadCount;
							if (num4 <= maxLoadCount)
							{
								break;
							}
							yield return null;
						}
						currentLoadCount = num4 + 1;
						cacheLoaders.Add(global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(global::Sekai.BondsUtility.GetCharacterIconAssetBundleName(gameCharacterUnitId2), (global::Sekai.AssetBundleLoader _loader) =>
						{
							currentLoadCount += -1;
						}));
						while (true)
						{
							num3 = currentLoadCount;
							if (num3 <= maxLoadCount)
							{
								break;
							}
							yield return null;
						}
					}
					if (masterBondsHonorWord != null)
					{
						currentLoadCount = num3 + 1;
						cacheLoaders.Add(global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(global::Sekai.AssetBundleNames.GetBondsHonorWordAssetBundleName(masterBondsHonorWord.assetbundleName, (int)(masterBondsHonor.Rarity + 1)), (global::Sekai.AssetBundleLoader _loader) =>
						{
							currentLoadCount += -1;
						}));
					}
					while (currentLoadCount > maxLoadCount)
					{
						yield return null;
					}
					int num5 = i;
					i = num5 + 1;
					num = num5 + 1;
				}
				yield break;
			}
			honors = dictionary[tab];
			i = 0;
			int num6 = 0;
			while (num6 < honors.Count)
			{
				yield return null;
				global::Sekai.MasterHonor masterHonor = global::Sekai.HonorUtility.GetMasterHonor(honors[i].viewData.Id);
				global::Sekai.MasterHonorGroup masterHonorGroup = global::Sekai.HonorUtility.GetMasterHonorGroup(masterHonor.groupId);
				bool flag = masterHonorGroup.honorType == "rank_match";
				bool isRankLiveHonor = flag;
				string assetbundleName = masterHonor.assetbundleName;
				string bundleName = ((!flag) ? global::Sekai.AssetBundleNames.GetHonorBundleName(assetbundleName) : global::Sekai.AssetBundleNames.GetRankLiveHonorBundleName(assetbundleName));
				currentLoadCount++;
				cacheLoaders.Add(global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(bundleName, (global::Sekai.AssetBundleLoader _loader) =>
				{
					currentLoadCount += -1;
				}));
				while (currentLoadCount > maxLoadCount)
				{
					yield return null;
				}
				if (!string.IsNullOrEmpty(masterHonorGroup.backgroundAssetbundleName))
				{
					currentLoadCount++;
					global::Sekai.MasterHonorGroup masterHonorGroup2 = masterHonorGroup;
					bool flag2 = isRankLiveHonor;
					string backgroundAssetbundleName = masterHonorGroup2.backgroundAssetbundleName;
					string bundleName2 = ((!flag2) ? global::Sekai.AssetBundleNames.GetHonorBundleName(backgroundAssetbundleName) : global::Sekai.AssetBundleNames.GetRankLiveHonorBundleName(backgroundAssetbundleName));
					cacheLoaders.Add(global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(bundleName2, (global::Sekai.AssetBundleLoader _loader) =>
					{
						currentLoadCount += -1;
					}));
				}
				while (currentLoadCount > maxLoadCount)
				{
					yield return null;
				}
				int num7 = i;
				i = num7 + 1;
				num6 = num7 + 1;
			}
		}

		private void OnToggleChange(int index)
		{
			stateMachine.ChangeTo((TabIndex)index);
		}

		private void OnUpdateItem(int dataIndex, int itemIndex, global::UnityEngine.GameObject obj)
		{
			ProfileHonorButton arg;
			if (cachedInstanceTable.TryGetValue(itemIndex, out var value))
			{
				arg = value;
			}
			else
			{
				cachedInstanceTable.Add(itemIndex, obj.GetComponent<ProfileHonorButton>());
				arg = cachedInstanceTable[itemIndex];
			}
			onUpdateItemCallback?.Invoke(dataIndex, itemIndex, arg);
		}

		private global::System.Collections.Generic.List<(global::Sekai.HonorUtility.HonorGroupData groupData, global::Sekai.CustomProfile.ProfileHonorButton.ViewData viewData)> CreateHonorViewDataBy(string filterType)
		{
			global::System.Collections.Generic.List<(global::Sekai.HonorUtility.HonorGroupData, global::Sekai.CustomProfile.ProfileHonorButton.ViewData)> list = new global::System.Collections.Generic.List<(global::Sekai.HonorUtility.HonorGroupData, global::Sekai.CustomProfile.ProfileHonorButton.ViewData)>(orderedHonorGroupList.Count);
			global::System.Collections.Generic.List<global::Sekai.HonorUtility.HonorGroupData>.Enumerator enumerator = orderedHonorGroupList.GetEnumerator();
			(global::Sekai.HonorUtility.HonorGroupData, ProfileHonorButton.ViewData) tuple = default;
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.HonorUtility.HonorGroupData current = enumerator.Current;
					global::Sekai.HonorUtility.ViewData mainViewData = current.MainViewData;
					if (current.MainViewData.HonorGroup == null)
					{
						global::CP.LogUtility.LogError($"称号グループが設定されていません ID: {mainViewData.UserData.honorId}");
					}
					else if (!(current.MainViewData.HonorGroup?.honorType != filterType))
					{
						global::Sekai.MasterHonor masterData = mainViewData.MasterData;
						global::Sekai.UserHonor userData = mainViewData.UserData;
						list.Add((current, new ProfileHonorButton.ViewData(id: masterData.id, seq: masterData.seq, level: userData.level)));
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			list.Sort(((global::Sekai.HonorUtility.HonorGroupData groupData, ProfileHonorButton.ViewData viewData) a, (global::Sekai.HonorUtility.HonorGroupData groupData, ProfileHonorButton.ViewData viewData) b) => a.viewData.Seq - b.viewData.Seq);
			return list;
		}

		private global::System.Collections.Generic.List<(global::Sekai.HonorUtility.HonorGroupData groupData, global::Sekai.CustomProfile.ProfileHonorButton.ViewData viewData)> CreateBondsViewData()
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<(global::Sekai.UserBondsHonor, global::Sekai.MasterBondsHonor)>> userBondHonors = global::Sekai.BondsUtility.GetUserBondHonors();
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<(global::Sekai.UserBondsHonor, global::Sekai.MasterBondsHonor)>> item2 in userBondHonors)
			{
				global::System.Comparison<(global::Sekai.UserBondsHonor, global::Sekai.MasterBondsHonor)> comparison = ((global::Sekai.UserBondsHonor userBondsHonor, global::Sekai.MasterBondsHonor masterBondsHonor) a, (global::Sekai.UserBondsHonor userBondsHonor, global::Sekai.MasterBondsHonor masterBondsHonor) b) => b.masterBondsHonor.seq - a.masterBondsHonor.seq;
				item2.Value.Sort(comparison);
			}
			global::System.Collections.Generic.List<(global::Sekai.HonorUtility.HonorGroupData, global::Sekai.CustomProfile.ProfileHonorButton.ViewData)> list = new global::System.Collections.Generic.List<(global::Sekai.HonorUtility.HonorGroupData, global::Sekai.CustomProfile.ProfileHonorButton.ViewData)>(userBondHonors.Count);
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<(global::Sekai.UserBondsHonor, global::Sekai.MasterBondsHonor)>> item3 in userBondHonors)
			{
				if (item3.Value.Count >= 1)
				{
					(global::Sekai.UserBondsHonor, global::Sekai.MasterBondsHonor) tuple = item3.Value[0];
					global::System.Collections.Generic.List<global::Sekai.MasterBondsHonorWord> list2 = global::Sekai.BondsUtility.FindMasterBondsHonorWordsHasUser(tuple.Item2.bondsGroupId);
					list2.Sort((global::Sekai.MasterBondsHonorWord a, global::Sekai.MasterBondsHonorWord b) => a.seq - b.seq);
					bool configurableUnitVirtualSinger = tuple.Item2.configurableUnitVirtualSinger;
					int count = list2.Count;
					ProfileHonorButton.ViewData item = new ProfileHonorButton.ViewData(tuple.Item2.seq, tuple.Item1.bondsHonorId, tuple.Item1.level, bondsHonorWordId: (count > 0) ? list2[0].id : 0, bondsHonorViewType: configurableUnitVirtualSinger ? global::Sekai.HonorViewType.normal_unit_virtual_singer : global::Sekai.HonorViewType.normal);
					(global::Sekai.HonorUtility.HonorGroupData, ProfileHonorButton.ViewData) tuple2 = default;
					list.Add((null, item));
				}
				else
				{
					global::CP.LogUtility.LogError("キズナ称号の情報が存在しません");
				}
			}
			return list;
		}
	}
}
