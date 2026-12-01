using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ReSekai.Decompiler;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.Mysekai;
using Sekai.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace Sekai
{
	public class UIUtility
	{
		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Func<global::Sekai.UserResource, int> _003C_003E9__18_0;

			public static global::System.Func<global::Sekai.DisableUnLockType, bool> _003C_003E9__18_6;

			public static global::System.Func<global::Sekai.DisableUnLockType, bool> _003C_003E9__18_7;

			public static global::System.Func<global::Sekai.DisableUnLockType, bool> _003C_003E9__18_8;

			public static global::System.Func<global::Sekai.ApiData.MasterWorldBloom, int> _003C_003E9__18_13;

			public static global::System.Func<global::Sekai.DisableUnLockType, bool> _003C_003E9__18_9;

			public static global::System.Func<global::Sekai.DisableUnLockType, bool> _003C_003E9__18_10;

			public static global::System.Func<global::Sekai.UserResource, bool> _003C_003E9__18_1;

			public static global::System.Func<global::Sekai.UserResource, bool> _003C_003E9__18_2;

			public static global::System.Func<global::Sekai.UserResource, bool> _003C_003E9__18_3;

			public static global::System.Func<global::Sekai.UserResource, bool> _003C_003E9__18_4;

			public static global::System.Action _003C_003E9__35_0;

			public static global::System.Action _003C_003E9__35_1;

			internal int _003CShowRewardDialog_003Eb__18_0(UserResource x)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(x.resourceId).characterId;
			}

			internal bool _003CShowRewardDialog_003Eb__18_6(DisableUnLockType value)
			{
				return value != DisableUnLockType.UnlockShopItem;
			}

			internal bool _003CShowRewardDialog_003Eb__18_7(DisableUnLockType value)
			{
				return value != DisableUnLockType.UnlockUnitStory;
			}

			internal bool _003CShowRewardDialog_003Eb__18_8(DisableUnLockType value)
			{
				return value != DisableUnLockType.UnlockMusicDifficulty;
			}

			internal int _003CShowRewardDialog_003Eb__18_13(global::Sekai.ApiData.MasterWorldBloom x)
			{
				return x.chapterNo;
			}

			internal bool _003CShowRewardDialog_003Eb__18_9(DisableUnLockType value)
			{
				return value != DisableUnLockType.UnlockEventStory;
			}

			internal bool _003CShowRewardDialog_003Eb__18_10(DisableUnLockType value)
			{
				return value != DisableUnLockType.UnlockCutInVoice;
			}

			internal bool _003CShowRewardDialog_003Eb__18_1(UserResource x)
			{
				return x.ResourceType == global::Sekai.Constants.ResourceType.mysekai_item;
			}

			internal bool _003CShowRewardDialog_003Eb__18_2(UserResource resource)
			{
				global::Sekai.ApiData.MasterMysekaiItem mysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(resource.resourceId);
				if (mysekaiItem == null)
				{
					return false;
				}
				return mysekaiItem.MysekaiItemType == MysekaiItemType.surplus_blueprint;
			}

			internal bool _003CShowRewardDialog_003Eb__18_3(UserResource x)
			{
				return x.ResourceType == global::Sekai.Constants.ResourceType.mysekai_item;
			}

			internal bool _003CShowRewardDialog_003Eb__18_4(UserResource resource)
			{
				global::Sekai.ApiData.MasterMysekaiItem mysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(resource.resourceId);
				if (mysekaiItem == null)
				{
					return false;
				}
				return mysekaiItem.MysekaiItemType == MysekaiItemType.surplus_music_record;
			}

			internal void _003CShowDownloadErrorDialog_003Eb__35_0()
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}

			internal void _003CShowDownloadErrorDialog_003Eb__35_1()
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass18_1
		{
			public MasterEvent eventMaster;

			internal bool _003CShowRewardDialog_003Eb__12(global::Sekai.ApiData.MasterWorldBloom x)
			{
				MasterEvent masterEvent = eventMaster;
				if (x.eventId == masterEvent.id)
				{
					return !x.isSupplemental;
				}
				return false;
			}
		}

		private static global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Sprite>> cachedSprites = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Sprite>>();

		private static readonly global::System.Collections.Generic.HashSet<global::Sekai.DisableUnLockType> disableUnLockTypes = new global::System.Collections.Generic.HashSet<global::Sekai.DisableUnLockType>();

		public static bool IsShowCostumeInfo { get; set; } = false;

		public static global::UnityEngine.Sprite GetSharedSprite(global::UnityEngine.U2D.SpriteAtlas atlas, string spriteName)
		{
			if (cachedSprites.ContainsKey(atlas.name) && cachedSprites[atlas.name].ContainsKey(spriteName) && cachedSprites[atlas.name][spriteName] != null)
			{
				return cachedSprites[atlas.name][spriteName];
			}
			if (!cachedSprites.ContainsKey(atlas.name))
			{
				cachedSprites.Add(atlas.name, new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Sprite>());
			}
			global::UnityEngine.Sprite sprite = atlas.GetSprite(spriteName);
			if (sprite != null)
			{
				if (cachedSprites[atlas.name].ContainsKey(spriteName))
				{
					return sprite;
				}
				cachedSprites[atlas.name].Add(spriteName, sprite);
			}
			return sprite;
		}

		public static void UnloadSharedSprites()
		{
			foreach (global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Sprite> value in cachedSprites.Values)
			{
				foreach (global::UnityEngine.Sprite value2 in value.Values)
				{
					global::UnityEngine.Resources.UnloadAsset(value2);
				}
				value.Clear();
			}
			cachedSprites.Clear();
		}

		public static void UnloadSharedSprites(string atlasName)
		{
			if (!cachedSprites.ContainsKey(atlasName))
			{
				return;
			}
			foreach (global::UnityEngine.Sprite value in cachedSprites[atlasName].Values)
			{
				global::UnityEngine.Resources.UnloadAsset(value);
			}
			cachedSprites[atlasName].Clear();
		}

		public static void SetDisableUnLockTypeList(global::System.Collections.Generic.List<global::Sekai.DisableUnLockType> types)
		{
			types.ForEach(SetDisableUnLockType);
		}

		public static void SetDisableUnLockType(DisableUnLockType type)
		{
			disableUnLockTypes.Add(type);
		}

		public static void ClearDisableUnLockType()
		{
			disableUnLockTypes.Clear();
		}

		public static global::UnityEngine.Vector2 GetHoldedAspectScaleSize(global::UnityEngine.Vector2 scaleTargetSize, global::UnityEngine.Vector2 fittingSize, bool toSmaller = true)
		{
			float num2;
			float num3;
			if ((float)global::System.Math.Sqrt(scaleTargetSize.x * scaleTargetSize.x + scaleTargetSize.y * scaleTargetSize.y) > 1E-05f)
			{
				float num = scaleTargetSize.x / (float)global::System.Math.Sqrt(scaleTargetSize.x * scaleTargetSize.x + scaleTargetSize.y * scaleTargetSize.y);
				num2 = scaleTargetSize.y / (float)global::System.Math.Sqrt(scaleTargetSize.x * scaleTargetSize.x + scaleTargetSize.y * scaleTargetSize.y);
				num3 = num;
			}
			else
			{
				num3 = global::UnityEngine.Vector2.zero.x;
				num2 = global::UnityEngine.Vector2.zero.y;
			}
			float num5;
			float num6;
			if ((float)global::System.Math.Sqrt(fittingSize.x * fittingSize.x + fittingSize.y * fittingSize.y) > 1E-05f)
			{
				float num4 = fittingSize.x / (float)global::System.Math.Sqrt(fittingSize.x * fittingSize.x + fittingSize.y * fittingSize.y);
				num5 = fittingSize.y / (float)global::System.Math.Sqrt(fittingSize.x * fittingSize.x + fittingSize.y * fittingSize.y);
				num6 = num4;
			}
			else
			{
				num6 = global::UnityEngine.Vector2.zero.x;
				num5 = global::UnityEngine.Vector2.zero.y;
			}
			float x;
			float y;
			if (scaleTargetSize.x / scaleTargetSize.y > fittingSize.x / fittingSize.y)
			{
				if (toSmaller)
				{
					x = num6 / (num3 * (num5 / num2));
					y = 1f;
				}
				else
				{
					x = 1f;
					y = 1f / (num6 / (num3 * (num5 / num2)));
				}
			}
			else if (toSmaller)
			{
				x = 1f;
				y = num5 / (num2 * (num6 / num3));
			}
			else
			{
				x = 1f / (num5 / (num2 * (num6 / num3)));
				y = 1f;
			}
			return new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
		}

		public static void ShowRewardDialog(int resourceBoxId, string rewardBodyKey, string purpose, global::System.Action onFinish, int exchangeCount, bool isForceShowInnerText = false)
		{
			ShowRewardDialog(global::Sekai.Utility.ResourceBoxUtility.GetResources(resourceBoxId, purpose, exchangeCount).ToArray(), rewardBodyKey, null, onFinish, null, DialogBase.OpenSE.Reward, isForceShowInnerText);
		}

		public static void ShowRewardDialog(MasterResourceBox box, string rewardBodyKey, global::System.Action onFinish, int exchangeCount, bool isForceShowInnerText = false)
		{
			ShowRewardDialog(global::Sekai.Utility.ResourceBoxUtility.GetResources(box, exchangeCount).ToArray(), rewardBodyKey, null, onFinish, null, DialogBase.OpenSE.Reward, isForceShowInnerText);
		}

		public static void ShowRewardDialog(int resourceBoxId, string rewardBodyKey, string purpose, global::System.Action onFinish, bool isForceShowInnerText = false)
		{
			ShowRewardDialog(global::Sekai.Utility.ResourceBoxUtility.GetResources(resourceBoxId, purpose).ToArray(), rewardBodyKey, null, onFinish, null, DialogBase.OpenSE.Reward, isForceShowInnerText);
		}

		public static void ShowRewardDialog(UserResource[] userResources, string rewardBodyKey, MasterTopic[] unlockTopics, global::System.Action onFinished, int[] pairCharacterIds = null, DialogBase.OpenSE se = DialogBase.OpenSE.Reward, bool isForceShowInnerText = false)
		{
			ChainDialogPlayer chainDialogPlayer = ShowRewardDialog(userResources, string.Empty, rewardBodyKey, unlockTopics, onFinished, pairCharacterIds, se, null, shouldPlayDialog: true, isForceShowInnerText);
		}

		public static ChainDialogPlayer ShowRewardDialog(UserResource[] userResources, MasterTopic[] unlockTopics, global::System.Action onFinished, int[] pairCharacterIds = null, DialogBase.OpenSE se = DialogBase.OpenSE.Reward, bool isForceShowInnerText = false)
		{
			return ShowRewardDialog(userResources, string.Empty, "MSG_RECEIVED_REWARD", unlockTopics, onFinished, pairCharacterIds, se, null, shouldPlayDialog: true, isForceShowInnerText);
		}

		public static ChainDialogPlayer ShowRewardDialog(UserResource[] userResources, string rewardTitleKey, string rewardBodyText, MasterTopic[] unlockTopics, global::System.Action onFinished, int[] pairCharacterIds = null, DialogBase.OpenSE se = DialogBase.OpenSE.Reward, ChainDialogPlayer chainDialogPlayer = null, bool shouldPlayDialog = true, bool isForceShowInnerText = false, GachaExtraResourceDisplayType displayType = GachaExtraResourceDisplayType.normal)
		{
			ChainDialogPlayer chainDialogPlayer2 = default;
			ChainDialogPlayer chainDialogPlayer3;
			try
			{
				chainDialogPlayer2 = chainDialogPlayer;
				chainDialogPlayer2 = chainDialogPlayer;
				global::System.Collections.Generic.List<global::Sekai.UserResource> list = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
				chainDialogPlayer2 = chainDialogPlayer;
				chainDialogPlayer2 = chainDialogPlayer;
				global::System.Collections.Generic.List<global::Sekai.UserResource> list2 = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
				chainDialogPlayer2 = chainDialogPlayer;
				chainDialogPlayer2 = chainDialogPlayer;
				global::System.Collections.Generic.List<global::Sekai.MasterTopic> list3 = new global::System.Collections.Generic.List<global::Sekai.MasterTopic>();
				chainDialogPlayer2 = chainDialogPlayer;
				chainDialogPlayer2 = chainDialogPlayer;
				global::System.Collections.Generic.List<global::Sekai.MasterTopic> list4 = new global::System.Collections.Generic.List<global::Sekai.MasterTopic>();
				chainDialogPlayer2 = chainDialogPlayer;
				chainDialogPlayer2 = chainDialogPlayer;
				global::System.Collections.Generic.List<global::Sekai.MasterTopic> list5 = new global::System.Collections.Generic.List<global::Sekai.MasterTopic>();
				chainDialogPlayer2 = chainDialogPlayer;
				chainDialogPlayer2 = chainDialogPlayer;
				global::System.Collections.Generic.List<global::Sekai.MasterTopic> list6 = new global::System.Collections.Generic.List<global::Sekai.MasterTopic>();
				chainDialogPlayer2 = chainDialogPlayer;
				chainDialogPlayer2 = chainDialogPlayer;
				global::System.Collections.Generic.List<global::Sekai.MasterTopic> list7 = new global::System.Collections.Generic.List<global::Sekai.MasterTopic>();
				chainDialogPlayer2 = chainDialogPlayer;
				chainDialogPlayer2 = chainDialogPlayer;
				global::System.Collections.Generic.List<global::Sekai.UserResource> list8 = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
				chainDialogPlayer2 = chainDialogPlayer;
				chainDialogPlayer2 = chainDialogPlayer;
				global::System.Collections.Generic.List<global::Sekai.UserResource> list9 = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
				chainDialogPlayer2 = chainDialogPlayer;
				chainDialogPlayer2 = chainDialogPlayer;
				global::System.Collections.Generic.List<global::Sekai.UserResource> list10 = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
				chainDialogPlayer2 = chainDialogPlayer;
				chainDialogPlayer2 = chainDialogPlayer;
				global::System.Collections.Generic.List<global::Sekai.UserResource> list11 = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
				UserResource[] array;
				if (displayType != GachaExtraResourceDisplayType.all_costume_3d)
				{
					array = userResources;
				}
				else
				{
					global::System.Func<global::Sekai.UserResource, int> func = _003C_003Ec._003C_003E9__18_0;
					if (func == null)
					{
						_003C_003Ec CS_0024_003C_003E8__locals0 = _003C_003Ec._003C_003E9;
						chainDialogPlayer2 = chainDialogPlayer;
						func = (UserResource x) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(x.resourceId).characterId;
						chainDialogPlayer2 = chainDialogPlayer;
						_003C_003Ec._003C_003E9__18_0 = func;
						chainDialogPlayer2 = chainDialogPlayer;
					}
					chainDialogPlayer2 = chainDialogPlayer;
					global::System.Linq.IOrderedEnumerable<global::Sekai.UserResource> source = userResources.OrderBy(func);
					chainDialogPlayer2 = chainDialogPlayer;
					array = source.ToArray();
				}
				chainDialogPlayer2 = chainDialogPlayer;
				chainDialogPlayer2 = chainDialogPlayer;
				global::System.Collections.Generic.List<(string, string, int, string)> list12 = new global::System.Collections.Generic.List<(string, string, int, string)>();
				if (array != null && array.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						chainDialogPlayer2 = chainDialogPlayer;
						UserResource userResource = array[(nint)num];
						chainDialogPlayer2 = chainDialogPlayer;
						string resourceType = userResource.resourceType;
						chainDialogPlayer2 = chainDialogPlayer;
						uint num3 = _003CPrivateImplementationDetails_003E.ComputeStringHash(resourceType);
						bool flag;
						if (num3 < 621594318)
						{
							if (num3 < 146907307)
							{
								if (num3 == 32346204)
								{
									chainDialogPlayer2 = chainDialogPlayer;
									flag = resourceType == "music_difficulty";
									goto IL_07a8;
								}
								if (num3 == 146907306)
								{
									chainDialogPlayer2 = chainDialogPlayer;
									if (resourceType == "mysekai_blueprint")
									{
										chainDialogPlayer2 = chainDialogPlayer;
										chainDialogPlayer2 = chainDialogPlayer;
										list10.Add(userResource);
										goto IL_098e;
									}
								}
							}
							else if (num3 != 615530015)
							{
								if (num3 == 621594317)
								{
									chainDialogPlayer2 = chainDialogPlayer;
									if (resourceType == "costume_3d")
									{
										chainDialogPlayer2 = chainDialogPlayer;
										MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
										chainDialogPlayer2 = chainDialogPlayer;
										int resourceId = userResource.resourceId;
										chainDialogPlayer2 = chainDialogPlayer;
										MasterCostume3D masterCostume3D = instance.GetMasterCostume3D(resourceId);
										chainDialogPlayer2 = chainDialogPlayer;
										MasterDataManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
										chainDialogPlayer2 = chainDialogPlayer;
										chainDialogPlayer2 = chainDialogPlayer;
										int characterId = masterCostume3D.characterId;
										chainDialogPlayer2 = chainDialogPlayer;
										MasterGameCharacter masterGameCharacter = instance2.GetMasterGameCharacter(characterId);
										chainDialogPlayer2 = chainDialogPlayer;
										chainDialogPlayer2 = chainDialogPlayer;
										switch (displayType)
										{
										case GachaExtraResourceDisplayType.all_costume_3d:
											chainDialogPlayer2 = chainDialogPlayer;
											chainDialogPlayer2 = chainDialogPlayer;
											list2.Add(userResource);
											break;
										default:
										{
											chainDialogPlayer2 = chainDialogPlayer;
											object arg = displayType;
											chainDialogPlayer2 = chainDialogPlayer;
											string formatMessage = $"想定外のDisplayType: {arg}";
											object[] args = global::System.Array.Empty<object>();
											chainDialogPlayer2 = chainDialogPlayer;
											global::CP.LogUtility.LogError(formatMessage, args);
											break;
										}
										case GachaExtraResourceDisplayType.normal:
										{
											if (masterCostume3D.CostumePartType == CostumePartType.hair)
											{
												chainDialogPlayer2 = chainDialogPlayer;
												chainDialogPlayer2 = chainDialogPlayer;
												list9.Add(userResource);
												break;
											}
											chainDialogPlayer2 = chainDialogPlayer;
											int colorId = masterCostume3D.colorId;
											string name = masterCostume3D.name;
											string partType = masterCostume3D.partType;
											string gender = masterGameCharacter.gender;
											(string, string, int, string) tuple = default;
											chainDialogPlayer2 = chainDialogPlayer;
											tuple = (name, partType, colorId, gender);
											chainDialogPlayer2 = chainDialogPlayer;
											(string, string, int, string) checkValue = tuple;
											chainDialogPlayer2 = chainDialogPlayer;
											chainDialogPlayer2 = chainDialogPlayer;
											global::System.Func<(string, string, int, string), bool> predicate = ((string, string, int, string) one) =>
											{
												string item2 = checkValue.Item1;
												if (one.Item1 == item2)
												{
													string item3 = checkValue.Item2;
													if (!(one.Item2 == item3))
													{
														return false;
													}
													int item4 = checkValue.Item3;
													if (one.Item3 != item4)
													{
														return false;
													}
													string item5 = checkValue.Item4;
													if (!(one.Item4 == item5))
													{
														if (!(one.Item4 == "female") && !(one.Item4 == "secret"))
														{
															return false;
														}
														if (checkValue.Item4 == "female")
														{
															return true;
														}
														return checkValue.Item4 == "secret";
													}
													return true;
												}
												return false;
											};
											chainDialogPlayer2 = chainDialogPlayer;
											chainDialogPlayer2 = chainDialogPlayer;
											if (!list12.Any(predicate))
											{
												chainDialogPlayer2 = chainDialogPlayer;
												chainDialogPlayer2 = chainDialogPlayer;
												list2.Add(userResource);
												(string, string, int, string) item = checkValue;
												chainDialogPlayer2 = chainDialogPlayer;
												chainDialogPlayer2 = chainDialogPlayer;
												list12.Add(item);
											}
											break;
										}
										}
										goto IL_098e;
									}
								}
							}
							else
							{
								chainDialogPlayer2 = chainDialogPlayer;
								bool flag2 = resourceType == "challenge_slot";
							}
						}
						else if (num3 <= 3431237265u)
						{
							if (num3 == 3431237265u)
							{
								chainDialogPlayer2 = chainDialogPlayer;
								flag = resourceType == "music_vocalitem";
								goto IL_07a8;
							}
							if (num3 == 746161167)
							{
								chainDialogPlayer2 = chainDialogPlayer;
								if (resourceType == "honor")
								{
									chainDialogPlayer2 = chainDialogPlayer;
									chainDialogPlayer2 = chainDialogPlayer;
									list8.Add(userResource);
									goto IL_098e;
								}
							}
						}
						else if (num3 != 3837163912u)
						{
							if (num3 == 3970979582u)
							{
								chainDialogPlayer2 = chainDialogPlayer;
								if (resourceType == "mysekai_music_record")
								{
									chainDialogPlayer2 = chainDialogPlayer;
									chainDialogPlayer2 = chainDialogPlayer;
									list11.Add(userResource);
									goto IL_098e;
								}
							}
						}
						else
						{
							chainDialogPlayer2 = chainDialogPlayer;
							if (resourceType == "mysekai_item")
							{
								int resourceId2 = userResource.resourceId;
								chainDialogPlayer2 = chainDialogPlayer;
								chainDialogPlayer2 = chainDialogPlayer;
								chainDialogPlayer2 = chainDialogPlayer;
								goto IL_098e;
							}
						}
						IL_096b:
						chainDialogPlayer2 = chainDialogPlayer;
						chainDialogPlayer2 = chainDialogPlayer;
						list.Add(userResource);
						goto IL_098e;
						IL_07a8:
						if (!flag)
						{
							goto IL_096b;
						}
						IL_098e:
						if (num2 + 1 >= array.Length)
						{
							break;
						}
						num++;
						num2++;
					}
				}
				if (unlockTopics != null && unlockTopics.Length >= 1)
				{
					long num4 = 0L;
					int num5 = 0;
					while (true)
					{
						chainDialogPlayer2 = chainDialogPlayer;
						MasterTopic masterTopic = unlockTopics[(nint)num4];
						chainDialogPlayer2 = chainDialogPlayer;
						chainDialogPlayer2 = chainDialogPlayer;
						_003C_003Ec__DisplayClass18_1 CS_0024_003C_003E8__locals17 = new _003C_003Ec__DisplayClass18_1();
						chainDialogPlayer2 = chainDialogPlayer;
						string topicType = masterTopic.topicType;
						chainDialogPlayer2 = chainDialogPlayer;
						if (topicType == "shop_item")
						{
							global::System.Collections.Generic.HashSet<global::Sekai.DisableUnLockType> source2 = disableUnLockTypes;
							global::System.Func<global::Sekai.DisableUnLockType, bool> func2 = _003C_003Ec._003C_003E9__18_6;
							if (func2 == null)
							{
								_003C_003Ec CS_0024_003C_003E8__locals2 = _003C_003Ec._003C_003E9;
								chainDialogPlayer2 = chainDialogPlayer;
								func2 = (DisableUnLockType value) => value != DisableUnLockType.UnlockShopItem;
								chainDialogPlayer2 = chainDialogPlayer;
								_003C_003Ec._003C_003E9__18_6 = func2;
								chainDialogPlayer2 = chainDialogPlayer;
							}
							chainDialogPlayer2 = chainDialogPlayer;
							if (source2.All(func2))
							{
								chainDialogPlayer2 = chainDialogPlayer;
								chainDialogPlayer2 = chainDialogPlayer;
								list4.Add(masterTopic);
							}
						}
						else
						{
							chainDialogPlayer2 = chainDialogPlayer;
							if (topicType == "unit_story_episode")
							{
								global::System.Collections.Generic.HashSet<global::Sekai.DisableUnLockType> source3 = disableUnLockTypes;
								global::System.Func<global::Sekai.DisableUnLockType, bool> func3 = _003C_003Ec._003C_003E9__18_7;
								if (func3 == null)
								{
									_003C_003Ec CS_0024_003C_003E8__locals3 = _003C_003Ec._003C_003E9;
									chainDialogPlayer2 = chainDialogPlayer;
									func3 = (DisableUnLockType value) => value != DisableUnLockType.UnlockUnitStory;
									chainDialogPlayer2 = chainDialogPlayer;
									_003C_003Ec._003C_003E9__18_7 = func3;
									chainDialogPlayer2 = chainDialogPlayer;
								}
								chainDialogPlayer2 = chainDialogPlayer;
								if (source3.All(func3))
								{
									chainDialogPlayer2 = chainDialogPlayer;
									chainDialogPlayer2 = chainDialogPlayer;
									list3.Add(masterTopic);
								}
							}
							else
							{
								chainDialogPlayer2 = chainDialogPlayer;
								if (topicType == "music_difficulty")
								{
									global::System.Collections.Generic.HashSet<global::Sekai.DisableUnLockType> source4 = disableUnLockTypes;
									global::System.Func<global::Sekai.DisableUnLockType, bool> func4 = _003C_003Ec._003C_003E9__18_8;
									if (func4 == null)
									{
										_003C_003Ec CS_0024_003C_003E8__locals4 = _003C_003Ec._003C_003E9;
										chainDialogPlayer2 = chainDialogPlayer;
										func4 = (DisableUnLockType value) => value != DisableUnLockType.UnlockMusicDifficulty;
										chainDialogPlayer2 = chainDialogPlayer;
										_003C_003Ec._003C_003E9__18_8 = func4;
										chainDialogPlayer2 = chainDialogPlayer;
									}
									chainDialogPlayer2 = chainDialogPlayer;
									if (source4.All(func4))
									{
										chainDialogPlayer2 = chainDialogPlayer;
										chainDialogPlayer2 = chainDialogPlayer;
										list5.Add(masterTopic);
									}
								}
								else
								{
									chainDialogPlayer2 = chainDialogPlayer;
									if (topicType == "event_story_episode")
									{
										chainDialogPlayer2 = chainDialogPlayer;
										MasterDataManager instance3 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
										chainDialogPlayer2 = chainDialogPlayer;
										int releaseConditionId = masterTopic.releaseConditionId;
										chainDialogPlayer2 = chainDialogPlayer;
										MasterReleaseCondition masterReleaseCondition = instance3.GetMasterReleaseCondition(releaseConditionId);
										if (masterReleaseCondition != null)
										{
											chainDialogPlayer2 = chainDialogPlayer;
											MasterDataManager instance4 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
											chainDialogPlayer2 = chainDialogPlayer;
											int topicTypeId = masterTopic.topicTypeId;
											chainDialogPlayer2 = chainDialogPlayer;
											EventStoryEpisode masterEventStoryEpisode = instance4.GetMasterEventStoryEpisode(topicTypeId);
											if (masterEventStoryEpisode != null)
											{
												chainDialogPlayer2 = chainDialogPlayer;
												MasterDataManager instance5 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
												chainDialogPlayer2 = chainDialogPlayer;
												int eventStoryId = masterEventStoryEpisode.eventStoryId;
												chainDialogPlayer2 = chainDialogPlayer;
												MasterEventStory masterEventStory = instance5.GetMasterEventStory(eventStoryId);
												if (masterEventStory != null)
												{
													chainDialogPlayer2 = chainDialogPlayer;
													MasterDataManager instance6 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
													chainDialogPlayer2 = chainDialogPlayer;
													int eventId = masterEventStory.eventId;
													chainDialogPlayer2 = chainDialogPlayer;
													MasterEvent masterEvent = instance6.GetMasterEvent(eventId);
													chainDialogPlayer2 = chainDialogPlayer;
													CS_0024_003C_003E8__locals17.eventMaster = masterEvent;
													chainDialogPlayer2 = chainDialogPlayer;
													if (CS_0024_003C_003E8__locals17.eventMaster != null)
													{
														chainDialogPlayer2 = chainDialogPlayer;
														bool flag3;
														if (masterReleaseCondition.ReleaseConditionType == ReleaseConditionType.world_bloom_chapter_start)
														{
															chainDialogPlayer2 = chainDialogPlayer;
															chainDialogPlayer2 = chainDialogPlayer;
															chainDialogPlayer2 = chainDialogPlayer;
															_003C_003Ec__DisplayClass18_1 obj = CS_0024_003C_003E8__locals17;
															chainDialogPlayer2 = chainDialogPlayer;
															int gameCharacterId = ((int?)masterReleaseCondition.releaseConditionTypeId2).GetValueOrDefault();
															chainDialogPlayer2 = chainDialogPlayer;
															MasterDataManager instance7 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
															chainDialogPlayer2 = chainDialogPlayer;
															chainDialogPlayer2 = chainDialogPlayer;
															global::Sekai.ApiData.MasterWorldBloom[] masterWorldBloomAll = instance7.GetMasterWorldBloomAll();
															chainDialogPlayer2 = chainDialogPlayer;
															global::System.Func<global::Sekai.ApiData.MasterWorldBloom, bool> predicate2 = (global::Sekai.ApiData.MasterWorldBloom x) =>
															{
																MasterEvent masterEvent5 = obj.eventMaster;
																return x.eventId == masterEvent5.id && x.gameCharacterId == gameCharacterId && !x.isSupplemental;
															};
															chainDialogPlayer2 = chainDialogPlayer;
															chainDialogPlayer2 = chainDialogPlayer;
															global::Sekai.ApiData.MasterWorldBloom masterWorldBloom = masterWorldBloomAll.FirstOrDefault(predicate2);
															_003C_003Ec__DisplayClass18_1 obj2 = obj;
															chainDialogPlayer2 = chainDialogPlayer;
															MasterEvent masterEvent2 = obj2.eventMaster;
															chainDialogPlayer2 = chainDialogPlayer;
															chainDialogPlayer2 = chainDialogPlayer;
															long startAt = masterEvent2.startAt;
															long aggregateAt = masterWorldBloom.aggregateAt;
															chainDialogPlayer2 = chainDialogPlayer;
															flag3 = TimeUtility.IsWithinCurrentTime(startAt, aggregateAt);
														}
														else
														{
															chainDialogPlayer2 = chainDialogPlayer;
															if (masterReleaseCondition.ReleaseConditionType == ReleaseConditionType.world_bloom_chapter_aggregate)
															{
																chainDialogPlayer2 = chainDialogPlayer;
																MasterDataManager instance8 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
																chainDialogPlayer2 = chainDialogPlayer;
																chainDialogPlayer2 = chainDialogPlayer;
																global::Sekai.ApiData.MasterWorldBloom[] masterWorldBloomAll2 = instance8.GetMasterWorldBloomAll();
																chainDialogPlayer2 = chainDialogPlayer;
																global::System.Func<global::Sekai.ApiData.MasterWorldBloom, bool> predicate3 = (global::Sekai.ApiData.MasterWorldBloom x) =>
																{
																	MasterEvent masterEvent5 = CS_0024_003C_003E8__locals17.eventMaster;
																	return x.eventId == masterEvent5.id && !x.isSupplemental;
																};
																chainDialogPlayer2 = chainDialogPlayer;
																chainDialogPlayer2 = chainDialogPlayer;
																global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterWorldBloom> source5 = masterWorldBloomAll2.Where(predicate3);
																global::System.Func<global::Sekai.ApiData.MasterWorldBloom, int> func5 = _003C_003Ec._003C_003E9__18_13;
																if (func5 == null)
																{
																	_003C_003Ec CS_0024_003C_003E8__locals8 = _003C_003Ec._003C_003E9;
																	chainDialogPlayer2 = chainDialogPlayer;
																	func5 = (global::Sekai.ApiData.MasterWorldBloom x) => x.chapterNo;
																	chainDialogPlayer2 = chainDialogPlayer;
																	_003C_003Ec._003C_003E9__18_13 = func5;
																	chainDialogPlayer2 = chainDialogPlayer;
																}
																chainDialogPlayer2 = chainDialogPlayer;
																global::System.Linq.IOrderedEnumerable<global::Sekai.ApiData.MasterWorldBloom> source6 = source5.OrderByDescending(func5);
																chainDialogPlayer2 = chainDialogPlayer;
																global::Sekai.ApiData.MasterWorldBloom masterWorldBloom2 = source6.FirstOrDefault();
																chainDialogPlayer2 = chainDialogPlayer;
																MasterEvent masterEvent3 = CS_0024_003C_003E8__locals17.eventMaster;
																chainDialogPlayer2 = chainDialogPlayer;
																long aggregateAt2 = masterWorldBloom2.aggregateAt;
																long closedAt = masterEvent3.closedAt;
																chainDialogPlayer2 = chainDialogPlayer;
																flag3 = TimeUtility.IsWithinCurrentTime(aggregateAt2, closedAt);
															}
															else
															{
																chainDialogPlayer2 = chainDialogPlayer;
																if (masterReleaseCondition.ReleaseConditionType != ReleaseConditionType.event_aggregate)
																{
																	goto IL_12ad;
																}
																MasterEvent masterEvent4 = CS_0024_003C_003E8__locals17.eventMaster;
																chainDialogPlayer2 = chainDialogPlayer;
																long startAt2 = masterEvent4.startAt;
																long aggregateAt3 = masterEvent4.aggregateAt;
																chainDialogPlayer2 = chainDialogPlayer;
																flag3 = TimeUtility.IsWithinCurrentTime(startAt2, aggregateAt3);
															}
														}
														if (flag3)
														{
															goto IL_12ad;
														}
													}
													else
													{
														chainDialogPlayer2 = chainDialogPlayer;
														string text = masterEventStory.eventId.ToString();
														chainDialogPlayer2 = chainDialogPlayer;
														string formatMessage2 = "not found eventId:" + text;
														object[] args2 = global::System.Array.Empty<object>();
														chainDialogPlayer2 = chainDialogPlayer;
														global::CP.LogUtility.LogError(formatMessage2, args2);
													}
												}
												else
												{
													chainDialogPlayer2 = chainDialogPlayer;
													string text2 = masterEventStoryEpisode.eventStoryId.ToString();
													chainDialogPlayer2 = chainDialogPlayer;
													string formatMessage3 = "not found eventStoryId:" + text2;
													object[] args3 = global::System.Array.Empty<object>();
													chainDialogPlayer2 = chainDialogPlayer;
													global::CP.LogUtility.LogError(formatMessage3, args3);
												}
											}
											else
											{
												chainDialogPlayer2 = chainDialogPlayer;
												string text3 = masterTopic.topicTypeId.ToString();
												chainDialogPlayer2 = chainDialogPlayer;
												string formatMessage4 = "not found topicTypeId:" + text3;
												object[] args4 = global::System.Array.Empty<object>();
												chainDialogPlayer2 = chainDialogPlayer;
												global::CP.LogUtility.LogError(formatMessage4, args4);
											}
										}
										else
										{
											chainDialogPlayer2 = chainDialogPlayer;
											string text4 = masterTopic.releaseConditionId.ToString();
											chainDialogPlayer2 = chainDialogPlayer;
											string formatMessage5 = "not found releaseConditionId:" + text4;
											object[] args5 = global::System.Array.Empty<object>();
											chainDialogPlayer2 = chainDialogPlayer;
											global::CP.LogUtility.LogError(formatMessage5, args5);
										}
									}
									else
									{
										chainDialogPlayer2 = chainDialogPlayer;
										if (topicType == "cut_in_voice")
										{
											global::System.Collections.Generic.HashSet<global::Sekai.DisableUnLockType> source7 = disableUnLockTypes;
											global::System.Func<global::Sekai.DisableUnLockType, bool> func6 = _003C_003Ec._003C_003E9__18_10;
											if (func6 == null)
											{
												_003C_003Ec CS_0024_003C_003E8__locals11 = _003C_003Ec._003C_003E9;
												chainDialogPlayer2 = chainDialogPlayer;
												func6 = (DisableUnLockType value) => value != DisableUnLockType.UnlockCutInVoice;
												chainDialogPlayer2 = chainDialogPlayer;
												_003C_003Ec._003C_003E9__18_10 = func6;
												chainDialogPlayer2 = chainDialogPlayer;
											}
											chainDialogPlayer2 = chainDialogPlayer;
											if (source7.All(func6))
											{
												int releaseConditionId2 = masterTopic.releaseConditionId;
												chainDialogPlayer2 = chainDialogPlayer;
												MasterIngameCutinCharacters masterInGameCutInCharacter = ReleaseConditionUtility.GetMasterInGameCutInCharacter(releaseConditionId2);
												chainDialogPlayer2 = chainDialogPlayer;
												if (!pairCharacterIds.IsNullOrEmpty())
												{
													chainDialogPlayer2 = chainDialogPlayer;
													MasterDataManager instance9 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
													chainDialogPlayer2 = chainDialogPlayer;
													chainDialogPlayer2 = chainDialogPlayer;
													int gameCharacterUnitId = masterInGameCutInCharacter.gameCharacterUnitId1;
													chainDialogPlayer2 = chainDialogPlayer;
													MasterGameCharacterUnit masterGameCharacterUnit = instance9.GetMasterGameCharacterUnit(gameCharacterUnitId);
													chainDialogPlayer2 = chainDialogPlayer;
													int gameCharacterId2 = masterGameCharacterUnit.gameCharacterId;
													chainDialogPlayer2 = chainDialogPlayer;
													if (pairCharacterIds.Contains(gameCharacterId2))
													{
														chainDialogPlayer2 = chainDialogPlayer;
														MasterDataManager instance10 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
														chainDialogPlayer2 = chainDialogPlayer;
														int gameCharacterUnitId2 = masterInGameCutInCharacter.gameCharacterUnitId2;
														chainDialogPlayer2 = chainDialogPlayer;
														MasterGameCharacterUnit masterGameCharacterUnit2 = instance10.GetMasterGameCharacterUnit(gameCharacterUnitId2);
														chainDialogPlayer2 = chainDialogPlayer;
														int gameCharacterId3 = masterGameCharacterUnit2.gameCharacterId;
														chainDialogPlayer2 = chainDialogPlayer;
														if (pairCharacterIds.Contains(gameCharacterId3))
														{
															chainDialogPlayer2 = chainDialogPlayer;
															chainDialogPlayer2 = chainDialogPlayer;
															list7.Add(masterTopic);
														}
													}
												}
											}
										}
									}
								}
							}
						}
						IL_1725:
						if (num5 + 1 >= unlockTopics.Length)
						{
							break;
						}
						num4++;
						num5++;
						continue;
						IL_12ad:
						global::System.Collections.Generic.HashSet<global::Sekai.DisableUnLockType> source8 = disableUnLockTypes;
						global::System.Func<global::Sekai.DisableUnLockType, bool> func7 = _003C_003Ec._003C_003E9__18_9;
						if (func7 == null)
						{
							_003C_003Ec CS_0024_003C_003E8__locals12 = _003C_003Ec._003C_003E9;
							chainDialogPlayer2 = chainDialogPlayer;
							func7 = (DisableUnLockType value) => value != DisableUnLockType.UnlockEventStory;
							chainDialogPlayer2 = chainDialogPlayer;
							_003C_003Ec._003C_003E9__18_9 = func7;
							chainDialogPlayer2 = chainDialogPlayer;
						}
						chainDialogPlayer2 = chainDialogPlayer;
						if (source8.All(func7))
						{
							chainDialogPlayer2 = chainDialogPlayer;
							chainDialogPlayer2 = chainDialogPlayer;
							list6.Add(masterTopic);
						}
						goto IL_1725;
					}
				}
				if (chainDialogPlayer != null)
				{
					chainDialogPlayer3 = chainDialogPlayer;
				}
				else
				{
					chainDialogPlayer2 = null;
					ScreenManager instance11 = ScreenManager.Instance;
					chainDialogPlayer2 = null;
					chainDialogPlayer2 = null;
					chainDialogPlayer3 = instance11.CreateChainDialogPlayer();
				}
				global::System.Func<global::Sekai.UserResource, bool> func8 = _003C_003Ec._003C_003E9__18_1;
				if (func8 == null)
				{
					_003C_003Ec CS_0024_003C_003E8__locals13 = _003C_003Ec._003C_003E9;
					chainDialogPlayer2 = chainDialogPlayer3;
					func8 = (UserResource x) => x.ResourceType == global::Sekai.Constants.ResourceType.mysekai_item;
					chainDialogPlayer2 = chainDialogPlayer3;
					_003C_003Ec._003C_003E9__18_1 = func8;
					chainDialogPlayer2 = chainDialogPlayer3;
				}
				chainDialogPlayer2 = chainDialogPlayer3;
				global::System.Collections.Generic.IEnumerable<global::Sekai.UserResource> source9 = list10.Where(func8);
				global::System.Func<global::Sekai.UserResource, bool> func9 = _003C_003Ec._003C_003E9__18_2;
				if (func9 == null)
				{
					_003C_003Ec CS_0024_003C_003E8__locals14 = _003C_003Ec._003C_003E9;
					chainDialogPlayer2 = chainDialogPlayer3;
					func9 = (UserResource resource) =>
					{
						global::Sekai.ApiData.MasterMysekaiItem mysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(resource.resourceId);
						return mysekaiItem != null && mysekaiItem.MysekaiItemType == MysekaiItemType.surplus_blueprint;
					};
					chainDialogPlayer2 = chainDialogPlayer3;
					_003C_003Ec._003C_003E9__18_2 = func9;
					chainDialogPlayer2 = chainDialogPlayer3;
				}
				chainDialogPlayer2 = chainDialogPlayer3;
				global::System.Collections.Generic.IEnumerable<global::Sekai.UserResource> source10 = source9.Where(func9);
				chainDialogPlayer2 = chainDialogPlayer3;
				global::System.Collections.Generic.List<global::Sekai.UserResource> list13 = source10.ToList();
				chainDialogPlayer2 = chainDialogPlayer3;
				global::System.Collections.Generic.IEnumerable<global::Sekai.UserResource> source11 = list10.Except(list13);
				chainDialogPlayer2 = chainDialogPlayer3;
				global::System.Collections.Generic.List<global::Sekai.UserResource> list14 = source11.ToList();
				global::System.Func<global::Sekai.UserResource, bool> func10 = _003C_003Ec._003C_003E9__18_3;
				if (func10 == null)
				{
					_003C_003Ec CS_0024_003C_003E8__locals15 = _003C_003Ec._003C_003E9;
					chainDialogPlayer2 = chainDialogPlayer3;
					func10 = (UserResource x) => x.ResourceType == global::Sekai.Constants.ResourceType.mysekai_item;
					chainDialogPlayer2 = chainDialogPlayer3;
					_003C_003Ec._003C_003E9__18_3 = func10;
					chainDialogPlayer2 = chainDialogPlayer3;
				}
				chainDialogPlayer2 = chainDialogPlayer3;
				global::System.Collections.Generic.IEnumerable<global::Sekai.UserResource> source12 = list11.Where(func10);
				global::System.Func<global::Sekai.UserResource, bool> func11 = _003C_003Ec._003C_003E9__18_4;
				if (func11 == null)
				{
					_003C_003Ec CS_0024_003C_003E8__locals16 = _003C_003Ec._003C_003E9;
					chainDialogPlayer2 = chainDialogPlayer3;
					func11 = (UserResource resource) =>
					{
						global::Sekai.ApiData.MasterMysekaiItem mysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(resource.resourceId);
						return mysekaiItem != null && mysekaiItem.MysekaiItemType == MysekaiItemType.surplus_music_record;
					};
					chainDialogPlayer2 = chainDialogPlayer3;
					_003C_003Ec._003C_003E9__18_4 = func11;
					chainDialogPlayer2 = chainDialogPlayer3;
				}
				chainDialogPlayer2 = chainDialogPlayer3;
				global::System.Collections.Generic.IEnumerable<global::Sekai.UserResource> source13 = source12.Where(func11);
				chainDialogPlayer2 = chainDialogPlayer3;
				global::System.Collections.Generic.List<global::Sekai.UserResource> list15 = source13.ToList();
				chainDialogPlayer2 = chainDialogPlayer3;
				global::System.Collections.Generic.IEnumerable<global::Sekai.UserResource> source14 = list11.Except(list15);
				chainDialogPlayer2 = chainDialogPlayer3;
				global::System.Collections.Generic.List<global::Sekai.UserResource> list16 = source14.ToList();
				chainDialogPlayer2 = chainDialogPlayer3;
				chainDialogPlayer2 = chainDialogPlayer3;
				chainDialogPlayer2 = chainDialogPlayer3;
				int count = list.Count;
				if (list14.Count + count + list16.Count < 6)
				{
					chainDialogPlayer2 = chainDialogPlayer3;
					if (list14.Any())
					{
						chainDialogPlayer2 = chainDialogPlayer3;
						ShowMysekaiGetResourceSubWindowDialog(chainDialogPlayer3, list14, rewardBodyText);
					}
					chainDialogPlayer2 = chainDialogPlayer3;
					if (list16.Any())
					{
						chainDialogPlayer2 = chainDialogPlayer3;
						ShowMysekaiGetResourceSubWindowDialog(chainDialogPlayer3, list16, rewardBodyText);
					}
					chainDialogPlayer2 = chainDialogPlayer3;
					if (list.Any())
					{
						chainDialogPlayer2 = chainDialogPlayer3;
						ShowCommonRewardHorizonDialog(rewardBodyText, se, chainDialogPlayer3, list, isForceShowInnerText);
					}
				}
				else
				{
					chainDialogPlayer2 = chainDialogPlayer3;
					global::System.Collections.Generic.IEnumerable<global::Sekai.UserResource> first = list14.Concat(list16);
					chainDialogPlayer2 = chainDialogPlayer3;
					global::System.Collections.Generic.IEnumerable<global::Sekai.UserResource> source15 = first.Concat(list);
					chainDialogPlayer2 = chainDialogPlayer3;
					global::System.Collections.Generic.List<global::Sekai.UserResource> commonResources = source15.ToList();
					chainDialogPlayer2 = chainDialogPlayer3;
					ShowCommonRewardVerticalDialog(rewardTitleKey, se, chainDialogPlayer3, commonResources);
				}
				chainDialogPlayer2 = chainDialogPlayer3;
				if (list13.Any())
				{
					chainDialogPlayer2 = chainDialogPlayer3;
					ShowMysekaiGetResourceSubWindowDialog(chainDialogPlayer3, list13, rewardBodyText);
				}
				chainDialogPlayer2 = chainDialogPlayer3;
				if (list15.Any())
				{
					chainDialogPlayer2 = chainDialogPlayer3;
					ShowMysekaiGetResourceSubWindowDialog(chainDialogPlayer3, list15, rewardBodyText);
				}
				chainDialogPlayer2 = chainDialogPlayer3;
				int count2 = list2.Count;
				if (count2 >= 1)
				{
					if (count2 > 5)
					{
						chainDialogPlayer2 = chainDialogPlayer3;
						string empty = string.Empty;
						chainDialogPlayer2 = chainDialogPlayer3;
						chainDialogPlayer2 = chainDialogPlayer3;
					}
					else
					{
						chainDialogPlayer2 = chainDialogPlayer3;
						chainDialogPlayer2 = chainDialogPlayer3;
						CommonRewardSubWindowDialog commonRewardSubWindowDialog = chainDialogPlayer3.ChainSubWindowDialog<CommonRewardSubWindowDialog>(rewardBodyText, null, allowCloseExternal: true, DialogType.CommonRewardSubWindowDialog);
						chainDialogPlayer2 = chainDialogPlayer3;
						if (commonRewardSubWindowDialog != null)
						{
							chainDialogPlayer2 = chainDialogPlayer3;
							UserResource[] resources = list2.ToArray();
							chainDialogPlayer2 = chainDialogPlayer3;
							chainDialogPlayer2 = chainDialogPlayer3;
							commonRewardSubWindowDialog.Setup(resources, 0, se, rewardBodyText, isForceShowInnerText);
						}
					}
				}
				chainDialogPlayer2 = chainDialogPlayer3;
				if (list9.Count >= 1)
				{
					chainDialogPlayer2 = chainDialogPlayer3;
					chainDialogPlayer2 = chainDialogPlayer3;
					CommonRewardSubWindowDialog commonRewardSubWindowDialog2 = chainDialogPlayer3.ChainSubWindowDialog<CommonRewardSubWindowDialog>(rewardBodyText, null, allowCloseExternal: true, DialogType.CommonRewardSubWindowDialog);
					chainDialogPlayer2 = chainDialogPlayer3;
					if (commonRewardSubWindowDialog2 != null)
					{
						chainDialogPlayer2 = chainDialogPlayer3;
						UserResource[] resources2 = list9.ToArray();
						chainDialogPlayer2 = chainDialogPlayer3;
						chainDialogPlayer2 = chainDialogPlayer3;
						commonRewardSubWindowDialog2.Setup(resources2, 0, se, rewardBodyText, isForceShowInnerText);
					}
				}
				chainDialogPlayer2 = chainDialogPlayer3;
				if (list8.Count >= 1)
				{
					chainDialogPlayer2 = chainDialogPlayer3;
					global::System.Collections.Generic.List<global::Sekai.UserResource>.Enumerator enumerator = list8.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							UserResource current = enumerator.Current;
							HonorRewardSubWindowDialog honorRewardSubWindowDialog = chainDialogPlayer3.ChainSubWindowDialog<HonorRewardSubWindowDialog>(WordingManager.Get("WORD_ACHIEVEMENT_GET"), null, allowCloseExternal: true, DialogType.HonorRewardSubWindowDialog);
							if (honorRewardSubWindowDialog != null)
							{
								honorRewardSubWindowDialog.Setup(current, se);
							}
						}
					}
					finally
					{
						chainDialogPlayer2 = chainDialogPlayer3;
						enumerator.Dispose();
						chainDialogPlayer2 = chainDialogPlayer3;
					}
					if (list3.Count >= 1)
					{
						goto IL_2099;
					}
				}
				else
				{
					chainDialogPlayer2 = chainDialogPlayer3;
					if (list3.Count >= 1)
					{
						goto IL_2099;
					}
				}
				chainDialogPlayer2 = chainDialogPlayer3;
				if (list4.Count >= 1)
				{
					goto IL_2320;
				}
				IL_25c8:
				chainDialogPlayer2 = chainDialogPlayer3;
				if (list5.Count >= 1)
				{
					goto IL_25f9;
				}
				goto IL_27c1;
				IL_2edb:
				if (shouldPlayDialog)
				{
					chainDialogPlayer2 = chainDialogPlayer3;
					chainDialogPlayer2 = chainDialogPlayer3;
					chainDialogPlayer3.Play(null, onFinished);
				}
				goto end_IL_0006;
				IL_2320:
				chainDialogPlayer2 = chainDialogPlayer3;
				global::System.Collections.Generic.List<global::Sekai.MasterTopic>.Enumerator enumerator2 = list4.GetEnumerator();
				ResourceBoxDetail[] array2 = null;
				try
				{
					while (enumerator2.MoveNext())
					{
						MasterTopic current2 = enumerator2.Current;
						MasterShopItem masterShopItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterShopItem(current2.topicTypeId);
						if (masterShopItem != null)
						{
							MasterResourceBox masterResourceBox = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("shop_item", masterShopItem.resourceBoxId);
							if (masterResourceBox != null && masterResourceBox.IsExistDetails())
							{
								ResourceBoxDetail[] details = masterResourceBox.details;
								if (((details != null) ? details : array2) == null)
								{
									throw new global::System.NullReferenceException();
								}
								if ((details?.Length ?? array2.Length) == 0)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								string resourceType2 = ((details != null) ? details[0] : array2[0]).resourceType;
								if (resourceType2 == "area_item")
								{
									array2 = details;
									continue;
								}
								bool flag4 = resourceType2 == "music";
								array2 = details;
							}
						}
						else
						{
							global::CP.LogUtility.LogError("ショップアイテムの解放 not found shopItem:" + current2.topicTypeId);
						}
					}
				}
				finally
				{
					chainDialogPlayer2 = chainDialogPlayer3;
					enumerator2.Dispose();
					chainDialogPlayer2 = chainDialogPlayer3;
				}
				if (list5.Count >= 1)
				{
					goto IL_25f9;
				}
				goto IL_27c1;
				IL_2c84:
				chainDialogPlayer2 = chainDialogPlayer3;
				chainDialogPlayer2 = chainDialogPlayer3;
				global::System.Collections.Generic.List<int> list17 = new global::System.Collections.Generic.List<int>();
				chainDialogPlayer2 = chainDialogPlayer3;
				global::System.Collections.Generic.List<global::Sekai.MasterTopic>.Enumerator enumerator3 = list7.GetEnumerator();
				global::System.Exception ex2;
				while (true)
				{
					try
					{
						if (enumerator3.MoveNext())
						{
							MasterTopic topic = enumerator3.Current;
							bool flag5 = list17.Contains(topic.releaseConditionId);
							MasterTopic masterTopic2 = topic;
							if (flag5)
							{
								ExecuteTopicAPI(masterTopic2);
								continue;
							}
							list17.Add(masterTopic2.releaseConditionId);
							int releaseConditionTypeLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(topic.releaseConditionId).releaseConditionTypeLevel;
							switch (pairCharacterIds.Length)
							{
							case 0:
								throw new global::System.IndexOutOfRangeException();
							case 1:
								throw new global::System.IndexOutOfRangeException();
							}
							continue;
						}
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						break;
					}
					ex2 = null;
					break;
				}
				chainDialogPlayer2 = chainDialogPlayer3;
				enumerator3.Dispose();
				if (ex2 == null)
				{
					goto IL_2edb;
				}
				chainDialogPlayer2 = chainDialogPlayer3;
				throw ex2;
				IL_27f2:
				chainDialogPlayer2 = chainDialogPlayer3;
				global::System.Collections.Generic.List<global::Sekai.MasterTopic>.Enumerator enumerator4 = list6.GetEnumerator();
				try
				{
					while (enumerator4.MoveNext())
					{
						MasterTopic current3 = enumerator4.Current;
						MasterTopic topic2 = current3;
						EventStoryEpisode masterEventStoryEpisode2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStoryEpisode(topic2.topicTypeId);
						if (masterEventStoryEpisode2 != null)
						{
							MasterEventStory masterEventStory2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStory(masterEventStoryEpisode2.eventStoryId);
							string format;
							if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvent(masterEventStory2.eventId).IsWorldBloomEvent())
							{
							}
							else
							{
								format = WordingManager.GetFormat("MSG_UNLOCK_EVENTSTORY_BODY", masterEventStoryEpisode2.episodeNo, masterEventStoryEpisode2.title);
							}
						}
						else
						{
							global::CP.LogUtility.LogError("イベントストーリーの解放 not found episode:" + topic2.topicTypeId);
						}
					}
				}
				finally
				{
					chainDialogPlayer2 = chainDialogPlayer3;
					enumerator4.Dispose();
					chainDialogPlayer2 = chainDialogPlayer3;
				}
				if (list7.Count >= 1)
				{
					goto IL_2c84;
				}
				goto IL_2edb;
				IL_25f9:
				chainDialogPlayer2 = chainDialogPlayer3;
				global::System.Collections.Generic.List<global::Sekai.MasterTopic>.Enumerator enumerator5 = list5.GetEnumerator();
				try
				{
					while (enumerator5.MoveNext())
					{
						MasterTopic current4 = enumerator5.Current;
						MasterTopic topic3 = current4;
						MasterMusicDifficulty masterMusicDifficulty = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicDifficulty(topic3.topicTypeId);
						if (masterMusicDifficulty != null)
						{
							chainDialogPlayer3.ChainSubWindowDialog<MusicDifficultyUnlockSubWindowDialog>(null, () =>
							{
								ExecuteTopicAPI(topic3);
							}, allowCloseExternal: true, DialogType.MusicDifficultyUnlockSubWindowDialog).Setup(masterMusicDifficulty, se);
						}
						else
						{
							global::CP.LogUtility.LogError("楽曲難易度の解放 not found music difficulty:" + topic3.topicTypeId);
						}
					}
				}
				finally
				{
					chainDialogPlayer2 = chainDialogPlayer3;
					enumerator5.Dispose();
					chainDialogPlayer2 = chainDialogPlayer3;
				}
				if (list6.Count >= 1)
				{
					goto IL_27f2;
				}
				goto IL_2c53;
				IL_2099:
				chainDialogPlayer2 = chainDialogPlayer3;
				global::System.Collections.Generic.List<global::Sekai.MasterTopic>.Enumerator enumerator6 = list3.GetEnumerator();
				try
				{
					while (enumerator6.MoveNext())
					{
						MasterTopic current5 = enumerator6.Current;
						MasterTopic topic4 = current5;
						MasterUnitStoryEpisode masterUnitStoryEpisode = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisode(topic4.topicTypeId);
						if (masterUnitStoryEpisode != null)
						{
							chainDialogPlayer3.ChainSubWindowDialog<StoryUnlockDialog>(WordingManager.GetFormat("MSG_UNLOCK_UNITSTORY_BODY", masterUnitStoryEpisode.title), () =>
							{
								ExecuteTopicAPI(topic4);
							}, allowCloseExternal: true, DialogType.StoryUnlockDialog).Setup(masterUnitStoryEpisode, se);
						}
						else
						{
							global::CP.LogUtility.LogError("ユニットストーリーの解放 not found episode:" + topic4.topicTypeId);
						}
					}
				}
				finally
				{
					chainDialogPlayer2 = chainDialogPlayer3;
					enumerator6.Dispose();
					chainDialogPlayer2 = chainDialogPlayer3;
				}
				if (list4.Count >= 1)
				{
					goto IL_2320;
				}
				goto IL_25c8;
				IL_2c53:
				chainDialogPlayer2 = chainDialogPlayer3;
				if (list7.Count >= 1)
				{
					goto IL_2c84;
				}
				goto IL_2edb;
				IL_27c1:
				chainDialogPlayer2 = chainDialogPlayer3;
				if (list6.Count >= 1)
				{
					goto IL_27f2;
				}
				goto IL_2c53;
				end_IL_0006:;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				global::CP.SystemUtility.SafeCallback(onFinished);
				chainDialogPlayer3 = chainDialogPlayer2;
			}
			return chainDialogPlayer3;
		}

		private static void ShowCommonRewardVerticalDialog(string rewardTitleKey, DialogBase.OpenSE se, ChainDialogPlayer chainDialogPlayer, global::System.Collections.Generic.List<global::Sekai.UserResource> commonResources)
		{
		}

		private static void ShowCommonRewardHorizonDialog(string rewardBodyText, DialogBase.OpenSE se, ChainDialogPlayer chainDialogPlayer, global::System.Collections.Generic.List<global::Sekai.UserResource> commonResources, bool isForceShowInnerText)
		{
			CommonRewardSubWindowDialog commonRewardSubWindowDialog = chainDialogPlayer.ChainSubWindowDialog<CommonRewardSubWindowDialog>(rewardBodyText, null, allowCloseExternal: true, DialogType.CommonRewardSubWindowDialog);
			if (commonRewardSubWindowDialog != null)
			{
				commonRewardSubWindowDialog.Setup(commonResources.ToArray(), 0, se, rewardBodyText, isForceShowInnerText);
			}
		}

		public static void ShowMysekaiGetResourceSubWindowDialog(ChainDialogPlayer chainDialogPlayer, global::System.Collections.Generic.List<global::Sekai.UserResource> resources, string messageBodyKey)
		{
			foreach (UserResource resource in resources)
			{
			}
		}

		public static void ExecuteTopicAPI(MasterTopic topic)
		{
		}

		public static void ShowNewReleaseConditionDialog(global::System.Action onFinished)
		{
			UserReleaseCondition[] newReleaseConditions = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.newReleaseConditions;
			global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveCharacter> list = new global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveCharacter>();
			global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck> list2 = new global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>();
			if (newReleaseConditions != null)
			{
				global::System.Collections.Generic.List<global::Sekai.UserReleaseCondition> list3 = newReleaseConditions.ToList();
				if (newReleaseConditions.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						UserReleaseCondition userReleaseCondition = newReleaseConditions[(nint)num];
						foreach (MasterChallengeLiveCharacter value in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterChallengeLiveCharacterMap().Values)
						{
							if (value.releaseConditionId == userReleaseCondition.releaseConditionId)
							{
								if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetReleaseCondition(value.orReleaseConditionId) == null)
								{
									list.Add(value);
								}
								if (list3.Contains(userReleaseCondition))
								{
									bool flag = list3.Remove(userReleaseCondition);
								}
							}
							foreach (MasterChallengeLiveDeck masterChallengeLiveDeck in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterChallengeLiveDecks(value.characterId))
							{
								if (masterChallengeLiveDeck.releaseConditionId == userReleaseCondition.releaseConditionId)
								{
									list2.Add(masterChallengeLiveDeck);
									if (list3.Contains(userReleaseCondition))
									{
										bool flag2 = list3.Remove(userReleaseCondition);
									}
								}
							}
						}
						if (num + 1L >= newReleaseConditions.Length)
						{
							break;
						}
						num++;
					}
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.newReleaseConditions = list3.ToArray();
			}
			ChainDialogPlayer chainDialogPlayer = ScreenManager.Instance.CreateChainDialogPlayer();
			if (list.Count >= 1)
			{
				foreach (MasterChallengeLiveCharacter item in list)
				{
					chainDialogPlayer.ChainSubWindowDialog<ChallengeLiveUnlockSubWindowDialog>(null, null, allowCloseExternal: true, DialogType.ChallengeLiveUnlockSubWindowDialog).Setup(item.characterId, unlockSupportMember: false);
				}
			}
			if (list2.Count >= 1)
			{
				global::System.Collections.Generic.List<int> list4 = new global::System.Collections.Generic.List<int>();
				foreach (MasterChallengeLiveDeck item2 in list2)
				{
					MasterChallengeLiveDeck deck = item2;
					if (!list4.Exists((int characterId) => deck.characterId == characterId))
					{
						chainDialogPlayer.ChainSubWindowDialog<ChallengeLiveUnlockSubWindowDialog>(null, null, allowCloseExternal: true, DialogType.ChallengeLiveUnlockSubWindowDialog).Setup(deck.characterId, unlockSupportMember: true);
						list4.Add(deck.characterId);
					}
				}
			}
			chainDialogPlayer.Play(null, onFinished);
		}

		public static void UpdateEnalbeScroll(global::UnityEngine.UI.ScrollRect scrollRect)
		{
			if (scrollRect.movementType == global::UnityEngine.UI.ScrollRect.MovementType.Unrestricted)
			{
				return;
			}
			bool horizontal = scrollRect.horizontal;
			bool vertical = scrollRect.vertical;
			global::UnityEngine.UI.Scrollbar scrollbar;
			if (horizontal)
			{
				if (vertical)
				{
					return;
				}
				global::UnityEngine.Rect rect = scrollRect.viewport.rect;
				global::UnityEngine.Rect rect2 = scrollRect.content.rect;
				scrollRect.enabled = rect.width < rect2.width;
				if (!(scrollRect.horizontalScrollbar != null))
				{
					return;
				}
				scrollbar = scrollRect.horizontalScrollbar;
			}
			else
			{
				if (horizontal || !vertical)
				{
					return;
				}
				global::UnityEngine.Rect rect3 = scrollRect.viewport.rect;
				global::UnityEngine.Rect rect4 = scrollRect.content.rect;
				scrollRect.enabled = rect3.height < rect4.height;
				if (!(scrollRect.verticalScrollbar != null))
				{
					return;
				}
				scrollbar = scrollRect.verticalScrollbar;
			}
			scrollbar.gameObject.SetActive(scrollRect.enabled);
		}

		public static global::DG.Tweening.Tweener BlinkImage(global::UnityEngine.UI.Graphic image, float interval, int count, float delay, global::System.Action onFinished = null)
		{
			global::UnityEngine.Color color = image.color;
			global::UnityEngine.Color color2 = new global::UnityEngine.Color
			{
				r = color.r,
				g = color.g,
				b = color.b
			};
			global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> tweenerCore = global::DG.Tweening.DOTween.To(() => color2.a, (float x) =>
			{
				global::UnityEngine.UI.Graphic graphic = image;
				color2.a = x;
				float g = color2.g;
				float b = color2.b;
				float r = color2.r;
				graphic.color = new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = x
				};
			}, 1f, interval).SetLoops(1 | ((count & 0x7FFFFFFF) << 1), global::DG.Tweening.LoopType.Yoyo).SetDelay(0f);
			global::DG.Tweening.Tweener tweener = ((global::DG.Tweening.Tweener)tweenerCore).OnComplete((global::DG.Tweening.TweenCallback)(() =>
			{
				onFinished?.Invoke();
			}));
			return tweenerCore;
		}

		public static global::DG.Tweening.Tweener FadeAlpha(global::UnityEngine.UI.Graphic image, float target, float duration, float delay, global::System.Action onFinished = null)
		{
			global::UnityEngine.Color color = image.color;
			global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> tweenerCore = global::DG.Tweening.DOTween.To(() => color.a, (float x) =>
			{
				global::UnityEngine.UI.Graphic graphic = image;
				color.a = x;
				float g = color.g;
				float b = color.b;
				float r = color.r;
				graphic.color = new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = x
				};
			}, target, duration).SetDelay(delay);
			global::DG.Tweening.Tweener tweener = ((global::DG.Tweening.Tweener)tweenerCore).OnComplete((global::DG.Tweening.TweenCallback)(() =>
			{
				onFinished?.Invoke();
			}));
			return tweenerCore;
		}

		public static void DestroyLiveTransition()
		{
		}

		public static void PlayMysekaiBlackTransition(global::System.Action onFinished, string seName = "SE_AREA_TRANSITION_SEKAI")
		{
			DestroyMysekaiBlackTransition();
		}

		private static void DestroyMysekaiTransition()
		{
		}

		private static void DestroyMysekaiBlackTransition()
		{
		}

		public static AdditionalDownloadConfirmDialog ShowDownloadConfirmDialog(long dlSize, string messageKey, global::System.Action onOK, global::System.Action onCancel, DisplayLayerType layer = DisplayLayerType.Layer_Dialog)
		{
			AdditionalDownloadConfirmDialog additionalDownloadConfirmDialog = ScreenManager.Instance.Show2ButtonDialog<AdditionalDownloadConfirmDialog>(DialogType.AdditionalDownloadConfirmDialog, onOK, onCancel, layer);
			additionalDownloadConfirmDialog.Setup(global::System.Math.Round(global::System.Math.Ceiling((double)dlSize * 10.0 * (1.0 / 1024.0) * (1.0 / 1024.0)) / 10.0, 1, global::System.MidpointRounding.AwayFromZero).ToString(), messageKey);
			return additionalDownloadConfirmDialog;
		}

		public static AdditionalDownloadConfirmDialog ShowAllMVDownloadConfirmDialog(long dlSize, string messageKey, global::System.Action onOK, global::System.Action onCancel, DisplayLayerType layer = DisplayLayerType.Layer_Dialog)
		{
			AdditionalDownloadConfirmDialog additionalDownloadConfirmDialog = ScreenManager.Instance.Show2ButtonDialog<AdditionalDownloadConfirmDialog>(DialogType.AllMVDownloadConfirmDialog, onOK, onCancel, layer);
			additionalDownloadConfirmDialog.Setup(global::System.Math.Round(global::System.Math.Ceiling((double)dlSize * 10.0 * (1.0 / 1024.0) * (1.0 / 1024.0)) / 10.0, 1, global::System.MidpointRounding.AwayFromZero).ToString(), messageKey);
			return additionalDownloadConfirmDialog;
		}

		public static void ShowDownloadErrorDialog(AssetBundleManager.DownloadInfo downloadInfo, global::System.Action onCancel)
		{
			switch (downloadInfo.ResultCode)
			{
			case AssetBundleManager.DownloadResultCode.StorageError:
			{
				ScreenManager instance = ScreenManager.Instance;
				global::System.Action action = () =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
				};
				Common1ButtonDialog common1ButtonDialog;
				common1ButtonDialog = instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_ERROR", "MSG_STRAGE_ERROR", "WORD_OK", action, DisplayLayerType.Layer_Overlay);
				break;
			}
			default:
			{
				Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "WORD_ERROR", "MSG_DOWNLOAD_ERROR", "WORD_RETRY", "WORD_CANCEL", () =>
				{
					downloadInfo.ErrorAction = AssetBundleManager.DownloadErrorAction.Retry;
				}, onCancel, DisplayLayerType.Layer_Overlay);
				break;
			}
			case AssetBundleManager.DownloadResultCode.ExceptionError:
			{
				ScreenManager instance = ScreenManager.Instance;
				global::System.Action action = () =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
				};
				Common1ButtonDialog common1ButtonDialog;
				common1ButtonDialog = instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_ERROR", "MSG_ERROR_TO_TITLE", "WORD_OK", action, DisplayLayerType.Layer_Overlay);
				break;
			}
			}
		}

		public static global::UnityEngine.Canvas GetBelongedCanvas(global::UnityEngine.EventSystems.UIBehaviour ui)
		{
			global::UnityEngine.Canvas component = ui.GetComponent<global::UnityEngine.Canvas>();
			if (component != null)
			{
				return component;
			}
			return GetBelongedCanvas(ui.transform.parent);
		}

		[global::System.ObsoleteAttribute("引数にTransformを指定するのは非推奨です。可能ならUIBehaviourを継承した型で渡してください")]
		public static global::UnityEngine.Canvas GetBelongedCanvas(global::UnityEngine.Transform transform)
		{
			global::UnityEngine.Transform transform2 = transform;
			global::UnityEngine.Canvas canvas;
			while (true)
			{
				if (!(transform2 == null))
				{
					canvas = transform2.GetComponent<global::UnityEngine.Canvas>();
					if (canvas != null)
					{
						break;
					}
					transform2 = transform2.parent;
					continue;
				}
				canvas = null;
				break;
			}
			return canvas;
		}

		public static void GizmosDrawCircle(global::UnityEngine.Vector3 worldCenterPosition, float radius, global::UnityEngine.Canvas canvas)
		{
			global::UnityEngine.Transform transform = canvas.transform;
			global::UnityEngine.Gizmos.matrix = transform.localToWorldMatrix;
			DrawWireCircle(transform.InverseTransformPoint(worldCenterPosition), radius);
		}

		private static void DrawWireCircle(global::UnityEngine.Vector3 center, float radius, int vertexCount = 60)
		{
			if ((uint)vertexCount >> 31 << 31 != 0)
			{
				return;
			}
			float y = global::UnityEngine.Vector3.zero.y;
			float z = global::UnityEngine.Vector3.zero.z;
			float x = global::UnityEngine.Vector3.zero.x;
			int num = 0;
			float sine = default;
			float cosine = default;
			while (true)
			{
				global::ReSekai.Decompiler.NativeImports.sincosf((((vertexCount & 1) != 0) ? ((float)3.141592653589793 / 2f) : ((float)3.141592653589793 * 2f / (float)vertexCount * 0.5f + (float)3.141592653589793 / 2f)) + (float)3.141592653589793 * 2f / (float)vertexCount * (float)num, ref sine, ref cosine);
				global::UnityEngine.Vector3 vector = global::UnityEngine.Quaternion.identity * new global::UnityEngine.Vector3
				{
					x = cosine * radius,
					y = sine * radius
				};
				if (num != 0)
				{
					global::UnityEngine.Gizmos.DrawLine(new global::UnityEngine.Vector3
					{
						x = x,
						y = y,
						z = z
					}, new global::UnityEngine.Vector3
					{
						x = center.x + vector.x,
						y = center.y + vector.y,
						z = center.z + vector.z
					});
				}
				if (num + 1 > vertexCount)
				{
					break;
				}
				int num2 = num + 1;
				float num3 = center.x + vector.x;
				float num4 = center.y + vector.y;
				z = center.z + vector.z;
				y = num4;
				x = num3;
				num = num2;
			}
		}
	}
}
