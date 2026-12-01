using System;
using System.Collections.Generic;
using CP;
using Sekai.Core;
using UnityEngine;

namespace Sekai
{
	public static class LiveUtility
	{
		public const float NoteEndIgnoreFrameTime = 1f / 6f;

		public const int LaneCount = 11;

		public const float OneFrameTime = 1f / 60f;

		public const float HalfFrameTime = 1f / 120f;

		public const float JudgmentLifeTime = 0.3f;

		public const float JudgmentScaleCoefficient = 20f;

		public static readonly global::UnityEngine.Vector2 Vector2Zero = default;

		public static readonly global::UnityEngine.Vector3 Vector3Zero = default;

		public static readonly global::UnityEngine.Vector3 Vector3One = new global::UnityEngine.Vector3
		{
			x = 1f,
			y = 1f,
			z = 1f
		};

		public static readonly global::UnityEngine.Vector3 Vector3OneMinusX = new global::UnityEngine.Vector3
		{
			x = -1f,
			y = 1f,
			z = 1f
		};

		public static readonly global::UnityEngine.Vector2 Vector2Left = new global::UnityEngine.Vector2
		{
			x = -1f,
			y = 1f
		};

		public static readonly global::UnityEngine.Vector2 Vector2Right = new global::UnityEngine.Vector2
		{
			x = 1f,
			y = 1f
		};

		public static readonly global::UnityEngine.Vector3 FlickLeftEulerAngles = new global::UnityEngine.Vector3
		{
			z = 30f
		};

		public static readonly global::UnityEngine.Vector3 FlickRightEulerAngles = new global::UnityEngine.Vector3
		{
			z = -30f
		};

		private static readonly float NoteViewProgressStartValue = 0.072650254f;

		private static int baseOrderInLayer = 30;

		private static int progressOrderInLayer = 100;

		public static float ScreenDpiToInch(float distance)
		{
			return global::UnityEngine.Screen.dpi / 2.54f * distance;
		}

		public static bool IsNotPublishMusicError(APIResult result)
		{
			ClientErrorInfomation clientErrorInfo = result.ClientErrorInfo;
			if (clientErrorInfo != null)
			{
				ClientErrorResponse response = clientErrorInfo.Response;
				if (response == null)
				{
					return false;
				}
				if (response.HttpStatus != 404)
				{
					return false;
				}
				return response.ErrorCode == "music_not_published";
			}
			return false;
		}

		public static bool IsCustomMusicScoreUnavailableError(APIResult result)
		{
			ClientErrorInfomation clientErrorInfo = result.ClientErrorInfo;
			if (clientErrorInfo != null)
			{
				ClientErrorResponse response = clientErrorInfo.Response;
				if (response == null)
				{
					return false;
				}
				string errorCode = response.ErrorCode;
				if (!(errorCode == "custom_music_score_not_found"))
				{
					if (errorCode == "custom_music_score_banned")
					{
						return true;
					}
					return errorCode == "custom_music_score_deleted";
				}
				return true;
			}
			return false;
		}

		public static void OpenNotPublishMusicErrorDialog(global::System.Action onNotPublish)
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_NOT_PUBLISH_MUSIC_ERROR_TITLE", "MSG_NOT_PUBLISH_MUSIC_ERROR", "WORD_OK", () =>
			{
				onNotPublish?.Invoke();
			}, DisplayLayerType.Layer_Overlay);
		}

		public static void OpenStartLiveAPIErrorRetryCancelDialog(global::System.Action onRetry, global::System.Action onCancel)
		{
			Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "WORD_API_ERROR", "MSG_API_CLIENT_ERROR", "WORD_RETRY", "WORD_CANCEL", onRetry, onCancel, DisplayLayerType.Layer_Overlay);
		}

		public static void OpenStartLiveAPIErrorCancelDialog(global::System.Action callback)
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_API_ERROR", "MSG_API_CLIENT_ERROR", "WORD_OK", callback, DisplayLayerType.Layer_Overlay);
		}

		public static MusicCategory GetMusicCategoryByLiveMode(LiveSettingData.LiveModeType liveMode)
		{
			if ((uint)liveMode <= 4u)
			{
				return liveMode switch
				{
					LiveSettingData.LiveModeType.High3D => MusicCategory.mv, 
					LiveSettingData.LiveModeType.Default3D => MusicCategory.mv, 
					LiveSettingData.LiveModeType.Mode2D => MusicCategory.mv_2d, 
					LiveSettingData.LiveModeType.Low => MusicCategory.image, 
					_ => MusicCategory.original, 
				};
			}
			return MusicCategory.image;
		}

		public static global::UnityEngine.Vector2 EarlyVec2Lerp(global::UnityEngine.Vector2 a, global::UnityEngine.Vector2 b, float t)
		{
			global::UnityEngine.Vector2 result = default;
			float x = a.x;
			float num = b.x - a.x;
			float num2 = 0f;
			uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			result.x = x + num * ((t == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 & num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(t > num2)) ? num2 : t))))));
			float y = a.y;
			float num5 = b.y - a.y;
			float num6 = 0f;
			uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
			uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
			result.y = y + num5 * ((t == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(t > num6)) ? num6 : t))))));
			return result;
		}

		public static float CalcNoteShowRate(float settingsNoteShowRate)
		{
			global::UnityEngine.Vector2 vector = CalcNoteShowRatePosition(settingsNoteShowRate);
			global::UnityEngine.Vector3 vector2 = global::Sekai.Core.CameraUtility.GetFrontCamera().WorldToScreenPoint(new global::UnityEngine.Vector3
			{
				x = vector.x,
				y = vector.y
			});
			int height = global::UnityEngine.Screen.height;
			return vector2.y / (float)height;
		}

		public static float CalcNoteShowRate(global::UnityEngine.Vector2 position)
		{
			global::UnityEngine.Vector3 vector = global::Sekai.Core.CameraUtility.GetFrontCamera().WorldToScreenPoint(new global::UnityEngine.Vector3
			{
				x = position.x,
				y = position.y
			});
			int height = global::UnityEngine.Screen.height;
			return vector.y / (float)height;
		}

		public static global::UnityEngine.Vector2 CalcNoteShowRatePosition(float settingsNoteShowRate)
		{
			float noteViewProgressStartValue = NoteViewProgressStartValue;
			global::UnityEngine.Vector2 result = default;
			float num2 = 0f;
			float num3 = noteViewProgressStartValue;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			float num8 = 0f;
			float num9 = noteViewProgressStartValue;
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
			uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			float num13 = 1f - settingsNoteShowRate;
			float num14 = 0f;
			float num15 = num13;
			uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
			uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
			float num19 = 0f;
			float num20 = noteViewProgressStartValue;
			uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
			uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
			float num25 = 0f;
			float num26 = noteViewProgressStartValue;
			uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
			uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
			float num30 = 1f - settingsNoteShowRate;
			float num31 = 0f;
			float num32 = num30;
			uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
			uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
			return result;
		}

		public static global::UnityEngine.Vector2 CalcNoteShowRatePosition(float settingsNoteShowRate, global::UnityEngine.Vector2 spawnPosition, global::UnityEngine.Vector2 judgmentPosition)
		{
			float noteViewProgressStartValue = NoteViewProgressStartValue;
			global::UnityEngine.Vector2 result = default;
			float x = spawnPosition.x;
			float num = judgmentPosition.x - spawnPosition.x;
			float num2 = 0f;
			float num3 = noteViewProgressStartValue;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			float num6 = x + num * ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3))))));
			float x2 = judgmentPosition.x;
			float x3 = spawnPosition.x;
			float num7 = judgmentPosition.x - spawnPosition.x;
			float num8 = 0f;
			float num9 = noteViewProgressStartValue;
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
			uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			float num12 = x2 - (x3 + num7 * ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 > num8)) ? num8 : num9)))))));
			float num13 = 1f - settingsNoteShowRate;
			float num14 = 0f;
			float num15 = num13;
			uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
			uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
			result.x = num6 + num12 * ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 & num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 > num14)) ? num14 : num15))))));
			float y = spawnPosition.y;
			float num18 = judgmentPosition.y - spawnPosition.y;
			float num19 = 0f;
			float num20 = noteViewProgressStartValue;
			uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
			uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
			float num23 = y + num18 * ((num20 == num19) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 & num22)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : ((!(num20 > num19)) ? num19 : num20))))));
			float y2 = judgmentPosition.y;
			float y3 = spawnPosition.y;
			float num24 = judgmentPosition.y - spawnPosition.y;
			float num25 = 0f;
			float num26 = noteViewProgressStartValue;
			uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
			uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
			float num29 = y2 - (y3 + num24 * ((num26 == num25) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 & num28)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : ((!(num26 > num25)) ? num25 : num26)))))));
			float num30 = 1f - settingsNoteShowRate;
			float num31 = 0f;
			float num32 = num30;
			uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
			uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
			result.y = num23 + num29 * ((num32 == num31) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 & num34)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : ((!(num32 > num31)) ? num31 : num32))))));
			return result;
		}

		public static int CalcNoteSortingOrder(float progress)
		{
			int num = baseOrderInLayer;
			int num2 = progressOrderInLayer;
			int result;
			if ((float)num2 * progress + (float)num == float.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				float num3 = (float)num2 * progress + (float)num;
				result = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			return result;
		}

		private static float SafeCalcDisplayTime(float useTime, float eventSpeedRatio, float noteSpeedRatio)
		{
			float num = eventSpeedRatio * noteSpeedRatio;
			float num2 = 100f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			return useTime / ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 < num2)) ? num2 : num3))))));
		}

		private static int CalculateMaxSimultaneousNotes(global::System.Collections.Generic.List<(float, float)> noteTypeDisplayTimes)
		{
			if (noteTypeDisplayTimes.Count >= 1)
			{
				int num = 0;
				int num2 = 0;
				int num4;
				while (true)
				{
					(float, float) tuple = noteTypeDisplayTimes[num];
					int count = noteTypeDisplayTimes.Count;
					if (count >= 1)
					{
						int num3 = 0;
						num4 = 0;
						while (true)
						{
							(float, float) tuple2 = noteTypeDisplayTimes[num3];
							if ((tuple.Item1 >= tuple2.Item1 && tuple.Item1 <= tuple2.Item2) || ((!(!(tuple.Item1 <= tuple2.Item2) | (tuple.Item2 >= tuple2.Item1 && (tuple.Item2 <= tuple2.Item2 || tuple2.Item1 >= tuple.Item1)))) ? (((tuple2.Item2 <= tuple.Item2) ? 1 : 0) & 1) : (((tuple.Item2 >= tuple2.Item1 && (tuple.Item2 <= tuple2.Item2 || tuple2.Item1 >= tuple.Item1)) ? 1 : 0) & 1)) == 1)
							{
								num4++;
							}
							count = noteTypeDisplayTimes.Count;
							if (num3 + 1 >= count)
							{
								break;
							}
							num3++;
						}
					}
					else
					{
						num4 = 0;
					}
					if (num + 1 >= count)
					{
						break;
					}
					int num5 = num + 1;
					num2 = ((num4 <= num2) ? num2 : num4);
					num = num5;
				}
				return (num4 <= num2) ? num2 : num4;
			}
			return 0;
		}

		private static bool IsOverlapping((float, float) note1, (float, float) note2)
		{
			if (note1.Item1 >= note2.Item1 && note1.Item1 <= note2.Item2)
			{
				return true;
			}
			return (((!(!(note1.Item1 <= note2.Item2) | (note1.Item2 >= note2.Item1 && (note1.Item2 <= note2.Item2 || note2.Item1 >= note1.Item1)))) ? (((note2.Item2 <= note1.Item2) ? 1 : 0) & 1) : (((note1.Item2 >= note2.Item1 && (note1.Item2 <= note2.Item2 || note2.Item1 >= note1.Item1)) ? 1 : 0) & 1)) & 0xFF) != 0;
		}

		public static float CalcLaneTransformX(int lane)
		{
			return (float)lane * 0.84f + -4.62f;
		}

		public static float CalcLaneTransformX(float lane)
		{
			return lane * 0.84f + -4.62f;
		}

		public static global::UnityEngine.Vector2 CalcSpriteRendererSize(float size)
		{
			return new global::UnityEngine.Vector2
			{
				x = size * 1.217778f + 2.06f,
				y = 1.722222f
			};
		}
	}
}
