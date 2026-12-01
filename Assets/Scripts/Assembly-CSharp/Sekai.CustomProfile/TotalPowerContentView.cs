using System;
using System.Collections.Generic;
using CP;
using JetBrains.Annotations;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class TotalPowerContentView : GeneralContentViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.DeckTotalPowerView _totalPowerView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton detailButton;

		private global::Sekai.TotalPowerDetailDialog.ViewData detailData;

		private global::Sekai.TotalPowerDataModel _totalPowerData;

		public void Initialize([global::JetBrains.Annotations.NotNullAttribute] global::Sekai.TotalPowerDataModel totalPowerData)
		{
			_totalPowerData = totalPowerData;
		}

		public override void Setup(global::Sekai.GetUserProfileResponse source)
		{
			if (CustomProfileUtility.TryTakeOutDeckDataFrom(source, out var result))
			{
				global::System.Collections.Generic.List<global::Sekai.UserCard> list = new global::System.Collections.Generic.List<global::Sekai.UserCard>(5);
				int[] array = new int[5];
				int num = array.Length;
				array[0] = result.member1;
				if (num == 1)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[1] = result.member2;
				array[2] = result.member3;
				if (num == 3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[3] = result.member4;
				array[4] = result.member5;
				int[] memberCardIds = array;
				int[] array2 = memberCardIds;
				int i = 0;
				int num2 = 0;
				global::System.Func<global::Sekai.UserCard, bool> func2 = default;
				while (num2 < array2.Length)
				{
					global::System.Func<global::Sekai.UserCard, bool> func = func2;
					global::Sekai.UserCard[] userCards = source.userCards;
					if (func == null)
					{
						func = (func2 = (global::Sekai.UserCard x) =>
						{
							int[] array4 = memberCardIds;
							int num25 = i;
							return x.cardId == array4[num25];
						});
					}
					list.Add(userCards.FirstOrDefault(func));
					int num3 = i;
					array2 = memberCardIds;
					i = num3 + 1;
					num2 = num3 + 1;
				}
				global::Sekai.MasterCard[] array3 = new global::Sekai.MasterCard[list.Count];
				if (array3.Length >= 1)
				{
					int num4 = 0;
					long num5 = 0L;
					while (true)
					{
						global::Sekai.MasterCard masterCard = global::Sekai.CardUtility.GetMasterCard(list[num4]);
						if (masterCard != null && !(masterCard is global::Sekai.MasterCard))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array3[(nint)num5] = masterCard;
						if (num5 + 1L >= array3.Length)
						{
							break;
						}
						num4++;
						num5++;
					}
				}
				global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel> list2 = new global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel>(source.userAreaItems.Length);
				global::Sekai.UserAreaItem[] userAreaItems = source.userAreaItems;
				int num6 = 0;
				long num7 = 0L;
				while (num6 < userAreaItems.Length)
				{
					global::Sekai.MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
					global::Sekai.UserAreaItem userAreaItem = source.userAreaItems[(nint)num7];
					list2.AddRange(instance.GetMasterAreaItemLevels(userAreaItem.areaItemId, userAreaItem.level));
					userAreaItems = source.userAreaItems;
					num7 = (uint)(num6 + 1);
					num6++;
				}
				int num20;
				int num21;
				int num22;
				int num23;
				int num24;
				if (list.Count >= 1)
				{
					long num8 = 0L;
					int num9 = 0;
					int num10 = 0;
					int num11 = 0;
					int num12 = 0;
					int num13 = 0;
					int num14 = 0;
					int totalPower;
					int num15;
					int characterRankBonusPower;
					int gateBonus;
					int fixtureBonus;
					while (true)
					{
						totalPower = global::Sekai.CardUtility.GetTotalPower(array3[(nint)num8], list[num9]);
						num15 = global::Sekai.CardUtility.GetAreaItemPower(memberAreaItemBuffList: global::Sekai.CardUtility.GetAreaItemBuffList(character: global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(array3[(nint)num8].characterId), card: array3[(nint)num8], effectList: list2, deckMembers: array3), masterCard: array3[(nint)num8], userCard: list[num9]);
						global::Sekai.UserCharacter[] userCharacters = source.userCharacters;
						int num16 = userCharacters.Length;
						global::Sekai.UserCharacter userCharacter;
						if (num16 < 1)
						{
							userCharacter = null;
						}
						else
						{
							long num17 = 0L;
							int num18 = 0;
							while (true)
							{
								global::Sekai.MasterCard masterCard2 = array3[(nint)num8];
								if (masterCard2 == null)
								{
									throw new global::System.NullReferenceException();
								}
								userCharacter = userCharacters[(nint)num17];
								if (masterCard2.characterId == userCharacter.characterId)
								{
									break;
								}
								int num19 = array3.Length;
								if (num18 + 1 >= num16)
								{
									userCharacter = null;
									break;
								}
								num17 = (uint)(num18 + 1);
								num18++;
							}
						}
						characterRankBonusPower = global::Sekai.CardUtility.GetCharacterRankBonusPower(array3[(nint)num8], list[num9], userCharacter);
						global::Sekai.UserCard card = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(array3[(nint)num8].id);
						gateBonus = global::Sekai.CardUtility.GetGateBonus(array3[(nint)num8], card);
						fixtureBonus = global::Sekai.CardUtility.GetFixtureBonus(array3[(nint)num8], card);
						if (num9 + 1 >= list.Count)
						{
							break;
						}
						num8 = (uint)(num9 + 1);
						num9++;
						num10 = gateBonus + num10;
						num11 = fixtureBonus + num11;
						num12 = characterRankBonusPower + num12;
						num13 = num15 + num13;
						num14 = totalPower + num14;
					}
					num20 = gateBonus + num10;
					num21 = fixtureBonus + num11;
					num22 = characterRankBonusPower + num12;
					num23 = num15 + num13;
					num24 = totalPower + num14;
				}
				else
				{
					num20 = 0;
					num21 = 0;
					num22 = 0;
					num23 = 0;
					num24 = 0;
				}
				int totalPowerBuff = global::Sekai.HonorUtility.GetTotalPowerBuff(source.userHonors);
				global::Sekai.TotalPowerDataModel totalPowerData = _totalPowerData;
				if (totalPowerData == null)
				{
					_totalPowerData = global::Sekai.EventUtility.CreateCurrentEventTotalPowerDataModel();
					totalPowerData = _totalPowerData;
				}
				int totalPowerWithoutLimit = num20 + num21 + num22 + num23 + num24 + totalPowerBuff;
				totalPowerData.UpdateTotalPower(totalPowerWithoutLimit);
				global::Sekai.TotalPowerDataModel totalPowerData2 = _totalPowerData;
				_totalPowerView.Setup(totalPowerData2.CreateTotalPowerViewData());
				global::Sekai.TotalPowerDataModel totalPowerDataModel = global::Sekai.EventUtility.CreateCurrentEventTotalPowerDataModel(global::Sekai.EventUtility.TotalPowerLimitApplyStartType.StandbyScreenDisplayStart);
				totalPowerDataModel.UpdateTotalPower(totalPowerWithoutLimit);
				detailData = new global::Sekai.TotalPowerDetailDialog.ViewData(num24, num23, num22, totalPowerBuff, num20, num21, totalPowerDataModel);
			}
			else
			{
				global::Sekai.TotalPowerDataModel totalPowerData3 = _totalPowerData;
				if (totalPowerData3 == null)
				{
					_totalPowerData = global::Sekai.EventUtility.CreateCurrentEventTotalPowerDataModel();
					totalPowerData3 = _totalPowerData;
				}
				totalPowerData3.UpdateTotalPower(0);
				global::Sekai.TotalPowerDataModel totalPowerDataModel2 = global::Sekai.EventUtility.CreateCurrentEventTotalPowerDataModel(global::Sekai.EventUtility.TotalPowerLimitApplyStartType.StandbyScreenDisplayStart);
				totalPowerDataModel2.UpdateTotalPower(0);
				detailData = new global::Sekai.TotalPowerDetailDialog.ViewData(0, 0, 0, 0, 0, 0, totalPowerDataModel2);
				_totalPowerView.SetEmpty();
			}
		}

		public override void Setup(global::Sekai.GetAnotherProfileResponse source)
		{
			global::Sekai.AnotherTotalPower totalPower = source.totalPower;
			int originalTotalPower = totalPower.originalTotalPower;
			int basicCardTotalPower = totalPower.basicCardTotalPower;
			int areaItemBonus = totalPower.areaItemBonus;
			int characterRankBonus = totalPower.characterRankBonus;
			int mysekaiFixtureGameCharacterPerformanceBonus = totalPower.mysekaiFixtureGameCharacterPerformanceBonus;
			int mysekaiGateLevelBonus = totalPower.mysekaiGateLevelBonus;
			int honorBonus = totalPower.honorBonus;
			global::Sekai.TotalPowerDataModel totalPowerData = _totalPowerData;
			if (totalPowerData == null)
			{
				_totalPowerData = global::Sekai.EventUtility.CreateCurrentEventTotalPowerDataModel();
				totalPowerData = _totalPowerData;
			}
			totalPowerData.UpdateTotalPower(originalTotalPower);
			global::Sekai.TotalPowerDataModel totalPowerData2 = _totalPowerData;
			_totalPowerView.Setup(totalPowerData2.CreateTotalPowerViewData());
			global::Sekai.TotalPowerDataModel totalPowerDataModel = global::Sekai.EventUtility.CreateCurrentEventTotalPowerDataModel(global::Sekai.EventUtility.TotalPowerLimitApplyStartType.StandbyScreenDisplayStart);
			totalPowerDataModel.UpdateTotalPower(originalTotalPower);
			detailData = new global::Sekai.TotalPowerDetailDialog.ViewData(basicCardTotalPower, areaItemBonus, characterRankBonus, honorBonus, mysekaiGateLevelBonus, mysekaiFixtureGameCharacterPerformanceBonus, totalPowerDataModel);
		}

		public override void Release()
		{
		}

		private void Awake()
		{
			detailButton.onClick.AddListener(() =>
			{
				global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.TotalPowerDetailDialog>(global::Sekai.DialogType.TotalPowerDetailDialog, string.Empty, "WORD_CLOSE", null).Initialize(detailData);
			});
		}

		private global::Sekai.TotalPowerDataModel CreateTotalPowerDataModel()
		{
			return global::Sekai.EventUtility.CreateCurrentEventTotalPowerDataModel();
		}

		private global::Sekai.TotalPowerDataModel CreateDetailDialogTotalPowerDataModel()
		{
			return global::Sekai.EventUtility.CreateCurrentEventTotalPowerDataModel(global::Sekai.EventUtility.TotalPowerLimitApplyStartType.StandbyScreenDisplayStart);
		}
	}
}
