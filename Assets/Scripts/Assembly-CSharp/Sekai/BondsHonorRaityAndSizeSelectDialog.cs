using System;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class BondsHonorRaityAndSizeSelectDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle fullSizeToggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle miniSizeToggle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject toggleRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform honorCharacterRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform honorWordsRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform honorFrameRoot;

		[global::UnityEngine.SerializeField]
		private UIPartsBondsHonorSettingCharacter uiPartsBondsHonorSettingCharacterPrefab;

		[global::UnityEngine.SerializeField]
		private UIPartsHonorSettingWord uiPartsHonorSettingWordPrefab;

		[global::UnityEngine.SerializeField]
		private UIPartsHonorSettingFrame uiPartsHonorSettingFramePrefab;

		private int bondsGroupId;

		private global::System.Collections.Generic.List<global::Sekai.UIPartsBondsHonorSettingCharacter> characterList;

		private global::System.Collections.Generic.List<global::Sekai.UIPartsHonorSettingWord> wordList;

		private global::System.Collections.Generic.List<global::Sekai.UIPartsHonorSettingFrame> frameList;

		public global::System.Action<global::Sekai.BondsUtility.BondsHonorStruct> OnSelected { get; set; }

		public HonorSlot SelectSlotType => fullSizeToggle.isOn ? HonorSlot.main : HonorSlot.sub1;

		protected override void Awake()
		{
			base.Awake();
			fullSizeToggle.isOn = true;
			miniSizeToggle.isOn = false;
			fullSizeToggle.enabled = false;
			miniSizeToggle.enabled = true;
			fullSizeToggle.onValueChanged.AddListener((bool _val) =>
			{
				OnToggleValueChanged(fullSizeToggle, _val);
				if (_val)
				{
					ChangeToggle();
				}
			});
			miniSizeToggle.onValueChanged.AddListener((bool _val) =>
			{
				OnToggleValueChanged(miniSizeToggle, _val);
				if (_val)
				{
					ChangeToggle();
				}
			});
		}

		private void ChangeToggle()
		{
			global::System.Collections.Generic.List<global::Sekai.UIPartsBondsHonorSettingCharacter> list = characterList;
			for (int num = 0; num < list.Count; num++)
			{
				UIPartsBondsHonorSettingCharacter uIPartsBondsHonorSettingCharacter = list[num];
				bool isSelected = uIPartsBondsHonorSettingCharacter.IsSelected;
				bool isOn = fullSizeToggle.isOn;
				uIPartsBondsHonorSettingCharacter.Setup(viewType: uIPartsBondsHonorSettingCharacter.honorViewType, characterId1: uIPartsBondsHonorSettingCharacter.CharacterId1, characterId2: uIPartsBondsHonorSettingCharacter.CharacterId2, honorSlot: isOn ? HonorSlot.main : HonorSlot.sub1);
				uIPartsBondsHonorSettingCharacter.IsSelected = isSelected;
				list = characterList;
			}
			global::System.Collections.Generic.List<global::Sekai.UIPartsHonorSettingFrame> list2 = frameList;
			int num2 = 0;
			HonorRarity honorRarity = HonorRarity.low;
			while (num2 < list2.Count)
			{
				UIPartsHonorSettingFrame uIPartsHonorSettingFrame = list2[num2];
				bool isSelected2 = uIPartsHonorSettingFrame.IsSelected;
				uIPartsHonorSettingFrame.Setup(uIPartsHonorSettingFrame.bondsHonor, uIPartsHonorSettingFrame.IsLock, fullSizeToggle.isOn ? HonorSlot.main : HonorSlot.sub1);
				uIPartsHonorSettingFrame.IsSelected = isSelected2;
				if (uIPartsHonorSettingFrame.IsSelected)
				{
					honorRarity = uIPartsHonorSettingFrame.bondsHonor.Rarity;
				}
				list2 = frameList;
				num2++;
			}
			honorWordsRoot.gameObject.SetActive(fullSizeToggle.isOn);
			if (fullSizeToggle.isOn)
			{
				global::System.Collections.Generic.List<global::Sekai.UIPartsHonorSettingWord> list3 = wordList;
				for (int num3 = 0; num3 < list3.Count; num3++)
				{
					UIPartsHonorSettingWord uIPartsHonorSettingWord = list3[num3];
					bool isSelected3 = uIPartsHonorSettingWord.IsSelected;
					uIPartsHonorSettingWord.Setup(uIPartsHonorSettingWord.bondsHonorWord, uIPartsHonorSettingWord.IsLock, fullSizeToggle.isOn ? HonorSlot.main : HonorSlot.sub1, (int)(honorRarity + 1));
					uIPartsHonorSettingWord.IsSelected = isSelected3;
					list3 = wordList;
				}
			}
		}

		private void OnToggleValueChanged(global::Sekai.UI.CustomToggle toggle, bool value)
		{
			toggle.enabled = !value;
			global::Sekai.UI.CustomToggle customToggle;
			if (toggle == fullSizeToggle)
			{
				miniSizeToggle.isOn = !value;
				customToggle = miniSizeToggle;
			}
			else
			{
				if (!(toggle == miniSizeToggle))
				{
					return;
				}
				fullSizeToggle.isOn = !value;
				customToggle = fullSizeToggle;
			}
			customToggle.enabled = value;
		}

		public void Setup(int bondsGroupId, bool useSizeSelector, HonorViewType selectedHonorViewType = HonorViewType.none, MasterBondsHonor selectedHonor = null, MasterBondsHonorWord selectedHonorWord = null)
		{
			try
			{
				global::UnityEngine.GameObject gameObject = toggleRoot;
				this.bondsGroupId = bondsGroupId;
				gameObject.SetActive(useSizeSelector);
				MasterBondsHonor[] masterBondsHonors = BondsUtility.FindMasterBondsHonors(bondsGroupId);
				MasterBondsHonor[] array = masterBondsHonors;
				if (array != null)
				{
					int gameCharacterUnitId = array.First().gameCharacterUnitId1;
					int gameCharacterUnitId2 = masterBondsHonors.First().gameCharacterUnitId2;
					if (BondsUtility.FindMasterBondPair(gameCharacterUnitId, gameCharacterUnitId2) != null)
					{
						MasterBondsHonorWord[] array2 = BondsUtility.FindMasterBondsHonorWords(bondsGroupId);
						characterList = new global::System.Collections.Generic.List<global::Sekai.UIPartsBondsHonorSettingCharacter>();
						wordList = new global::System.Collections.Generic.List<global::Sekai.UIPartsHonorSettingWord>();
						frameList = new global::System.Collections.Generic.List<global::Sekai.UIPartsHonorSettingFrame>();
						HonorViewType honorViewType = ((selectedHonorViewType == HonorViewType.none) ? (masterBondsHonors[0].configurableUnitVirtualSinger ? HonorViewType.normal_unit_virtual_singer : HonorViewType.normal) : selectedHonorViewType);
						int num = 0;
						while (true)
						{
							if ((uint)num > 1u || masterBondsHonors[0].configurableUnitVirtualSinger)
							{
								UIPartsBondsHonorSettingCharacter uIPartsBondsHonorSettingCharacter = UnityEngine.Object.Instantiate(uiPartsBondsHonorSettingCharacterPrefab, honorCharacterRoot);
								uIPartsBondsHonorSettingCharacter.Setup(gameCharacterUnitId, gameCharacterUnitId2, (HonorViewType)(num + 1), fullSizeToggle.isOn ? HonorSlot.main : HonorSlot.sub1);
								uIPartsBondsHonorSettingCharacter.OnClick = OnClickSettingCharacter;
								if (uIPartsBondsHonorSettingCharacter.honorViewType == honorViewType)
								{
									uIPartsBondsHonorSettingCharacter.IsSelected = true;
								}
								characterList.Add(uIPartsBondsHonorSettingCharacter);
							}
							if (num + 1 == 4)
							{
								break;
							}
							num++;
						}
						MasterBondsHonor masterBondsHonor;
						if (selectedHonor != null)
						{
							masterBondsHonor = selectedHonor;
						}
						else
						{
							int num2 = masterBondsHonors.Length;
							int i = num2 + -1;
							if (num2 + -1 >= 0)
							{
								masterBondsHonor = null;
								global::System.Func<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UserBondsHonor>, bool> func2 = default;
								int num3;
								do
								{
									UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
									global::System.Func<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UserBondsHonor>, bool> func = func2;
									global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBondsHonor> userBondsHonors = instance.userBondsHonors;
									if (func == null)
									{
										func = (func2 = (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UserBondsHonor> honor) =>
										{
											MasterBondsHonor masterBondsHonor2 = default;
											if (honor.Value == null)
											{
												throw new global::System.NullReferenceException();
											}
											masterBondsHonor2 = masterBondsHonors[i];
											return honor.Value.bondsHonorId != masterBondsHonor2.id;
										});
									}
									if (!userBondsHonors.All(func))
									{
										masterBondsHonor = masterBondsHonors.Last((MasterBondsHonor masterBondsHonor2) => global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userBondsHonors.Any((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UserBondsHonor> honor) =>
										{
											MasterBondsHonor masterBondsHonor3 = masterBondsHonor2;
											return honor.Value.bondsHonorId == masterBondsHonor3.id;
										}));
									}
									num3 = i;
									i = num3 + -1;
								}
								while (num3 + -1 >= 0);
							}
							else
							{
								masterBondsHonor = null;
							}
						}
						MasterBondsHonor[] array3 = masterBondsHonors;
						if (array3.Length >= 1)
						{
							long num4 = 0L;
							while (true)
							{
								if ((uint)num4 >= (uint)array3.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								MasterBondsHonor bondsHonor = array3[(nint)num4];
								bool isLock = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userBondsHonors.All((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UserBondsHonor> honor) =>
								{
									MasterBondsHonor masterBondsHonor2 = bondsHonor;
									return honor.Value.bondsHonorId != masterBondsHonor2.id;
								});
								UIPartsHonorSettingFrame uIPartsHonorSettingFrame = UnityEngine.Object.Instantiate(uiPartsHonorSettingFramePrefab, honorFrameRoot);
								uIPartsHonorSettingFrame.Setup(bondsHonor, isLock, fullSizeToggle.isOn ? HonorSlot.main : HonorSlot.sub1);
								uIPartsHonorSettingFrame.OnClick = OnClickBondsHonor;
								if (uIPartsHonorSettingFrame.bondsHonor == masterBondsHonor)
								{
									uIPartsHonorSettingFrame.IsSelected = true;
								}
								frameList.Add(uIPartsHonorSettingFrame);
								if (num4 + 1L >= array3.Length)
								{
									break;
								}
								num4++;
							}
						}
						MasterBondsHonorWord masterBondsHonorWord = ((selectedHonorWord == null) ? array2.First() : selectedHonorWord);
						if (array2.Length < 1)
						{
							return;
						}
						long num5 = 0L;
						int num6 = 0;
						while (true)
						{
							MasterBondsHonorWord masterBondsHonorWord2 = array2[(nint)num5];
							bool flag = BondsUtility.HasHonorWord(masterBondsHonorWord2.id);
							UIPartsHonorSettingWord uIPartsHonorSettingWord = UnityEngine.Object.Instantiate(uiPartsHonorSettingWordPrefab, honorWordsRoot);
							bool isOn = fullSizeToggle.isOn;
							HonorRarity rarity = masterBondsHonor.Rarity;
							if (uIPartsHonorSettingWord is null)
							{
								throw new global::System.NullReferenceException();
							}
							uIPartsHonorSettingWord.Setup(masterBondsHonorWord2, !flag, isOn ? HonorSlot.main : HonorSlot.sub1, (int)(rarity + 1));
							uIPartsHonorSettingWord.OnClick = OnClickSettingWord;
							if (uIPartsHonorSettingWord.bondsHonorWord == masterBondsHonorWord)
							{
								uIPartsHonorSettingWord.IsSelected = true;
							}
							wordList.Add(uIPartsHonorSettingWord);
							if (num6 + 1 >= array2.Length)
							{
								break;
							}
							num5 = (uint)(num6 + 1);
							num6++;
						}
					}
					else
					{
						global::CP.LogUtility.LogError($"cachedMaster.bondsにcharacterId1:{gameCharacterUnitId}, characterId2:{gameCharacterUnitId}がない.");
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"bondsHonors.bondsにbondsGroupId:{bondsGroupId}がない.");
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void OnClickBondsHonor(UIPartsHonorSettingFrame obj)
		{
			frameList.ForEach((UIPartsHonorSettingFrame x) =>
			{
				x.IsSelected = false;
			});
			obj.IsSelected = true;
			UIPartsHonorSettingFrame uIPartsHonorSettingFrame = frameList.First((UIPartsHonorSettingFrame v) => v.IsSelected);
			global::System.Collections.Generic.List<global::Sekai.UIPartsHonorSettingWord> list = wordList;
			MasterBondsHonor bondsHonor = uIPartsHonorSettingFrame.bondsHonor;
			foreach (UIPartsHonorSettingWord item in list)
			{
				item.ChangeRarity((int)(bondsHonor.Rarity + 1));
			}
		}

		private void OnClickSettingCharacter(UIPartsBondsHonorSettingCharacter obj)
		{
			characterList.ForEach((UIPartsBondsHonorSettingCharacter x) =>
			{
				x.IsSelected = false;
			});
			obj.IsSelected = true;
		}

		private void OnClickSettingWord(UIPartsHonorSettingWord obj)
		{
			wordList.ForEach((UIPartsHonorSettingWord x) =>
			{
				x.IsSelected = false;
			});
			obj.IsSelected = true;
		}

		public void ChangeDecideButtonSE(string seName)
		{
			positiveButton.ChangeOtherSE(seName);
		}

		protected override void OnClickOK()
		{
			base.OnClickOK();
			HonorViewType honorViewType = characterList.First((UIPartsBondsHonorSettingCharacter v) => v.IsSelected).honorViewType;
			MasterBondsHonorWord bondsHonorWord = wordList.First((UIPartsHonorSettingWord v) => v.IsSelected).bondsHonorWord;
			MasterBondsHonor bondsHonor = frameList.First((UIPartsHonorSettingFrame v) => v.IsSelected).bondsHonor;
			UserBondsHonor bondHonor = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetBondHonor(bondsHonor.id);
			global::Sekai.UI.CustomToggle customToggle = fullSizeToggle;
			int id = bondsHonor.id;
			int level = bondHonor.level;
			int id2 = bondsHonorWord.id;
			bool isOn = customToggle.isOn;
			OnSelected?.Invoke(new BondsUtility.BondsHonorStruct
			{
				honorId = id,
				level = level,
				wordId = id2,
				isFullSize = isOn,
				isReverse = ((honorViewType == HonorViewType.reverse) | (honorViewType == HonorViewType.reverse_unit_virtual_singer)),
				useUnitVirtualSinger = ((uint)(honorViewType + -1) < 2u),
				honorViewType = honorViewType
			});
		}
	}
}
