using System;
using System.Collections.Generic;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class ProfileClearContentView : GeneralContentViewBase, IClickableContent
	{
		private const int NOTE_RESULT_TYPE_COUNT = 3;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsTabGroup tabGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup tabCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh clearEasy;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh clearNormal;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh clearHard;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh clearExpert;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh clearMaster;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh clearAppend;

		private global::System.Collections.Generic.List<global::Sekai.UIPartsSelectorCell.ViewData> tabViewDataList;

		private readonly int[][] clearCounts = new int[3][];

		public override void Setup(global::Sekai.GetUserProfileResponse source)
		{
			int[][] array7 = default;
			int num6 = default;
			int[] array6 = default;
			int[][] array5 = default;
			int num5 = default;
			int[] array4 = default;
			global::Sekai.UserMusicResult[] array = CustomProfileUtility.ExcludeLimitedTimeMusic(source.userMusicResults);
			global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> calculatedMusicSet = new global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)>();
			int[][] array2 = clearCounts;
			int[] array3 = new int[6];
			int num = array?.Count((global::Sekai.UserMusicResult x) =>
			{
				if (x.MusicDifficulty == global::Sekai.MusicDifficulty.easy)
				{
					if (!(x.playResult != "not_clear"))
					{
						return false;
					}
					global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
					int musicId = x.musicId;
					global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
					(int, global::Sekai.MusicDifficulty) tuple = default;
					return hashSet.Add((musicId, musicDifficulty));
				}
				return false;
			}) ?? 0;
			int num2 = array3.Length;
			array3[0] = num;
			int num4;
			if (array != null)
			{
				array3[1] = array.Count((global::Sekai.UserMusicResult x) =>
				{
					if (x.MusicDifficulty == global::Sekai.MusicDifficulty.normal)
					{
						if (!(x.playResult != "not_clear"))
						{
							return false;
						}
						global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
						int musicId = x.musicId;
						global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
						(int, global::Sekai.MusicDifficulty) tuple = default;
						return hashSet.Add((musicId, musicDifficulty));
					}
					return false;
				});
				array3[2] = array.Count((global::Sekai.UserMusicResult x) =>
				{
					if (x.MusicDifficulty == global::Sekai.MusicDifficulty.hard)
					{
						if (!(x.playResult != "not_clear"))
						{
							return false;
						}
						global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
						int musicId = x.musicId;
						global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
						(int, global::Sekai.MusicDifficulty) tuple = default;
						return hashSet.Add((musicId, musicDifficulty));
					}
					return false;
				});
				array3[3] = array.Count((global::Sekai.UserMusicResult x) =>
				{
					if (x.MusicDifficulty == global::Sekai.MusicDifficulty.expert)
					{
						if (!(x.playResult != "not_clear"))
						{
							return false;
						}
						global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
						int musicId = x.musicId;
						global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
						(int, global::Sekai.MusicDifficulty) tuple = default;
						return hashSet.Add((musicId, musicDifficulty));
					}
					return false;
				});
				int num3 = array.Count((global::Sekai.UserMusicResult x) =>
				{
					if (x.MusicDifficulty == global::Sekai.MusicDifficulty.master)
					{
						if (!(x.playResult != "not_clear"))
						{
							return false;
						}
						global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
						int musicId = x.musicId;
						global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
						(int, global::Sekai.MusicDifficulty) tuple = default;
						return hashSet.Add((musicId, musicDifficulty));
					}
					return false;
				});
				if ((uint)array3.Length < 5u)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array3[4] = num3;
			}
			else
			{
				array3[1] = 0;
				array3[2] = 0;
				array3[3] = 0;
				array3[4] = 0;
				if (array == null)
				{
					num4 = 0;
					goto IL_02a2;
				}
			}
			num4 = array.Count((global::Sekai.UserMusicResult x) =>
			{
				if (x.MusicDifficulty == global::Sekai.MusicDifficulty.append)
				{
					if (!(x.playResult != "not_clear"))
					{
						return false;
					}
					global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
					int musicId = x.musicId;
					global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
					(int, global::Sekai.MusicDifficulty) tuple = default;
					return hashSet.Add((musicId, musicDifficulty));
				}
				return false;
			});
			goto IL_02a2;
			IL_07e8:
			array4[5] = num5;
			array5[2] = array4;
			SetupTabGroup();
			return;
			IL_0545:
			array6[5] = num6;
			array7[1] = array6;
			calculatedMusicSet = new global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)>();
			array5 = clearCounts;
			array4 = new int[6];
			int num7 = array?.Count((global::Sekai.UserMusicResult x) =>
			{
				if (x.MusicDifficulty == global::Sekai.MusicDifficulty.easy)
				{
					if (!x.fullPerfectFlg)
					{
						return false;
					}
					global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
					int musicId = x.musicId;
					global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
					(int, global::Sekai.MusicDifficulty) tuple = default;
					return hashSet.Add((musicId, musicDifficulty));
				}
				return false;
			}) ?? 0;
			int num8 = array4.Length;
			array4[0] = num7;
			if (array != null)
			{
				array4[1] = array.Count((global::Sekai.UserMusicResult x) =>
				{
					if (x.MusicDifficulty == global::Sekai.MusicDifficulty.normal)
					{
						if (!x.fullPerfectFlg)
						{
							return false;
						}
						global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
						int musicId = x.musicId;
						global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
						(int, global::Sekai.MusicDifficulty) tuple = default;
						return hashSet.Add((musicId, musicDifficulty));
					}
					return false;
				});
				array4[2] = array.Count((global::Sekai.UserMusicResult x) =>
				{
					if (x.MusicDifficulty == global::Sekai.MusicDifficulty.hard)
					{
						if (!x.fullPerfectFlg)
						{
							return false;
						}
						global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
						int musicId = x.musicId;
						global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
						(int, global::Sekai.MusicDifficulty) tuple = default;
						return hashSet.Add((musicId, musicDifficulty));
					}
					return false;
				});
				array4[3] = array.Count((global::Sekai.UserMusicResult x) =>
				{
					if (x.MusicDifficulty == global::Sekai.MusicDifficulty.expert)
					{
						if (!x.fullPerfectFlg)
						{
							return false;
						}
						global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
						int musicId = x.musicId;
						global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
						(int, global::Sekai.MusicDifficulty) tuple = default;
						return hashSet.Add((musicId, musicDifficulty));
					}
					return false;
				});
				int num9 = array.Count((global::Sekai.UserMusicResult x) =>
				{
					if (x.MusicDifficulty == global::Sekai.MusicDifficulty.master)
					{
						if (!x.fullPerfectFlg)
						{
							return false;
						}
						global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
						int musicId = x.musicId;
						global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
						(int, global::Sekai.MusicDifficulty) tuple = default;
						return hashSet.Add((musicId, musicDifficulty));
					}
					return false;
				});
				if ((uint)array4.Length < 5u)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array4[4] = num9;
			}
			else
			{
				array4[1] = 0;
				array4[2] = 0;
				array4[3] = 0;
				array4[4] = 0;
				if (array == null)
				{
					num5 = 0;
					goto IL_07e8;
				}
			}
			num5 = array.Count((global::Sekai.UserMusicResult x) =>
			{
				if (x.MusicDifficulty == global::Sekai.MusicDifficulty.append)
				{
					if (!x.fullPerfectFlg)
					{
						return false;
					}
					global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
					int musicId = x.musicId;
					global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
					(int, global::Sekai.MusicDifficulty) tuple = default;
					return hashSet.Add((musicId, musicDifficulty));
				}
				return false;
			});
			goto IL_07e8;
			IL_02a2:
			array3[5] = num4;
			array2[0] = array3;
			calculatedMusicSet = new global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)>();
			array7 = clearCounts;
			array6 = new int[6];
			int num10 = array?.Count((global::Sekai.UserMusicResult x) =>
			{
				if (x.MusicDifficulty == global::Sekai.MusicDifficulty.easy)
				{
					if (!x.fullComboFlg && !x.fullPerfectFlg)
					{
						return false;
					}
					global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
					int musicId = x.musicId;
					global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
					(int, global::Sekai.MusicDifficulty) tuple = default;
					return hashSet.Add((musicId, musicDifficulty));
				}
				return false;
			}) ?? 0;
			int num11 = array6.Length;
			array6[0] = num10;
			if (array != null)
			{
				array6[1] = array.Count((global::Sekai.UserMusicResult x) =>
				{
					if (x.MusicDifficulty == global::Sekai.MusicDifficulty.normal)
					{
						if (!x.fullComboFlg && !x.fullPerfectFlg)
						{
							return false;
						}
						global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
						int musicId = x.musicId;
						global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
						(int, global::Sekai.MusicDifficulty) tuple = default;
						return hashSet.Add((musicId, musicDifficulty));
					}
					return false;
				});
				array6[2] = array.Count((global::Sekai.UserMusicResult x) =>
				{
					if (x.MusicDifficulty == global::Sekai.MusicDifficulty.hard)
					{
						if (!x.fullComboFlg && !x.fullPerfectFlg)
						{
							return false;
						}
						global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
						int musicId = x.musicId;
						global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
						(int, global::Sekai.MusicDifficulty) tuple = default;
						return hashSet.Add((musicId, musicDifficulty));
					}
					return false;
				});
				array6[3] = array.Count((global::Sekai.UserMusicResult x) =>
				{
					if (x.MusicDifficulty == global::Sekai.MusicDifficulty.expert)
					{
						if (!x.fullComboFlg && !x.fullPerfectFlg)
						{
							return false;
						}
						global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
						int musicId = x.musicId;
						global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
						(int, global::Sekai.MusicDifficulty) tuple = default;
						return hashSet.Add((musicId, musicDifficulty));
					}
					return false;
				});
				int num12 = array.Count((global::Sekai.UserMusicResult x) =>
				{
					if (x.MusicDifficulty == global::Sekai.MusicDifficulty.master)
					{
						if (!x.fullComboFlg && !x.fullPerfectFlg)
						{
							return false;
						}
						global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
						int musicId = x.musicId;
						global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
						(int, global::Sekai.MusicDifficulty) tuple = default;
						return hashSet.Add((musicId, musicDifficulty));
					}
					return false;
				});
				if ((uint)array6.Length < 5u)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array6[4] = num12;
			}
			else
			{
				array6[1] = 0;
				array6[2] = 0;
				array6[3] = 0;
				array6[4] = 0;
				if (array == null)
				{
					num6 = 0;
					goto IL_0545;
				}
			}
			num6 = array.Count((global::Sekai.UserMusicResult x) =>
			{
				if (x.MusicDifficulty == global::Sekai.MusicDifficulty.append)
				{
					if (!x.fullComboFlg && !x.fullPerfectFlg)
					{
						return false;
					}
					global::System.Collections.Generic.HashSet<(int, global::Sekai.MusicDifficulty)> hashSet = calculatedMusicSet;
					int musicId = x.musicId;
					global::Sekai.MusicDifficulty musicDifficulty = x.MusicDifficulty;
					(int, global::Sekai.MusicDifficulty) tuple = default;
					return hashSet.Add((musicId, musicDifficulty));
				}
				return false;
			});
			goto IL_0545;
		}

		public override void Setup(global::Sekai.GetAnotherProfileResponse source)
		{
			global::Sekai.AnotherUserMusicDifficultyClearCount[] userMusicDifficultyClearCount = source.userMusicDifficultyClearCount;
			int[][] array = clearCounts;
			int[] array2 = new int[6];
			int num;
			int[] array3;
			int[][] array4;
			if (userMusicDifficultyClearCount != null)
			{
				num = userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.easy.ToString()).liveClear;
				array3 = array2;
				array4 = array;
			}
			else
			{
				num = 0;
				array3 = null;
				array4 = null;
			}
			array2[0] = num;
			int num2;
			int num3;
			int[] array6;
			long num6;
			int num7;
			if (userMusicDifficultyClearCount != null)
			{
				num2 = userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.normal.ToString()).liveClear;
				num3 = array3.Length;
				uint num4 = ((userMusicDifficultyClearCount != null) ? 1u : 0u) & 1u;
				ulong num5 = ((userMusicDifficultyClearCount != null) ? 1u : 0u) & 1u;
				int[] array5 = array3;
				array = array4;
				array6 = array5;
				num6 = (long)num5;
				num7 = (int)num4;
			}
			else
			{
				num3 = array2.Length;
				num7 = 1;
				array3 = array2;
				num6 = 1L;
				num2 = 0;
				array6 = null;
				array4 = null;
			}
			if ((uint)num7 >= (uint)num3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array3[(nint)num6] = num2;
			int num8;
			int num9;
			int[] array7;
			if (userMusicDifficultyClearCount != null)
			{
				num8 = userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.hard.ToString()).liveClear;
				num9 = array6.Length;
				array7 = array6;
				array = array4;
			}
			else
			{
				num9 = array3.Length;
				array6 = array3;
				num8 = 0;
				array7 = null;
				array4 = null;
			}
			if (2u >= (uint)num9)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array6[2] = num8;
			int num10;
			int num11;
			int[] array8;
			if (userMusicDifficultyClearCount != null)
			{
				num10 = userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.expert.ToString()).liveClear;
				num11 = array7.Length;
				array8 = array7;
				array = array4;
			}
			else
			{
				num11 = array6.Length;
				array7 = array6;
				num10 = 0;
				array8 = null;
				array4 = null;
			}
			if (3u >= (uint)num11)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array7[3] = num10;
			int num12;
			int num13;
			int[] array9;
			if (userMusicDifficultyClearCount != null)
			{
				num12 = userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.master.ToString()).liveClear;
				num13 = array8.Length;
				array9 = array8;
				array = array4;
			}
			else
			{
				num13 = array7.Length;
				array8 = array7;
				num12 = 0;
				array9 = null;
				array4 = null;
			}
			if (4u >= (uint)num13)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array8[4] = num12;
			int num14;
			int num15;
			if (userMusicDifficultyClearCount != null)
			{
				num14 = userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.append.ToString()).liveClear;
				num15 = array9.Length;
			}
			else
			{
				num15 = array8.Length;
				array9 = array8;
				num14 = 0;
				array4 = array;
			}
			if (5u >= (uint)num15)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array9[5] = num14;
			array4[0] = array9;
			int[][] array10 = clearCounts;
			int[] array11 = new int[6];
			int num16;
			long num18;
			int num19;
			int[][] array13;
			int[] array14;
			if (userMusicDifficultyClearCount != null)
			{
				num16 = userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.easy.ToString()).fullCombo;
				int[][] array12 = array10;
				uint num17 = ((userMusicDifficultyClearCount != null) ? 1u : 0u) & 1u;
				num18 = (uint)(((userMusicDifficultyClearCount != null) ? 1 : 0) & 1);
				num19 = (int)num17;
				array13 = array12;
				array14 = array11;
			}
			else
			{
				num16 = 0;
				array14 = null;
				array13 = null;
				num19 = 0;
				num18 = 1L;
			}
			array11[0] = num16;
			int num20;
			int num21;
			int[] array17;
			long num24;
			int num25;
			if (userMusicDifficultyClearCount != null)
			{
				num20 = userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.normal.ToString()).fullCombo;
				num21 = array14.Length;
				uint num22 = ((userMusicDifficultyClearCount != null) ? 1u : 0u) & 1u;
				ulong num23 = ((userMusicDifficultyClearCount != null) ? 1u : 0u) & 1u;
				int[] array15 = array14;
				int[][] array16 = array13;
				num18 = (uint)num19;
				array10 = array16;
				array17 = array15;
				num24 = (long)num23;
				num25 = (int)num22;
			}
			else
			{
				num21 = array11.Length;
				num25 = 1;
				array14 = array11;
				num24 = 1L;
				num20 = 0;
				array17 = null;
				array13 = null;
				num19 = 0;
			}
			if ((uint)num25 >= (uint)num21)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array14[(nint)num24] = num20;
			int num26;
			int num27;
			int[] array18;
			if (userMusicDifficultyClearCount != null)
			{
				num26 = userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.hard.ToString()).fullCombo;
				num27 = array17.Length;
				array18 = array17;
				array10 = array13;
				num18 = (uint)num19;
			}
			else
			{
				num27 = array14.Length;
				array17 = array14;
				num26 = 0;
				array18 = null;
				array13 = null;
				num19 = 0;
			}
			if (2u >= (uint)num27)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array17[2] = num26;
			int num28;
			int num29;
			int[] array19;
			if (userMusicDifficultyClearCount != null)
			{
				num28 = userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.expert.ToString()).fullCombo;
				num29 = array18.Length;
				array19 = array18;
				array10 = array13;
				num18 = (uint)num19;
			}
			else
			{
				num29 = array17.Length;
				array18 = array17;
				num28 = 0;
				array19 = null;
				array13 = null;
				num19 = 0;
			}
			if (3u >= (uint)num29)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array18[3] = num28;
			int num30;
			int num31;
			int[] array20;
			if (userMusicDifficultyClearCount != null)
			{
				num30 = userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.master.ToString()).fullCombo;
				num31 = array19.Length;
				array20 = array19;
				array10 = array13;
				num18 = (uint)num19;
			}
			else
			{
				num31 = array18.Length;
				array19 = array18;
				num30 = 0;
				array20 = null;
				array13 = null;
				num19 = 0;
			}
			if (4u >= (uint)num31)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array19[4] = num30;
			int num32;
			int num33;
			if (userMusicDifficultyClearCount != null)
			{
				num32 = userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.append.ToString()).fullCombo;
				num33 = array20.Length;
				num18 = (uint)num19;
			}
			else
			{
				num33 = array19.Length;
				array20 = array19;
				num32 = 0;
				array13 = array10;
			}
			if (5u >= (uint)num33)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array20[5] = num32;
			array13[(nint)num18] = array20;
			int[][] array21 = clearCounts;
			int[] array22 = new int[6];
			int num34;
			int[] array23;
			int[][] array24;
			int num35;
			long num36;
			if (userMusicDifficultyClearCount != null)
			{
				num34 = userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.easy.ToString()).allPerfect;
				array23 = array22;
				array24 = array21;
				num35 = 2;
				num36 = 2L;
			}
			else
			{
				num34 = 0;
				array23 = null;
				array24 = null;
				num35 = 0;
				num36 = 0L;
			}
			array22[0] = num34;
			int num37;
			int num38;
			int[] array26;
			long num41;
			int num42;
			if (userMusicDifficultyClearCount != null)
			{
				num37 = userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.normal.ToString()).allPerfect;
				num38 = array23.Length;
				uint num39 = ((userMusicDifficultyClearCount != null) ? 1u : 0u) & 1u;
				ulong num40 = ((userMusicDifficultyClearCount != null) ? 1u : 0u) & 1u;
				int[] array25 = array23;
				array21 = array24;
				array26 = array25;
				num41 = (long)num40;
				num42 = (int)num39;
			}
			else
			{
				num38 = array22.Length;
				num42 = 1;
				array23 = array22;
				num41 = 1L;
				num37 = 0;
				array26 = null;
				array24 = null;
				num35 = 0;
				num36 = 2L;
			}
			if ((uint)num42 >= (uint)num38)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array23[(nint)num41] = num37;
			int num43;
			int num44;
			int[] array27;
			if (userMusicDifficultyClearCount != null)
			{
				num43 = userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.hard.ToString()).allPerfect;
				num44 = array26.Length;
				array27 = array26;
				array21 = array24;
				num36 = (uint)num35;
			}
			else
			{
				num44 = array23.Length;
				array26 = array23;
				num43 = 0;
				array27 = null;
				array24 = null;
				num35 = 0;
			}
			if (2u >= (uint)num44)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array26[2] = num43;
			int num45;
			int num46;
			int[] array28;
			if (userMusicDifficultyClearCount != null)
			{
				num45 = userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.expert.ToString()).allPerfect;
				num46 = array27.Length;
				array28 = array27;
				array21 = array24;
				num36 = (uint)num35;
			}
			else
			{
				num46 = array26.Length;
				array27 = array26;
				num45 = 0;
				array28 = null;
				array24 = null;
				num35 = 0;
			}
			if (3u >= (uint)num46)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array27[3] = num45;
			int num47;
			int num48;
			int[] array29;
			if (userMusicDifficultyClearCount != null)
			{
				num47 = userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.master.ToString()).allPerfect;
				num48 = array28.Length;
				array29 = array28;
				array21 = array24;
				num36 = (uint)num35;
			}
			else
			{
				num48 = array27.Length;
				array28 = array27;
				num47 = 0;
				array29 = null;
				array24 = null;
				num35 = 0;
			}
			if (4u >= (uint)num48)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array28[4] = num47;
			int num49;
			int num50;
			if (userMusicDifficultyClearCount != null)
			{
				num49 = userMusicDifficultyClearCount.FirstOrDefault((global::Sekai.AnotherUserMusicDifficultyClearCount x) => x.musicDifficultyType == global::Sekai.MusicDifficulty.append.ToString()).allPerfect;
				num50 = array29.Length;
				num36 = (uint)num35;
			}
			else
			{
				num50 = array28.Length;
				array29 = array28;
				num49 = 0;
				array24 = array21;
			}
			if (5u >= (uint)num50)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array29[5] = num49;
			array24[(nint)num36] = array29;
			SetupTabGroup();
		}

		private void SetupTabGroup()
		{
			tabViewDataList = new global::System.Collections.Generic.List<global::Sekai.UIPartsSelectorCell.ViewData>();
			int num = 0;
			while (true)
			{
				global::Sekai.UIPartsSelectorCell.ViewData item = new global::Sekai.UIPartsSelectorCell.ViewData(num);
				tabViewDataList.Add(item);
				if (num + 1 == 3)
				{
					break;
				}
				num++;
			}
			tabGroup.OnSelectCell = SetViewType;
			global::System.Collections.Generic.List<global::Sekai.UIPartsSelectorCell.ViewData> list = tabViewDataList;
			tabGroup.Setup(0, list.ToArray());
			SetViewType(tabGroup.CurrentSelectedIndex);
		}

		public void SetEnableButton(bool enable)
		{
			foreach (global::Sekai.UIPartsSelectorCell.ViewData tabViewData in tabViewDataList)
			{
				tabViewData.IsEnabled = enable;
			}
			tabGroup.Refresh();
			if (tabCanvasGroup != null)
			{
				tabCanvasGroup.blocksRaycasts = enable;
			}
		}

		private void SetViewType(int index)
		{
			int[] array = clearCounts[index];
			clearEasy.text = array[0].ToString();
			int[] array2 = clearCounts[index];
			int num = array2.Length;
			clearNormal.text = array2[1].ToString();
			int[] array3 = clearCounts[index];
			int num2 = array3.Length;
			clearHard.text = array3[2].ToString();
			int[] array4 = clearCounts[index];
			int num3 = array4.Length;
			clearExpert.text = array4[3].ToString();
			int[] array5 = clearCounts[index];
			int num4 = array5.Length;
			clearMaster.text = array5[4].ToString();
			int[] array6 = clearCounts[index];
			int num5 = array6.Length;
			clearAppend.text = array6[5].ToString();
		}

		public override void Release()
		{
		}
	}
}
