using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CP;
using Cysharp.Threading.Tasks;
using ReSekai.Decompiler;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.LotteryGame;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

namespace Sekai.CustomProfile
{
	public static class CustomProfileUtility
	{
		public enum SortType
		{
			Get,
			Rarity
		}

		private const string VIEW_PREFAB_PATH_BASE = "CustomProfile/ContentView/";

		private const int WAIT_FRAME_PER_INSTANTIATE_COUNT = 3;

		public const int MAX_GROUP_COUNT = 10;

		public const int MAX_CARD_COUNT = global::Sekai.CPEditor.CPStore.MaxCardCount;

		public const float BASE_ATLAS_SIZE = 3000f;

		public static readonly global::UnityEngine.Vector2Int DYNAMIC_ATLAS_TEXTURE_SIZE;

		public static readonly float DYNAMIC_ATLAS_CAMERA_SIZE;

		public const int MAX_CONTROL_SAMPLING_COUNT = 4;

		public static float CanSnapDeltaRotationDeg { get; private set; }

		public static float RotationPerSnapDeg { get; private set; }

		public static float UnsnappedRotationThresHoldDeg { get; private set; }

		public static float CanSnapDeltaMoveValue { get; private set; }

		public static float UnsnappedMoveThreshold { get; private set; }

		public static float DeltaMoveValuePerSnap { get; private set; }

		public static float MinContentSize { get; private set; }

		public static float MaxContentScale { get; private set; }

		public static float ScaleBaseSize { get; private set; }

		public static float DragModeLongPressTimeSec { get; private set; }

		public static float MinTextFontSize { get; private set; }

		public static float MaxTextFontSize { get; private set; }

		public static float TextLineSpacingFactor { get; private set; }

		public static global::Sekai.UIPartsToggleBase.State SnapToggleState
		{
			get
			{
				global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
				if (applicationLocalSettings != null)
				{
					return (!applicationLocalSettings.CustomProfileSnapOn) ? global::Sekai.UIPartsToggleBase.State.Off : global::Sekai.UIPartsToggleBase.State.On;
				}
				return global::Sekai.UIPartsToggleBase.State.On;
			}
			set
			{
				global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
				applicationLocalSettings.CustomProfileSnapOn = value == global::Sekai.UIPartsToggleBase.State.On;
				global::Sekai.ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
			}
		}

		public static float ThumbnailQuarity => 0.65f;

		private static int masterMaxPlaceContentCount;

		/// <summary>The master config value unless the start panel sets another (CPLimits).</summary>
		public static int MaxPlaceContentCount => global::Sekai.CPEditor.CPLimits.Elements(masterMaxPlaceContentCount);

		public static string CacheDirectoryPath => global::UnityEngine.Application.temporaryCachePath + "/custom_profile";

		public static int SettingProfileId
		{
			get
			{
				if (((int?)global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.customProfileId).HasValue)
				{
					global::Sekai.UserGamedata userGamedata = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata;
					if (userGamedata == null)
					{
						throw new global::System.NullReferenceException();
					}
					return userGamedata.customProfileId.Value;
				}
				return 0;
			}
		}

		public static bool IsSetToCustomProfile => SettingProfileId != 0;

		public static MasterTextColor DefaultTextColorData => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileTextColors.First().Value;

		static CustomProfileUtility()
		{
			global::UnityEngine.Vector2Int one = global::UnityEngine.Vector2Int.one;
			DYNAMIC_ATLAS_TEXTURE_SIZE = new global::UnityEngine.Vector2Int(one.x * 3000, one.y * 3000);
			DYNAMIC_ATLAS_CAMERA_SIZE = 8.165323f;
			RefreshParams();
		}

		public static bool UseCustomProfile(global::Sekai.GetUserProfileResponse response)
		{
			UserCustomProfileCard[] userCustomProfileCards = response.userCustomProfileCards;
			if (userCustomProfileCards != null)
			{
				return userCustomProfileCards.Length != 0;
			}
			return false;
		}

		public static bool UseCustomProfile(global::Sekai.GetAnotherProfileResponse response)
		{
			UserCustomProfileCard[] userCustomProfileCards = response.userCustomProfileCards;
			if (userCustomProfileCards != null)
			{
				return userCustomProfileCards.Length != 0;
			}
			return false;
		}

		public static void RefreshParams()
		{
			float masterConfigToFloat = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_can_snap_delta_rotation_deg", 1f);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			CanSnapDeltaRotationDeg = masterConfigToFloat;
			RotationPerSnapDeg = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_rotation_per_snap_deg", 45f);
			UnsnappedRotationThresHoldDeg = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_unsnapped_rotation_threshold_deg", 15f);
			CanSnapDeltaMoveValue = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_can_snap_delta_move_value", 5f);
			UnsnappedMoveThreshold = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_unsnapped_move_threshold", 50f);
			DeltaMoveValuePerSnap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_delta_move_value_per_snap", 25f);
			MinContentSize = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_min_content_size", 128f);
			MaxContentScale = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_max_content_scale", 2f);
			ScaleBaseSize = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_scale_base_size", 256f);
			MinTextFontSize = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_min_text_size", 24f);
			MaxTextFontSize = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_max_text_size", 96f);
			DragModeLongPressTimeSec = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_drag_mode_long_press_time_sec", 0.2f);
			masterMaxPlaceContentCount = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("custom_profile_max_place_content_count", 100);
			TextLineSpacingFactor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("custom_profile_text_line_spacing_factor", 1.325f);
		}

		public static global::UnityEngine.Vector3 CalcDeltaScaleValueFrom(global::UnityEngine.Vector2 currentVector, global::UnityEngine.Vector2 prevVector)
		{
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			float dpi = global::UnityEngine.Screen.dpi;
			return new global::UnityEngine.Vector3
			{
				x = ((float)global::System.Math.Sqrt(currentVector.x * currentVector.x + currentVector.y * currentVector.y) - (float)global::System.Math.Sqrt(prevVector.x * prevVector.x + prevVector.y * prevVector.y)) * x / dpi,
				y = ((float)global::System.Math.Sqrt(currentVector.x * currentVector.x + currentVector.y * currentVector.y) - (float)global::System.Math.Sqrt(prevVector.x * prevVector.x + prevVector.y * prevVector.y)) * y / dpi,
				z = ((float)global::System.Math.Sqrt(currentVector.x * currentVector.x + currentVector.y * currentVector.y) - (float)global::System.Math.Sqrt(prevVector.x * prevVector.x + prevVector.y * prevVector.y)) * z / dpi
			};
		}

		public static global::UnityEngine.Vector3 CalcDeltaConvertibleScaleValueFrom(global::UnityEngine.Vector2 currentVector, global::UnityEngine.Vector2 prevVector)
		{
			float num2;
			float num3;
			if ((float)global::System.Math.Sqrt((currentVector.x - prevVector.x) * (currentVector.x - prevVector.x) + (currentVector.y - prevVector.y) * (currentVector.y - prevVector.y)) > 1E-05f)
			{
				float num = (currentVector.x - prevVector.x) / (float)global::System.Math.Sqrt((currentVector.x - prevVector.x) * (currentVector.x - prevVector.x) + (currentVector.y - prevVector.y) * (currentVector.y - prevVector.y));
				num2 = (currentVector.y - prevVector.y) / (float)global::System.Math.Sqrt((currentVector.x - prevVector.x) * (currentVector.x - prevVector.x) + (currentVector.y - prevVector.y) * (currentVector.y - prevVector.y));
				num3 = num;
			}
			else
			{
				num3 = global::UnityEngine.Vector2.zero.x;
				num2 = global::UnityEngine.Vector2.zero.y;
			}
			float dpi = global::UnityEngine.Screen.dpi;
			return new global::UnityEngine.Vector3
			{
				x = global::System.Math.Abs((float)global::System.Math.Sqrt(currentVector.x * currentVector.x + currentVector.y * currentVector.y) - (float)global::System.Math.Sqrt(prevVector.x * prevVector.x + prevVector.y * prevVector.y)) * num3 / dpi * 1.5f,
				y = global::System.Math.Abs((float)global::System.Math.Sqrt(currentVector.x * currentVector.x + currentVector.y * currentVector.y) - (float)global::System.Math.Sqrt(prevVector.x * prevVector.x + prevVector.y * prevVector.y)) * num2 / dpi * 1.5f
			};
		}

		public static float CalcDeltaRotationValueFrom(global::UnityEngine.Vector2 currentVector, global::UnityEngine.Vector2 prevVector)
		{
			float x = global::UnityEngine.Vector2.right.x;
			float y = global::UnityEngine.Vector2.right.y;
			float num;
			if ((float)global::System.Math.Sqrt((currentVector.x * currentVector.x + currentVector.y * currentVector.y) * (x * x + y * y)) < 1E-15f)
			{
				num = 0f;
			}
			else
			{
				float num7;
				if (!((currentVector.x * x + currentVector.y * y) / (float)global::System.Math.Sqrt((currentVector.x * currentVector.x + currentVector.y * currentVector.y) * (x * x + y * y)) < -1f))
				{
					float num2 = (currentVector.x * x + currentVector.y * y) / (float)global::System.Math.Sqrt((currentVector.x * currentVector.x + currentVector.y * currentVector.y) * (x * x + y * y));
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = -1f;
				}
				num = (float)global::ReSekai.Decompiler.NativeImports.acos(num7) * 57.29578f;
			}
			float x2 = global::UnityEngine.Vector2.right.x;
			float y2 = global::UnityEngine.Vector2.right.y;
			float num8;
			if ((float)global::System.Math.Sqrt((prevVector.x * prevVector.x + prevVector.y * prevVector.y) * (x2 * x2 + y2 * y2)) < 1E-15f)
			{
				num8 = 0f;
			}
			else
			{
				float num14;
				if (!((prevVector.x * x2 + prevVector.y * y2) / (float)global::System.Math.Sqrt((prevVector.x * prevVector.x + prevVector.y * prevVector.y) * (x2 * x2 + y2 * y2)) < -1f))
				{
					float num9 = (prevVector.x * x2 + prevVector.y * y2) / (float)global::System.Math.Sqrt((prevVector.x * prevVector.x + prevVector.y * prevVector.y) * (x2 * x2 + y2 * y2));
					float num10 = 1f;
					float num11 = num9;
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
				}
				else
				{
					num14 = -1f;
				}
				num8 = (float)global::ReSekai.Decompiler.NativeImports.acos(num14) * 57.29578f;
			}
			float num20;
			if (!(((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num) + (float)global::System.Math.Floor((((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num)) / 360f) * -360f < 0f))
			{
				float num15 = ((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num) + (float)global::System.Math.Floor((((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num)) / 360f) * -360f;
				float num16 = 360f;
				float num17 = num15;
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
			}
			else
			{
				num20 = 0f;
			}
			float result;
			if (num20 > 180f)
			{
				float num26;
				if (!(((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num) + (float)global::System.Math.Floor((((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num)) / 360f) * -360f < 0f))
				{
					float num21 = ((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num) + (float)global::System.Math.Floor((((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num)) / 360f) * -360f;
					float num22 = 360f;
					float num23 = num21;
					uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
					uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
					num26 = ((num23 == num22) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | num25)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : ((!(num23 < num22)) ? num22 : num23))))));
				}
				else
				{
					num26 = 0f;
				}
				result = num26 + -360f;
			}
			else if (!(((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num) + (float)global::System.Math.Floor((((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num)) / 360f) * -360f < 0f))
			{
				float num27 = ((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num) + (float)global::System.Math.Floor((((!(prevVector.x * y2 - prevVector.y * x2 >= 0f)) ? (-num8) : num8) - ((!(currentVector.x * y - currentVector.y * x >= 0f)) ? (-num) : num)) / 360f) * -360f;
				float num28 = 360f;
				float num29 = num27;
				uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
				uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
				result = ((num29 == num28) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | num31)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : ((!(num29 < num28)) ? num28 : num29))))));
			}
			else
			{
				result = 0f;
			}
			return result;
		}

		public static global::UnityEngine.Vector3 ClampScale(ProfileContentViewBase content, global::UnityEngine.Vector3 scale)
		{
			global::UnityEngine.Vector3 ignoreInverseScale = content.IgnoreInverseScale;
			global::UnityEngine.Rect rect = content.RectTransform.rect;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			float num = MinContentSize;
			float num2 = MinContentSize;
			float z2;
			float y2;
			float num5;
			if (scale.y + ignoreInverseScale.y < ((!(num / rect.width > num2 / rect.height)) ? (num2 / rect.height) : (num / rect.width)))
			{
				float x = global::UnityEngine.Vector3.one.x;
				float y = global::UnityEngine.Vector3.one.y;
				float z = global::UnityEngine.Vector3.one.z;
				float num3 = ((!(num / rect.width > num2 / rect.height)) ? (num2 / rect.height) : (num / rect.width)) * x;
				float num4 = ((!(num / rect.width > num2 / rect.height)) ? (num2 / rect.height) : (num / rect.width)) * y;
				z2 = ((!(num / rect.width > num2 / rect.height)) ? (num2 / rect.height) : (num / rect.width)) * z;
				y2 = num4;
				num5 = num3;
			}
			else
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				float num6 = MaxContentScale;
				if (scale.y + ignoreInverseScale.y > num6)
				{
					float x2 = global::UnityEngine.Vector3.one.x;
					float y3 = global::UnityEngine.Vector3.one.y;
					float z3 = global::UnityEngine.Vector3.one.z;
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
					float num7 = MaxContentScale;
					num5 = x2 * num7;
					y2 = y3 * num7;
					z2 = z3 * num7;
				}
				else
				{
					float num8 = scale.x + ignoreInverseScale.x;
					float num9 = scale.y + ignoreInverseScale.y;
					z2 = scale.z + ignoreInverseScale.z;
					y2 = num9;
					num5 = num8;
				}
			}
			bool isInversed = content.IsInversed;
			return new global::UnityEngine.Vector3
			{
				x = ((!isInversed) ? num5 : (-num5)),
				y = y2,
				z = z2
			};
		}

		public static global::UnityEngine.Vector3 ClampShapeScale(ProfileContentViewBase content, global::UnityEngine.Vector3 scale)
		{
			global::UnityEngine.Vector3 ignoreInverseScale = content.IgnoreInverseScale;
			global::UnityEngine.Rect rect = content.RectTransform.rect;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			float num = MinContentSize;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			float num2 = MinContentSize;
			bool isInversed = content.IsInversed;
			return new global::UnityEngine.Vector3
			{
				x = (isInversed ? (-((!(scale.x + ignoreInverseScale.x < num2 / rect.width)) ? (scale.x + ignoreInverseScale.x) : (num2 / rect.width))) : ((!(scale.x + ignoreInverseScale.x < num2 / rect.width)) ? (scale.x + ignoreInverseScale.x) : (num2 / rect.width))),
				y = ((!(scale.y + ignoreInverseScale.y < num / rect.height)) ? (scale.y + ignoreInverseScale.y) : (num / rect.height)),
				z = scale.z + ignoreInverseScale.z
			};
		}

		public static global::Sekai.GetUserProfileResponse GetClientUserProfileData()
		{
			global::Sekai.GetUserProfileResponse getUserProfileResponse = new global::Sekai.GetUserProfileResponse();
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information != null)
			{
				global::Sekai.UserData userData = new global::Sekai.UserData();
				userData.userGamedata = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata;
				getUserProfileResponse.user = userData;
				getUserProfileResponse.userProfile = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Profile;
				getUserProfileResponse.userCards = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CardList.userCards;
				getUserProfileResponse.userDecks = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.DeckList.userDecks;
				getUserProfileResponse.userMusics = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicList.userMusics;
				getUserProfileResponse.userMusicResults = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicList.userMusicResults;
				getUserProfileResponse.userCharacters = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.characters;
				getUserProfileResponse.userChallengeLiveSoloResults = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetChallengeLiveSoloResults();
				getUserProfileResponse.userChallengeLiveSoloStages = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userChallengeLiveSoloStages;
				getUserProfileResponse.userAreaItems = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.AreaList.userAreas.SelectMany((global::Sekai.UserArea x) => x.areaItems).ToArray();
				getUserProfileResponse.userHonors = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userHonors.Values.ToArray();
				getUserProfileResponse.userProfileHonors = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userProfileHonors.ToArray();
				global::Sekai.UserProfileHonor[] userProfileHonors = getUserProfileResponse.userProfileHonors;
				int num = 0;
				long num2 = 0L;
				while (num < userProfileHonors.Length)
				{
					global::Sekai.UserProfileHonor userProfileHonor = userProfileHonors[(nint)num2];
					switch (userProfileHonor.Type)
					{
					case global::Sekai.HonorType.normal:
						userProfileHonor.honorLevel = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userHonors[userProfileHonor.honorId].level;
						break;
					case global::Sekai.HonorType.bonds:
						userProfileHonor.honorLevel = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userBondsHonors[userProfileHonor.honorId].level;
						break;
					}
					userProfileHonors = getUserProfileResponse.userProfileHonors;
					num++;
					num2++;
				}
				getUserProfileResponse.userBondsHonors = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userBondsHonors.Values.ToArray();
				getUserProfileResponse.userCustomProfileCards = null;
				getUserProfileResponse.userStoryFavorites = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userStoryFavorites;
			}
			return getUserProfileResponse;
		}

		public static bool TryTakeOutDeckDataFrom(global::Sekai.GetUserProfileResponse response, out global::Sekai.UserDeck result)
		{
			result = null;
			if (response.userDecks != null)
			{
				if (response.user.userGamedata.userId == global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.userId)
				{
					int currentDeckId = response.user.userGamedata.deck;
					result = response.userDecks.FirstOrDefault((global::Sekai.UserDeck x) => x.deckId == currentDeckId);
					if (result == null)
					{
						global::CP.LogUtility.LogError($"DeckID = {currentDeckId}に設定されている情報が存在しません");
						global::Sekai.UserDeck[] userDecks = response.userDecks;
						if (userDecks.Length == 0)
						{
							return result != null;
						}
						result = userDecks[0];
						global::CP.LogUtility.LogError($"DeckID = {response.userDecks[0].deckId}に設定されている情報を設定します");
						return result != null;
					}
					return result != null;
				}
				global::Sekai.UserDeck[] userDecks2 = response.userDecks;
				if (userDecks2.Length == 0)
				{
					return result != null;
				}
				result = userDecks2[0];
				return result != null;
			}
			return false;
		}

		public static CustomProfileSelectorSubWindowBase CreateSelectorSubWindow(ContentCategoryType type, global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.ResourceType, global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource>> userResourcesTable, ProfileCardView profileCardView)
		{
			CustomProfileSelectorSubWindowBase customProfileSelectorSubWindowBase = (((uint)(type + -1) <= 9u) ? ((type + -1) switch
			{
				ContentCategoryType.Honor => (CustomProfileSelectorSubWindowBase)null, 
				ContentCategoryType.Other => global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<CustomProfileSelectIconSubWindow>(null, null, allowCloseExternal: true, global::Sekai.DialogType.CustomProfileSelectIconSubWindow), 
				ContentCategoryType.Stamp => global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<CustomProfileSelectOthersSubWindow>(null, null, allowCloseExternal: true, global::Sekai.DialogType.CustomProfileSelectOthersSubWindow), 
				ContentCategoryType.Collection => global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<CustomProfileSelectStampSubWindow>(null, null, allowCloseExternal: true, global::Sekai.DialogType.CustomProfileSelectStampSubWindow), 
				ContentCategoryType.Shape => global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<CustomProfileSelectCollectionSubWindow>(null, null, allowCloseExternal: true, global::Sekai.DialogType.CustomProfileSelectCollectionSubWindow), 
				ContentCategoryType.Text => global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<CustomProfileSelectShapeSubWindow>(null, null, allowCloseExternal: true, global::Sekai.DialogType.CustomProfileSelectShapeSubWindow), 
				ContentCategoryType.Member => global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<CustomProfileSelectHonorSubWindow>(null, null, allowCloseExternal: true, global::Sekai.DialogType.CustomProfileSelectHonorSubWindow), 
				ContentCategoryType.Background => global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<CustomProfileSelectMemberSubWindow>(null, null, allowCloseExternal: true, global::Sekai.DialogType.CustomProfileSelectMemberSubWindow), 
				ContentCategoryType.General => global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<CustomProfileSelectBackgroundSubWindow>(null, null, allowCloseExternal: true, global::Sekai.DialogType.CustomProfileSelectBackgroundSubWindow), 
				_ => global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<CustomProfileSelectGeneralSubWindow>(null, null, allowCloseExternal: true, global::Sekai.DialogType.CustomProfileSelectGeneralSubWindow), 
			}) : null);
			if (customProfileSelectorSubWindowBase == null)
			{
				global::CP.LogUtility.LogError($"{type}に対応するサブウィンドウが登録されていません");
				customProfileSelectorSubWindowBase = null;
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> list = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase>(profileCardView.ContentCount);
				if (profileCardView.ContentCount >= 1)
				{
					int num = 0;
					while (true)
					{
						list.Add(profileCardView.GetContentOf(num));
						if (num + 1 >= profileCardView.ContentCount)
						{
							break;
						}
						num++;
					}
					customProfileSelectorSubWindowBase.Setup(new CustomProfileSubWindowData(userResourcesTable, list));
				}
				else
				{
					customProfileSelectorSubWindowBase.Setup(new CustomProfileSubWindowData(userResourcesTable, list));
				}
			}
			return customProfileSelectorSubWindowBase;
		}

		public static ProfileCardData GetCardData(int profileId, int cardId)
		{
			UserCustomProfileCard userCustomProfileCard = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomProfileCards.Find((UserCustomProfileCard x) => x.customProfileId == profileId && x.customProfileCardId == cardId);
			if (userCustomProfileCard != null)
			{
				return userCustomProfileCard.customProfileCard;
			}
			return new ProfileCardData();
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> GetCardOrdersFrom(int profileId)
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCard> list = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomProfileCards.FindAll((UserCustomProfileCard x) => x.customProfileId == profileId);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> list2 = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder>(list.Count);
			if (list.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					list2.Add(new UserCustomProfileCardOrder(profileId, list[num].customProfileCardId, list[num].seq));
					if (num + 1 >= list.Count)
					{
						break;
					}
					num++;
				}
			}
			list2.Sort((UserCustomProfileCardOrder a, UserCustomProfileCardOrder b) => a.seq - b.seq);
			return list2;
		}

		public static ProfileCardGroup GetCardGroupData(int profileId)
		{
			UserCustomProfile userCustomProfile = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomProfiles.Find((UserCustomProfile x) => x.customProfileId == profileId);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCard> list = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomProfileCards.FindAll((UserCustomProfileCard x) => x.customProfileId == profileId);
			list.Sort((UserCustomProfileCard a, UserCustomProfileCard b) => a.seq - b.seq);
			global::System.Collections.Generic.List<(int, string, global::Sekai.CustomProfile.ProfileCardData)> list2 = new global::System.Collections.Generic.List<(int, string, global::Sekai.CustomProfile.ProfileCardData)>(list.Count);
			if (list.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					UserCustomProfileCard userCustomProfileCard = list[num];
					int customProfileCardId = userCustomProfileCard.customProfileCardId;
					string thumbnailPath = userCustomProfileCard.thumbnailPath;
					ProfileCardData customProfileCard = userCustomProfileCard.customProfileCard;
					(int, string, ProfileCardData) tuple = default;
					list2.Add((customProfileCardId, thumbnailPath, customProfileCard));
					if (num + 1 >= list.Count)
					{
						break;
					}
					num++;
				}
			}
			return new ProfileCardGroup(userCustomProfile?.name, list2);
		}

		public static ProfileCardGroup GetCardGroupData(string profileName, UserCustomProfileCard[] targetProfileCards)
		{
			if (targetProfileCards.Length != 0)
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCard> list = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCard>(targetProfileCards);
				list.Sort((UserCustomProfileCard a, UserCustomProfileCard b) => a.seq - b.seq);
				global::System.Collections.Generic.List<(int, string, global::Sekai.CustomProfile.ProfileCardData)> list2 = new global::System.Collections.Generic.List<(int, string, global::Sekai.CustomProfile.ProfileCardData)>(list.Count);
				if (list.Count >= 1)
				{
					int num = 0;
					while (true)
					{
						UserCustomProfileCard userCustomProfileCard = list[num];
						int customProfileCardId = userCustomProfileCard.customProfileCardId;
						string thumbnailPath = userCustomProfileCard.thumbnailPath;
						ProfileCardData customProfileCard = userCustomProfileCard.customProfileCard;
						(int, string, ProfileCardData) tuple = default;
						list2.Add((customProfileCardId, thumbnailPath, customProfileCard));
						if (num + 1 >= list.Count)
						{
							break;
						}
						num++;
					}
					return new ProfileCardGroup(profileName, list2);
				}
				return new ProfileCardGroup(profileName, list2);
			}
			return null;
		}

		public static bool ExistProfileOf(int profileId)
		{
			return (uint)global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomProfiles.FindIndex((UserCustomProfile x) => x.customProfileId == profileId) >> 31 == 0;
		}

		public static string GetProfileName(int profileId)
		{
			UserCustomProfile userCustomProfile = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomProfiles.Find((UserCustomProfile x) => x.customProfileId == profileId);
			if (userCustomProfile != null)
			{
				return userCustomProfile.name;
			}
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder(global::Sekai.WordingManager.Get("WORD_DEFAULT_PROFILE_NAME"));
			global::System.Text.StringBuilder stringBuilder2 = stringBuilder.AppendFormat("{0:00}", profileId);
			return stringBuilder.ToString();
		}

		public static void ApplyBuildConentInCardView(ref ProfileCardView view, global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase content, global::Sekai.CustomProfile.ObjectData data)> buildData)
		{
			if (buildData.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				view.AddContent(buildData[num].content);
				buildData[num].content.RectTransform.SetParent(view.RectTransform, worldPositionStays: false);
				buildData[num].content.RectTransform.localPosition = buildData[num].data.position.ToVector3();
				buildData[num].content.RectTransform.localScale = buildData[num].data.scale.ToVector3();
				buildData[num].content.RectTransform.rotation = buildData[num].data.rotation.ToQuaternion();
				(ProfileContentViewBase, ObjectData) tuple = buildData[num];
				bool visible = buildData[num].data.visible;
				tuple.Item1.Visible = visible;
				(ProfileContentViewBase, ObjectData) tuple2 = buildData[num];
				bool isLock = buildData[num].data.isLock;
				tuple2.Item1.Lock = isLock;
				(ProfileContentViewBase, ObjectData) tuple3 = buildData[num];
				global::UnityEngine.Vector3 localPosition = buildData[num].content.RectTransform.localPosition;
				((IContentAccesable)tuple3.Item1).CachedLocalPosition = new global::UnityEngine.Vector2
				{
					x = localPosition.x,
					y = localPosition.y
				};
				global::UnityEngine.Vector3 localScale = buildData[num].content.RectTransform.localScale;
				((IContentAccesable)tuple3.Item1).CachedLocalScale = localScale;
				global::UnityEngine.Quaternion rotation = buildData[num].content.RectTransform.rotation;
				((IContentAccesable)tuple3.Item1).CachedRotation = rotation;
				if (num + 1 >= buildData.Count)
				{
					break;
				}
				num++;
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase content, global::Sekai.CustomProfile.ObjectData data)>> BuildCardObjectsAsync(global::Sekai.GetUserProfileResponse profileData, ProfileCardData profileCardData, global::Sekai.DynamicAtlasStudio atlasStudio, global::System.Action<global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo>> onCreatedDynamicContent, bool ignoreHideContent, global::System.Threading.CancellationTokenSource cancelToken, bool showCreatedDynamicContent = true)
		{
			bool flag = ignoreHideContent;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			return await BuildCardObjectsAsync(profileData, profileCardData, null, null, onCreatedDynamicContent, flag, cancelToken, false);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase content, global::Sekai.CustomProfile.ObjectData data)>> BuildCardObjectsAsync(global::Sekai.GetUserProfileResponse profileData, ProfileCardData profileCardData, global::Sekai.DynamicAtlasStudio atlasStudio, global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo> refereceDynamicContents, global::System.Action<global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo>> onCreatedDynamicContent, bool ignoreHideContent, global::System.Threading.CancellationTokenSource cancelToken, bool showCreatedDynamicContent = true)
		{
			global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase content, global::Sekai.CustomProfile.ObjectData data)> buildContents = new global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)>(profileCardData.ContentCount);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> allGeneralMasterData = GetAllGeneralMasterData();
			global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterResource> generalDataTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterResource>(allGeneralMasterData.Count);
			if (allGeneralMasterData.Count >= 1)
			{
				int num = 0;
				while (!cancelToken.IsCancellationRequested)
				{
					generalDataTable.Add(allGeneralMasterData[num].id, allGeneralMasterData[num]);
					if (num + 1 >= allGeneralMasterData.Count)
					{
						break;
					}
					num++;
				}
			}
			int generalIndex = 0;
			int num2 = 0;
			while (num2 < profileCardData.generals.Count && !cancelToken.IsCancellationRequested)
			{
				if (((ignoreHideContent ? 1 : 0) & ((profileCardData.generals[generalIndex].objectData.visible ? 1 : 0) ^ 0xFF)) == 0)
				{
					if (generalDataTable.TryGetValue(profileCardData.generals[generalIndex].playerInfoResourceId, out var value))
					{
						GenerateGeneralData data = new GenerateGeneralData(value.resourceLoadVal, value.fileName, value.name, value.id);
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
						buildContents.Add((InstantiateGeneralContent(data, profileData), profileCardData.generals[generalIndex].objectData));
					}
					else
					{
						global::CP.LogUtility.LogError($"基本情報が見つからないので、コンテンツの生成ができません[{profileCardData.generals[generalIndex].playerInfoResourceId}]");
					}
					if ((uint)(buildContents.Count * -1431655765 + 715827882) < 1431655765u)
					{
						await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancelToken.Token);
					}
				}
				int num3 = generalIndex;
				generalIndex = num3 + 1;
				num2 = num3 + 1;
			}
			global::Sekai.UserHonor[] userHonors = profileData.userHonors;
			if (userHonors != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.UserHonor> dictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserHonor>(userHonors.Length);
				global::Sekai.GetUserProfileResponse getUserProfileResponse = profileData;
				int num4 = 0;
				long num5 = 0L;
				while (num4 < getUserProfileResponse.userHonors.Length && !cancelToken.IsCancellationRequested)
				{
					global::Sekai.UserHonor userHonor = profileData.userHonors[(nint)num5];
					dictionary.Add(userHonor.honorId, userHonor);
					getUserProfileResponse = profileData;
					num4++;
					num5++;
				}
				ProfileCardData profileCardData2 = profileCardData;
				int num6 = 0;
				while (num6 < profileCardData2.honors.Count && !cancelToken.IsCancellationRequested)
				{
					if (((ignoreHideContent ? 1 : 0) & ((profileCardData.honors[num6].objectData.visible ? 1 : 0) ^ 0xFF)) == 0)
					{
						int id = profileCardData.honors[num6].id;
						int missionProgress = global::Sekai.HonorUtility.TryFindUserHonorMissionProgress(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(id), global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetHonorMissionMap().Values.ToArray());
						global::Sekai.UserHonor userHonor2 = dictionary[id];
						global::System.Collections.Generic.List<global::Sekai.CustomProfile.HonorData> honors = profileCardData.honors;
						int level = userHonor2.level;
						HonorData honorData = honors[num6];
						global::System.Collections.Generic.List<global::Sekai.CustomProfile.HonorData> honors2 = profileCardData.honors;
						bool fullSize = honorData.fullSize;
						HonorData honorData2 = honors2[num6];
						GenerateHonorData data2 = new GenerateHonorData(honorWordId: ((int?)profileCardData.honors[num6].honorWordId).GetValueOrDefault(), id: id, level: level, missionProgress: missionProgress, fullSize: fullSize, honorBackgroundId: ((int?)honorData2.honorBackgroundId).GetValueOrDefault());
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
						buildContents.Add((InstantiateHonorContent(data2), profileCardData.honors[num6].objectData));
					}
					profileCardData2 = profileCardData;
					num6++;
				}
				if ((uint)(buildContents.Count * -1431655765 + 715827882) < 1431655765u)
				{
					await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancelToken.Token);
				}
			}
			if (profileCardData.bondsHonors != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBondsHonor> dictionary2 = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBondsHonor>(profileData.userBondsHonors?.Length ?? 0);
				global::Sekai.GetUserProfileResponse getUserProfileResponse2 = profileData;
				int num7 = 0;
				long num8 = 0L;
				while (num7 < (getUserProfileResponse2.userBondsHonors?.Length ?? 0) && !cancelToken.IsCancellationRequested)
				{
					global::Sekai.UserBondsHonor userBondsHonor = profileData.userBondsHonors[(nint)num8];
					dictionary2.Add(userBondsHonor.bondsHonorId, userBondsHonor);
					getUserProfileResponse2 = profileData;
					num7++;
					num8++;
				}
				ProfileCardData profileCardData3 = profileCardData;
				int num9 = 0;
				while (num9 < profileCardData3.bondsHonors.Count && !cancelToken.IsCancellationRequested)
				{
					if (((ignoreHideContent ? 1 : 0) & ((profileCardData.bondsHonors[num9].objectData.visible ? 1 : 0) ^ 0xFF)) == 0)
					{
						int id2 = profileCardData.bondsHonors[num9].id;
						int missionProgress2 = global::Sekai.HonorUtility.TryFindUserHonorMissionProgress(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(id2), global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetHonorMissionMap().Values.ToArray());
						global::Sekai.UserBondsHonor userBondsHonor2 = dictionary2[id2];
						global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData> bondsHonors = profileCardData.bondsHonors;
						int level2 = userBondsHonor2.level;
						BondsHonorData bondsHonorData = bondsHonors[num9];
						global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData> bondsHonors2 = profileCardData.bondsHonors;
						int wordId = bondsHonorData.wordId;
						BondsHonorData bondsHonorData2 = bondsHonors2[num9];
						global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData> bondsHonors3 = profileCardData.bondsHonors;
						bool fullSize2 = bondsHonorData2.fullSize;
						BondsHonorData bondsHonorData3 = bondsHonors3[num9];
						GenerateHonorData data3 = new GenerateHonorData(useUnitVirtualSinger: profileCardData.bondsHonors[num9].useUnitVirtualSinger, id: id2, level: level2, missionProgress: missionProgress2, wordId: wordId, fullSize: fullSize2, inverse: bondsHonorData3.inverse);
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
						buildContents.Add((InstantiateHonorContent(data3), profileCardData.bondsHonors[num9].objectData));
					}
					profileCardData3 = profileCardData;
					num9++;
				}
				if ((uint)(buildContents.Count * -1431655765 + 715827882) < 1431655765u)
				{
					await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancelToken.Token);
				}
			}
			global::Sekai.UserCard[] userCards = profileData.userCards;
			if (userCards != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCard> userCardsForCustomProfileCardTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCard>(userCards.Length);
				global::Sekai.GetUserProfileResponse getUserProfileResponse3 = profileData;
				int num10 = 4;
				long num11 = 4L;
				while (num10 + -4 < getUserProfileResponse3.userCards.Length && !cancelToken.IsCancellationRequested)
				{
					global::Sekai.UserCard[] userCards2 = profileData.userCards;
					if ((uint)(num10 + -4) >= (uint)userCards2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (!userCardsForCustomProfileCardTable.ContainsKey(userCards2[(nint)(num11 + -4L)].cardId))
					{
						global::Sekai.UserCard[] userCards3 = profileData.userCards;
						if ((uint)(num10 + -4) >= (uint)userCards3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::Sekai.UserCard userCard = userCards3[(nint)(num11 + -4L)];
						userCardsForCustomProfileCardTable.Add(userCard.cardId, userCard);
					}
					getUserProfileResponse3 = profileData;
					num10++;
					num11++;
				}
				generalIndex = 0;
				int num12 = 0;
				while (num12 < profileCardData.cardMembers.Count && !cancelToken.IsCancellationRequested)
				{
					if (userCardsForCustomProfileCardTable.TryGetValue(profileCardData.cardMembers[generalIndex].id, out var value2))
					{
						if (((ignoreHideContent ? 1 : 0) & ((profileCardData.cardMembers[generalIndex].objectData.visible ? 1 : 0) ^ 0xFF)) == 0)
						{
							CardData cardData = profileCardData.cardMembers[generalIndex];
							global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardData> cardMembers = profileCardData.cardMembers;
							int type = cardData.type;
							CardData cardData2 = cardMembers[generalIndex];
							global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardData> cardMembers2 = profileCardData.cardMembers;
							bool useAfterSpecialTraining = cardData2.useAfterSpecialTraining;
							GenerateCardMemberData data4 = new GenerateCardMemberData(showDetail: cardMembers2[generalIndex].showMasterRank, userCard: value2, type: (CardMemberType)type, useAfterSpecialTraining: useAfterSpecialTraining);
							global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
							buildContents.Add((InstantiateCardMemberContent(data4), profileCardData.cardMembers[generalIndex].objectData));
							if ((uint)(buildContents.Count * -1431655765 + 715827882) < 1431655765u)
							{
								await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancelToken.Token);
							}
						}
					}
					else
					{
						global::CP.LogUtility.LogError($"カード情報が見つからないので、コンテンツの生成ができません[{profileCardData.cardMembers[generalIndex].id}]");
					}
					int num13 = generalIndex;
					generalIndex = num13 + 1;
					num12 = num13 + 1;
				}
			}
			ProfileCardData profileCardData4 = profileCardData;
			if (profileCardData4.stamps != null)
			{
				generalIndex = 0;
				int num14 = 0;
				while (num14 < profileCardData4.stamps.Count)
				{
					bool isCancellationRequested = cancelToken.IsCancellationRequested;
					profileCardData4 = profileCardData;
					if (isCancellationRequested)
					{
						break;
					}
					if (((ignoreHideContent ? 1 : 0) & ((profileCardData4.stamps[generalIndex].objectData.visible ? 1 : 0) ^ 0xFF)) == 0)
					{
						GenerateStampData generateStampData = new GenerateStampData(profileCardData.stamps[generalIndex].id);
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
						buildContents.Add((InstantiateStampContent(generateStampData), profileCardData.stamps[generalIndex].objectData));
						if ((uint)(buildContents.Count * -1431655765 + 715827882) < 1431655765u)
						{
							await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancelToken.Token);
						}
					}
					int num15 = generalIndex;
					profileCardData4 = profileCardData;
					generalIndex = num15 + 1;
					num14 = num15 + 1;
				}
			}
			if (profileCardData4.texts != null)
			{
				generalIndex = 0;
				int num16 = 0;
				while (num16 < profileCardData4.texts.Count)
				{
					bool isCancellationRequested2 = cancelToken.IsCancellationRequested;
					profileCardData4 = profileCardData;
					if (isCancellationRequested2)
					{
						break;
					}
					GenerateTextData data5 = new GenerateTextData(profileCardData4.texts[generalIndex]);
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
					buildContents.Add((InstantiateTextContent(data5), profileCardData.texts[generalIndex].objectData));
					if ((uint)(buildContents.Count * -1431655765 + 715827882) < 1431655765u)
					{
						await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancelToken.Token);
					}
					int num17 = generalIndex;
					profileCardData4 = profileCardData;
					generalIndex = num17 + 1;
					num16 = num17 + 1;
				}
			}
			if (profileCardData4.shapes != null)
			{
				generalIndex = 0;
				int num18 = 0;
				while (num18 < profileCardData4.shapes.Count)
				{
					bool isCancellationRequested3 = cancelToken.IsCancellationRequested;
					profileCardData4 = profileCardData;
					if (isCancellationRequested3)
					{
						break;
					}
					GenerateShapeData data6 = new GenerateShapeData(profileCardData4.shapes[generalIndex]);
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
					// SekaiCP: a card from the other server may hold one this server has not got.
					if (GetShapeMasterData(data6.id) != null) buildContents.Add((InstantiateShapeContent(data6), profileCardData.shapes[generalIndex].objectData));
					if ((uint)(buildContents.Count * -1431655765 + 715827882) < 1431655765u)
					{
						await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancelToken.Token);
					}
					int num19 = generalIndex;
					profileCardData4 = profileCardData;
					generalIndex = num19 + 1;
					num18 = num19 + 1;
				}
			}
			if (profileCardData4.collections != null)
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> allCollectionMasterData = GetAllCollectionMasterData();
				global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterResource> collectionTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterResource>(allCollectionMasterData.Count);
				if (allCollectionMasterData.Count >= 1)
				{
					int num20 = 0;
					while (true)
					{
						collectionTable.Add(allCollectionMasterData[num20].id, allCollectionMasterData[num20]);
						if (num20 + 1 >= allCollectionMasterData.Count)
						{
							break;
						}
						num20++;
					}
				}
				generalIndex = 0;
				int num21 = 0;
				while (num21 < profileCardData.collections.Count && !cancelToken.IsCancellationRequested)
				{
					GenerateCollectionData generateCollectionData = new GenerateCollectionData(profileCardData.collections[generalIndex]);
					// SekaiCP: a card from the other server may hold one this server has not got; the rest of the card still opens.
					if (!collectionTable.TryGetValue(generateCollectionData.id, out MasterResource resource))
					{
						global::CP.LogUtility.LogError($"コレクションが見つからないので、コンテンツの生成ができません[{generateCollectionData.id}]");
						generalIndex++;
						num21 = generalIndex;
						continue;
					}
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
					buildContents.Add((InstantiateCollectionContent(generateCollectionData, resource), profileCardData.collections[generalIndex].objectData));
					if ((uint)(buildContents.Count * -1431655765 + 715827882) < 1431655765u)
					{
						await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancelToken.Token);
					}
					int num22 = generalIndex;
					generalIndex = num22 + 1;
					num21 = num22 + 1;
				}
			}
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			global::Cysharp.Threading.Tasks.UniTask buildImageContentTask = BuildImageContentViewInternal(resources: GetAllGeneralBackgroundMasterData(), list: buildContents, images: profileCardData.generalBackgrounds, type: ContentType.GeneralBackground, ignoreHideContent: ignoreHideContent, cancelToken: cancelToken);
			while (buildImageContentTask.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			buildImageContentTask = BuildImageContentViewInternal(resources: GetAllStoryBackgroundMasterData(), list: buildContents, images: profileCardData.storyBackgrounds, type: ContentType.StoryBackground, ignoreHideContent: ignoreHideContent, cancelToken: cancelToken);
			while (buildImageContentTask.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			buildImageContentTask = BuildImageContentViewInternal(resources: GetAllStandMemberImageData(), list: buildContents, images: profileCardData.standMembers, type: ContentType.StandMember, ignoreHideContent: ignoreHideContent, cancelToken: cancelToken);
			while (buildImageContentTask.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			buildImageContentTask = BuildImageContentViewInternal(resources: GetAllOtherMasterData(), list: buildContents, images: profileCardData.others, type: ContentType.Other, ignoreHideContent: ignoreHideContent, cancelToken: cancelToken);
			while (buildImageContentTask.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)> list = buildContents;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> characterIcons = profileCardData.characterIcons;
			bool flag = ignoreHideContent;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			buildImageContentTask = BuildMemberIconContentViewInternal(list, characterIcons, flag, cancelToken);
			while (buildImageContentTask.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)> list2 = buildContents;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> materials = profileCardData.materials;
			bool flag2 = ignoreHideContent;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			buildImageContentTask = BuildIconItemContentViewInternal(list2, materials, flag2, cancelToken);
			while (buildImageContentTask.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)> list3 = buildContents;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.IconShapeData> userInterfaceIcons = profileCardData.userInterfaceIcons;
			bool flag3 = ignoreHideContent;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			buildImageContentTask = BuildIconOtherContentViewInternal(list3, userInterfaceIcons, flag3, cancelToken);
			while (buildImageContentTask.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			if (refereceDynamicContents == null)
			{
				refereceDynamicContents = new global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo>(0);
			}
			int loadSpineCount = 0;
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => loadSpineCount > 0);
			if (cancelToken.IsCancellationRequested)
			{
				global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)> list4 = buildContents;
				for (int num23 = 0; num23 < list4.Count; num23++)
				{
					UnityEngine.Object.Destroy(list4[num23].Item1.gameObject);
					list4 = buildContents;
				}
				list4.Clear();
			}
			else
			{
				global::CP.SystemUtility.SafeCallback(onCreatedDynamicContent, refereceDynamicContents);
				buildContents.Sort(((ProfileContentViewBase content, ObjectData data) a, (ProfileContentViewBase content, ObjectData data) b) => a.data.layer - b.data.layer);
			}
			return buildContents;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase content, global::Sekai.CustomProfile.ObjectData data)>> BuildCardObjectsAsync(global::Sekai.GetAnotherProfileResponse profileData, ProfileCardData profileCardData, global::Sekai.DynamicAtlasStudio atlasStudio, global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo> refereceDynamicContents, global::System.Action<global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo>> onCreatedDynamicContent, bool ignoreHideContent, global::System.Threading.CancellationTokenSource cancelToken, bool showCreatedDynamicContent = true)
		{
			global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase content, global::Sekai.CustomProfile.ObjectData data)> buildContents = new global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)>(profileCardData.ContentCount);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> allGeneralMasterData = GetAllGeneralMasterData();
			global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterResource> generalDataTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterResource>(allGeneralMasterData.Count);
			if (allGeneralMasterData.Count >= 1)
			{
				int num = 0;
				while (!cancelToken.IsCancellationRequested)
				{
					generalDataTable.Add(allGeneralMasterData[num].id, allGeneralMasterData[num]);
					if (num + 1 >= allGeneralMasterData.Count)
					{
						break;
					}
					num++;
				}
			}
			int generalIndex = 0;
			int num2 = 0;
			while (num2 < profileCardData.generals.Count && !cancelToken.IsCancellationRequested)
			{
				if (((ignoreHideContent ? 1 : 0) & ((profileCardData.generals[generalIndex].objectData.visible ? 1 : 0) ^ 0xFF)) == 0)
				{
					if (generalDataTable.TryGetValue(profileCardData.generals[generalIndex].playerInfoResourceId, out var value))
					{
						GenerateGeneralData data = new GenerateGeneralData(value.resourceLoadVal, value.fileName, value.name, value.id);
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
						buildContents.Add((InstantiateGeneralContent(data, profileData), profileCardData.generals[generalIndex].objectData));
					}
					else
					{
						global::CP.LogUtility.LogError($"基本情報が見つからないので、コンテンツの生成ができません[{profileCardData.generals[generalIndex].playerInfoResourceId}]");
					}
					if ((uint)(buildContents.Count * -1431655765 + 715827882) < 1431655765u)
					{
						await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancelToken.Token);
					}
				}
				int num3 = generalIndex;
				generalIndex = num3 + 1;
				num2 = num3 + 1;
			}
			global::Sekai.GetAnotherProfileResponse getAnotherProfileResponse = profileData;
			if (getAnotherProfileResponse.userProfileHonors != null)
			{
				global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)> buildContents2 = buildContents;
				bool flag = ignoreHideContent;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				await AddUserProfileHonors(buildContents2, getAnotherProfileResponse, profileCardData, flag, cancelToken);
				getAnotherProfileResponse = profileData;
			}
			if (getAnotherProfileResponse.userHonors != null)
			{
				global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)> buildContents3 = buildContents;
				bool flag2 = ignoreHideContent;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				await AddUserProfileHonors(buildContents3, getAnotherProfileResponse, profileCardData, flag2, cancelToken);
			}
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData> bondsHonors = profileCardData.bondsHonors;
			if (bondsHonors != null)
			{
				global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)> buildContents4 = buildContents;
				bool flag3 = ignoreHideContent;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				await AddUserProfileBondsHonors(buildContents4, profileData, bondsHonors, flag3, cancelToken);
			}
			global::Sekai.AnotherUserCard[] userCards = profileData.userCards;
			if (userCards != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.AnotherUserCard> userCardsForCustomProfileCardTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.AnotherUserCard>(userCards.Length);
				global::Sekai.GetAnotherProfileResponse getAnotherProfileResponse2 = profileData;
				int num4 = 4;
				long num5 = 4L;
				while (num4 + -4 < getAnotherProfileResponse2.userCards.Length && !cancelToken.IsCancellationRequested)
				{
					global::Sekai.AnotherUserCard[] userCards2 = profileData.userCards;
					if ((uint)(num4 + -4) >= (uint)userCards2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (!userCardsForCustomProfileCardTable.ContainsKey(userCards2[(nint)(num5 + -4L)].cardId))
					{
						global::Sekai.AnotherUserCard[] userCards3 = profileData.userCards;
						if ((uint)(num4 + -4) >= (uint)userCards3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::Sekai.AnotherUserCard anotherUserCard = userCards3[(nint)(num5 + -4L)];
						userCardsForCustomProfileCardTable.Add(anotherUserCard.cardId, anotherUserCard);
					}
					getAnotherProfileResponse2 = profileData;
					num4++;
					num5++;
				}
				generalIndex = 0;
				int num6 = 0;
				while (num6 < profileCardData.cardMembers.Count && !cancelToken.IsCancellationRequested)
				{
					if (userCardsForCustomProfileCardTable.TryGetValue(profileCardData.cardMembers[generalIndex].id, out var value2))
					{
						if (((ignoreHideContent ? 1 : 0) & ((profileCardData.cardMembers[generalIndex].objectData.visible ? 1 : 0) ^ 0xFF)) == 0)
						{
							global::Sekai.UserCard userCard = new global::Sekai.UserCard(value2);
							CardData cardData = profileCardData.cardMembers[generalIndex];
							global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardData> cardMembers = profileCardData.cardMembers;
							int type = cardData.type;
							CardData cardData2 = cardMembers[generalIndex];
							GenerateCardMemberData data2 = new GenerateCardMemberData(showDetail: profileCardData.cardMembers[generalIndex].showMasterRank, userCard: userCard, type: (CardMemberType)type, useAfterSpecialTraining: cardData2.useAfterSpecialTraining);
							global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
							buildContents.Add((InstantiateCardMemberContent(data2), profileCardData.cardMembers[generalIndex].objectData));
							if ((uint)(buildContents.Count * -1431655765 + 715827882) < 1431655765u)
							{
								await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancelToken.Token);
							}
						}
					}
					else
					{
						global::CP.LogUtility.LogError($"カード情報が見つからないので、コンテンツの生成ができません[{profileCardData.cardMembers[generalIndex].id}]");
					}
					int num7 = generalIndex;
					generalIndex = num7 + 1;
					num6 = num7 + 1;
				}
			}
			ProfileCardData profileCardData2 = profileCardData;
			if (profileCardData2.texts != null)
			{
				generalIndex = 0;
				int num8 = 0;
				while (num8 < profileCardData2.texts.Count)
				{
					bool isCancellationRequested = cancelToken.IsCancellationRequested;
					profileCardData2 = profileCardData;
					if (isCancellationRequested)
					{
						break;
					}
					GenerateTextData data3 = new GenerateTextData(profileCardData2.texts[generalIndex]);
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
					buildContents.Add((InstantiateTextContent(data3), profileCardData.texts[generalIndex].objectData));
					if ((uint)(buildContents.Count * -1431655765 + 715827882) < 1431655765u)
					{
						await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancelToken.Token);
					}
					int num9 = generalIndex;
					profileCardData2 = profileCardData;
					generalIndex = num9 + 1;
					num8 = num9 + 1;
				}
			}
			if (profileCardData2.shapes != null)
			{
				generalIndex = 0;
				int num10 = 0;
				while (num10 < profileCardData2.shapes.Count)
				{
					bool isCancellationRequested2 = cancelToken.IsCancellationRequested;
					profileCardData2 = profileCardData;
					if (isCancellationRequested2)
					{
						break;
					}
					GenerateShapeData data4 = new GenerateShapeData(profileCardData2.shapes[generalIndex]);
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
					// SekaiCP: a card from the other server may hold one this server has not got.
					if (GetShapeMasterData(data4.id) != null) buildContents.Add((InstantiateShapeContent(data4), profileCardData.shapes[generalIndex].objectData));
					if ((uint)(buildContents.Count * -1431655765 + 715827882) < 1431655765u)
					{
						await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancelToken.Token);
					}
					int num11 = generalIndex;
					profileCardData2 = profileCardData;
					generalIndex = num11 + 1;
					num10 = num11 + 1;
				}
			}
			if (profileCardData2.collections != null)
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> allCollectionMasterData = GetAllCollectionMasterData();
				global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterResource> collectionTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterResource>(allCollectionMasterData.Count);
				if (allCollectionMasterData.Count >= 1)
				{
					int num12 = 0;
					while (true)
					{
						collectionTable.Add(allCollectionMasterData[num12].id, allCollectionMasterData[num12]);
						if (num12 + 1 >= allCollectionMasterData.Count)
						{
							break;
						}
						num12++;
					}
				}
				generalIndex = 0;
				int num13 = 0;
				while (num13 < profileCardData.collections.Count && !cancelToken.IsCancellationRequested)
				{
					GenerateCollectionData generateCollectionData = new GenerateCollectionData(profileCardData.collections[generalIndex]);
					// SekaiCP: a card from the other server may hold one this server has not got; the rest of the card still opens.
					if (!collectionTable.TryGetValue(generateCollectionData.id, out MasterResource resource))
					{
						global::CP.LogUtility.LogError($"コレクションが見つからないので、コンテンツの生成ができません[{generateCollectionData.id}]");
						generalIndex++;
						num13 = generalIndex;
						continue;
					}
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
					buildContents.Add((InstantiateCollectionContent(generateCollectionData, resource), profileCardData.collections[generalIndex].objectData));
					if ((uint)(buildContents.Count * -1431655765 + 715827882) < 1431655765u)
					{
						await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancelToken.Token);
					}
					int num14 = generalIndex;
					generalIndex = num14 + 1;
					num13 = num14 + 1;
				}
				profileCardData2 = profileCardData;
			}
			if (profileCardData2.stamps != null)
			{
				generalIndex = 0;
				int num15 = 0;
				while (num15 < profileCardData2.stamps.Count && !cancelToken.IsCancellationRequested)
				{
					if (((ignoreHideContent ? 1 : 0) & ((profileCardData.stamps[generalIndex].objectData.visible ? 1 : 0) ^ 0xFF)) == 0)
					{
						GenerateStampData generateStampData = new GenerateStampData(profileCardData.stamps[generalIndex].id);
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
						buildContents.Add((InstantiateStampContent(generateStampData), profileCardData.stamps[generalIndex].objectData));
						if ((uint)(buildContents.Count * -1431655765 + 715827882) < 1431655765u)
						{
							await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancelToken.Token);
						}
					}
					int num16 = generalIndex;
					profileCardData2 = profileCardData;
					generalIndex = num16 + 1;
					num15 = num16 + 1;
				}
			}
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			global::Cysharp.Threading.Tasks.UniTask buildImageContentTask = BuildImageContentViewInternal(resources: GetAllGeneralBackgroundMasterData(), list: buildContents, images: profileCardData.generalBackgrounds, type: ContentType.GeneralBackground, ignoreHideContent: ignoreHideContent, cancelToken: cancelToken);
			while (buildImageContentTask.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			buildImageContentTask = BuildImageContentViewInternal(resources: GetAllStoryBackgroundMasterData(), list: buildContents, images: profileCardData.storyBackgrounds, type: ContentType.StoryBackground, ignoreHideContent: ignoreHideContent, cancelToken: cancelToken);
			while (buildImageContentTask.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			buildImageContentTask = BuildImageContentViewInternal(resources: GetAllStandMemberImageData(), list: buildContents, images: profileCardData.standMembers, type: ContentType.StandMember, ignoreHideContent: ignoreHideContent, cancelToken: cancelToken);
			while (buildImageContentTask.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			buildImageContentTask = BuildImageContentViewInternal(resources: GetAllOtherMasterData(), list: buildContents, images: profileCardData.others, type: ContentType.Other, ignoreHideContent: ignoreHideContent, cancelToken: cancelToken);
			while (buildImageContentTask.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)> list = buildContents;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> characterIcons = profileCardData.characterIcons;
			bool flag4 = ignoreHideContent;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			buildImageContentTask = BuildMemberIconContentViewInternal(list, characterIcons, flag4, cancelToken);
			while (buildImageContentTask.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)> list2 = buildContents;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> materials = profileCardData.materials;
			bool flag5 = ignoreHideContent;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			buildImageContentTask = BuildIconItemContentViewInternal(list2, materials, flag5, cancelToken);
			while (buildImageContentTask.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)> list3 = buildContents;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.IconShapeData> userInterfaceIcons = profileCardData.userInterfaceIcons;
			bool flag6 = ignoreHideContent;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			buildImageContentTask = BuildIconOtherContentViewInternal(list3, userInterfaceIcons, flag6, cancelToken);
			while (buildImageContentTask.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			if (refereceDynamicContents == null)
			{
				refereceDynamicContents = new global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo>(0);
			}
			int loadSpineCount = 0;
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => loadSpineCount > 0);
			if (cancelToken.IsCancellationRequested)
			{
				global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)> list4 = buildContents;
				for (int num17 = 0; num17 < list4.Count; num17++)
				{
					UnityEngine.Object.Destroy(list4[num17].Item1.gameObject);
					list4 = buildContents;
				}
				list4.Clear();
			}
			else
			{
				global::CP.SystemUtility.SafeCallback(onCreatedDynamicContent, refereceDynamicContents);
				buildContents.Sort(((ProfileContentViewBase content, ObjectData data) a, (ProfileContentViewBase content, ObjectData data) b) => a.data.layer - b.data.layer);
			}
			return buildContents;
		}

		private static async global::System.Threading.Tasks.Task AddUserProfileHonors(global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase content, global::Sekai.CustomProfile.ObjectData data)> buildContents, global::Sekai.GetAnotherProfileResponse anotherProfileResponse, ProfileCardData profileCardData, bool ignoreHideContent, global::System.Threading.CancellationTokenSource cancelToken)
		{
			if (profileCardData.honors.IsNullOrEmpty())
			{
				return;
			}
			foreach (HonorData honor in profileCardData.honors)
			{
				int honorId = honor.id;
				global::Sekai.UserHonor userHonor = anotherProfileResponse.userHonors.FirstOrDefault((global::Sekai.UserHonor v) => v.honorId == honorId);
				if (userHonor != null && ((ignoreHideContent ? 1 : 0) & ((honor.objectData.visible ? 1 : 0) ^ 0xFF)) == 0)
				{
					GenerateHonorData data = new GenerateHonorData(missionProgress: global::Sekai.HonorUtility.TryFindUserHonorMissionProgress(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(honorId), anotherProfileResponse.userHonorMissions), id: honorId, level: userHonor.level, fullSize: honor.fullSize, honorBackgroundId: ((int?)honor.honorBackgroundId).GetValueOrDefault(), honorWordId: ((int?)honor.honorWordId).GetValueOrDefault());
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
					buildContents.Add((InstantiateHonorContent(data), honor.objectData));
				}
			}
			if ((uint)(buildContents.Count * -1431655765 + 715827882) < 1431655765u)
			{
				await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancelToken.Token);
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask AddUserProfileBondsHonors(global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase content, global::Sekai.CustomProfile.ObjectData data)> buildContents, global::Sekai.GetAnotherProfileResponse anotherProfileResponse, global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData> bondsHonors, bool ignoreHideContent, global::System.Threading.CancellationTokenSource cancelToken)
		{
			if (anotherProfileResponse.userBondsHonors.IsNullOrEmpty())
			{
				return;
			}
			global::Sekai.UserBondsHonor[] userBondsHonors = anotherProfileResponse.userBondsHonors;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBondsHonor> dictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBondsHonor>(userBondsHonors.Length);
			if (userBondsHonors.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (!cancelToken.IsCancellationRequested)
				{
					global::Sekai.UserBondsHonor userBondsHonor = userBondsHonors[(nint)num];
					dictionary.Add(userBondsHonor.bondsHonorId, userBondsHonor);
					if (num2 + 1 >= userBondsHonors.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData> list = bondsHonors;
			int num3 = 0;
			while (num3 < list.Count && !cancelToken.IsCancellationRequested)
			{
				if (((ignoreHideContent ? 1 : 0) & ((bondsHonors[num3].objectData.visible ? 1 : 0) ^ 0xFF)) == 0)
				{
					int id = bondsHonors[num3].id;
					GenerateHonorData data = new GenerateHonorData(missionProgress: global::Sekai.HonorUtility.TryFindUserHonorMissionProgress(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(id), anotherProfileResponse.userHonorMissions), id: id, level: dictionary[id].level, wordId: bondsHonors[num3].wordId, fullSize: bondsHonors[num3].fullSize, inverse: bondsHonors[num3].inverse, useUnitVirtualSinger: bondsHonors[num3].useUnitVirtualSinger);
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
					buildContents.Add((InstantiateHonorContent(data), bondsHonors[num3].objectData));
				}
				list = bondsHonors;
				num3++;
			}
			if ((uint)(buildContents.Count * -1431655765 + 715827882) < 1431655765u)
			{
				await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancelToken.Token);
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask BuildImageContentViewInternal(global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase content, global::Sekai.CustomProfile.ObjectData data)> list, ContentType type, global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> images, global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> resources, bool ignoreHideContent, global::System.Threading.CancellationTokenSource cancelToken)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterResource> imageTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterResource>(resources.Count);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> list2 = resources;
			int num = 0;
			while (num < list2.Count && !cancelToken.IsCancellationRequested)
			{
				imageTable.Add(resources[num].id, resources[num]);
				list2 = resources;
				num++;
			}
			int i = 0;
			int num2 = 0;
			while (num2 < images.Count && !cancelToken.IsCancellationRequested)
			{
				if (!ignoreHideContent || images[i].objectData.visible)
				{
					if (imageTable.TryGetValue(images[i].id, out var value))
					{
						GenerateImageData data = new GenerateImageData(images[i].id, value.resourceLoadVal, value.fileName, value.name);
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
						list.Add((InstantiateImageContent(type, data), images[i].objectData));
					}
					else
					{
						global::CP.LogUtility.LogError($"{type}への不正なデータ参照です [{images[i].id}]");
					}
					if ((uint)(list.Count * -1431655765 + 715827882) < 1431655765u)
					{
						await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancelToken.Token);
					}
				}
				int num3 = i;
				i = num3 + 1;
				num2 = num3 + 1;
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask BuildMemberIconContentViewInternal(global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase content, global::Sekai.CustomProfile.ObjectData data)> list, global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> images, bool ignoreHideContent, global::System.Threading.CancellationTokenSource cancelToken)
		{
			if (images == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileCharacterIconResource> customProfileCharacterIconResources = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileCharacterIconResources;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCustomProfileCharacterIconResource> masterTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCustomProfileCharacterIconResource>(customProfileCharacterIconResources?.Count ?? 0);
			if (customProfileCharacterIconResources != null)
			{
				foreach (global::Sekai.MasterCustomProfileCharacterIconResource item in customProfileCharacterIconResources)
				{
					masterTable[item.id] = item;
				}
			}
			int i = 0;
			int num = 0;
			while (num < images.Count && !cancelToken.IsCancellationRequested)
			{
				if (!ignoreHideContent || images[i].objectData.visible)
				{
					if (masterTable.TryGetValue(images[i].id, out var value))
					{
						string name = value.name;
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
						list.Add((InstantiateImageContent(ContentType.MemberIcon, new GenerateImageData(viewName: BuildIconViewName(ContentType.MemberIcon, name, null), id: value.id, assetBundleName: value.resourceLoadVal, fileName: value.fileName)), images[i].objectData));
					}
					else
					{
						global::CP.LogUtility.LogError($"メンバーアイコンへの不正なデータ参照です [{images[i].id}]");
					}
					if ((uint)(list.Count * -1431655765 + 715827882) < 1431655765u)
					{
						await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancelToken.Token);
					}
				}
				int num2 = i;
				i = num2 + 1;
				num = num2 + 1;
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask BuildIconItemContentViewInternal(global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase content, global::Sekai.CustomProfile.ObjectData data)> list, global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> images, bool ignoreHideContent, global::System.Threading.CancellationTokenSource cancelToken)
		{
			if (images == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileMaterialResource> customProfileMaterialResources = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileMaterialResources;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCustomProfileMaterialResource> masterTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCustomProfileMaterialResource>(customProfileMaterialResources?.Count ?? 0);
			if (customProfileMaterialResources != null)
			{
				foreach (global::Sekai.MasterCustomProfileMaterialResource item in customProfileMaterialResources)
				{
					masterTable[item.id] = item;
				}
			}
			int i = 0;
			int num = 0;
			while (num < images.Count && !cancelToken.IsCancellationRequested)
			{
				if (!ignoreHideContent || images[i].objectData.visible)
				{
					if (masterTable.TryGetValue(images[i].id, out var value))
					{
						string name = value.name;
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
						list.Add((InstantiateImageContent(ContentType.IconItem, new GenerateImageData(viewName: BuildIconViewName(ContentType.IconItem, name, null), id: value.id, assetBundleName: value.resourceLoadVal, fileName: value.fileName)), images[i].objectData));
					}
					else
					{
						global::CP.LogUtility.LogError($"アイテムアイコンへの不正なデータ参照です [{images[i].id}]");
					}
					if ((uint)(list.Count * -1431655765 + 715827882) < 1431655765u)
					{
						await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancelToken.Token);
					}
				}
				int num2 = i;
				i = num2 + 1;
				num = num2 + 1;
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask BuildIconOtherContentViewInternal(global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase content, global::Sekai.CustomProfile.ObjectData data)> list, global::System.Collections.Generic.List<global::Sekai.CustomProfile.IconShapeData> iconOthers, bool ignoreHideContent, global::System.Threading.CancellationTokenSource cancelToken)
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.IconShapeData> list2 = iconOthers;
			if (list2 == null)
			{
				return;
			}
			int i = 0;
			int num = 0;
			while (num < list2.Count && !cancelToken.IsCancellationRequested)
			{
				if (!ignoreHideContent || iconOthers[i].objectData.visible)
				{
					GenerateIconShapeData data = new GenerateIconShapeData(iconOthers[i]);
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
					list.Add((InstantiateIconShapeContent(data), iconOthers[i].objectData));
					if ((uint)(list.Count * -1431655765 + 715827882) < 1431655765u)
					{
						await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancelToken.Token);
					}
				}
				int num2 = i;
				list2 = iconOthers;
				i = num2 + 1;
				num = num2 + 1;
			}
		}

		public static GeneralContentViewBase InstantiateGeneralContent(GenerateGeneralData data, global::Sekai.GetUserProfileResponse profileData)
		{
			GeneralContentViewBase generalContentViewBase = UnityEngine.Object.Instantiate(global::UnityEngine.Resources.Load<GeneralContentViewBase>(global::System.IO.Path.Combine(data.resourceFolderPath, data.fileName)));
			generalContentViewBase.Setup(profileData);
			generalContentViewBase.PlayerInfoResourceId = data.resourceID;
			generalContentViewBase.name = data.viewName;
			return generalContentViewBase;
		}

		public static GeneralContentViewBase InstantiateGeneralContent(GenerateGeneralData data, global::Sekai.GetAnotherProfileResponse profileData)
		{
			GeneralContentViewBase generalContentViewBase = UnityEngine.Object.Instantiate(global::UnityEngine.Resources.Load<GeneralContentViewBase>(global::System.IO.Path.Combine(data.resourceFolderPath, data.fileName)));
			generalContentViewBase.Setup(profileData);
			generalContentViewBase.name = data.viewName;
			return generalContentViewBase;
		}

		public static ImageContentView InstantiateImageContent(ContentType type, GenerateImageData data)
		{
			ImageContentView imageContentView = UnityEngine.Object.Instantiate(global::UnityEngine.Resources.Load<ImageContentView>("CustomProfile/ContentView/ImageContentView"));
			imageContentView.Refresh(sprite: global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.Sprite>(data.assetBundleName, data.fileName), id: data.id, type: type);
			imageContentView.name = data.viewName;
			return imageContentView;
		}

		public static ImageContentView InstantiateStampContent(GenerateStampData generateStampData)
		{
			ImageContentView imageContentView = UnityEngine.Object.Instantiate(global::UnityEngine.Resources.Load<ImageContentView>("CustomProfile/ContentView/ImageContentView"));
			global::Sekai.MasterStamp masterStamp = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(generateStampData.stampId);
			string stampBundleName = global::Sekai.AssetBundleNames.GetStampBundleName(masterStamp.assetbundleName);
			string assetbundleName = masterStamp.assetbundleName;
			imageContentView.Refresh(sprite: global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.Sprite>(stampBundleName, assetbundleName), id: generateStampData.stampId, type: ContentType.Stamp);
			imageContentView.name = masterStamp.name;
			return imageContentView;
		}

		public static CardMemberContentViewBase InstantiateCardMemberContent(GenerateCardMemberData data)
		{
			CardMemberContentViewBase cardMemberContentViewBase = UnityEngine.Object.Instantiate(global::UnityEngine.Resources.Load<CardMemberContentViewBase>($"CustomProfile/ContentView/Member/{data.type}ContentView"));
			cardMemberContentViewBase.Refresh(data.UserCard, data.type, data.useAfterSpecialTraining, data.showDetail);
			global::Sekai.MasterCard masterCard = global::Sekai.CardUtility.GetMasterCard(data.UserCard);
			cardMemberContentViewBase.name = string.Format(arg1: global::Sekai.CharacterUtility.GetMasterGameCharacter(masterCard.characterId).FullName, format: "{0} {1}", arg0: masterCard.prefix);
			return cardMemberContentViewBase;
		}

		public static TextContentView InstantiateTextContent(GenerateTextData data)
		{
			TextContentView textContentView = UnityEngine.Object.Instantiate(global::UnityEngine.Resources.Load<TextContentView>("CustomProfile/ContentView/TextContentView"));
			textContentView.Refresh(data);
			textContentView.name = data.text;
			return textContentView;
		}

		public static ShapeContentView InstantiateShapeContent(GenerateShapeData data)
		{
			ShapeContentView shapeContentView = UnityEngine.Object.Instantiate(global::UnityEngine.Resources.Load<ShapeContentView>("CustomProfile/ContentView/ShapeContentView"));
			MasterResource shapeMasterData = GetShapeMasterData(data.id);
			global::UnityEngine.Sprite sprite = LoadShapeImage(shapeMasterData);
			if (sprite != null)
			{
				shapeContentView.Setup(data, sprite, shapeMasterData.resourceLoadVal);
				shapeContentView.name = shapeMasterData.name;
			}
			else if (shapeMasterData != null)
			{
				shapeContentView.name = shapeMasterData.name;
			}
			return shapeContentView;
		}

		public static IconShapeContentView InstantiateIconShapeContent(GenerateIconShapeData data)
		{
			IconShapeContentView iconShapeContentView = UnityEngine.Object.Instantiate(global::UnityEngine.Resources.Load<IconShapeContentView>("CustomProfile/ContentView/IconShapeContentView"));
			global::Sekai.MasterCustomProfileUserInterfaceIconResource userInterfaceIconMasterData = GetUserInterfaceIconMasterData(data.id);
			global::UnityEngine.Sprite sprite = LoadIconImage(userInterfaceIconMasterData);
			if (sprite != null)
			{
				iconShapeContentView.Setup(data, sprite, userInterfaceIconMasterData.resourceLoadVal);
			}
			else if (userInterfaceIconMasterData == null)
			{
				return iconShapeContentView;
			}
			iconShapeContentView.name = BuildIconViewName(ContentType.IconOther, userInterfaceIconMasterData.name, userInterfaceIconMasterData.production);
			return iconShapeContentView;
		}

		public static HonorContentView InstantiateHonorContent(GenerateHonorData data)
		{
			HonorContentView honorContentView = UnityEngine.Object.Instantiate(global::UnityEngine.Resources.Load<HonorContentView>("CustomProfile/ContentView/HonorContentView"));
			int honorType = data.honorType;
			switch (honorType)
			{
			case 1:
			{
				global::Sekai.MasterHonor masterHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(data.id);
				int missionProgress = data.missionProgress;
				int honorBackgroundId = data.honorBackgroundId;
				int honorWordId = data.honorWordId;
				int level = data.level;
				bool fullSize = data.fullSize;
				global::Sekai.HonorCustomize honorCustomize = default;
				honorContentView.Refresh(masterHonor, level, missionProgress, fullSize, new global::Sekai.HonorCustomize(honorBackgroundId, honorWordId));
				global::Sekai.MasterHonor masterHonor2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(data.id);
				global::Sekai.MasterHonorGroup masterHonorGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorGroup(masterHonor2.groupId);
				if (!(masterHonorGroup.name == masterHonor2.name))
				{
					honorContentView.name = masterHonorGroup.name + " " + masterHonor2.name;
				}
				else
				{
					honorContentView.name = masterHonor2.name;
				}
				break;
			}
			default:
				global::CP.LogUtility.LogError($"サポートされていないタイプです {(global::Sekai.HonorType)honorType}");
				break;
			case 2:
			{
				global::Sekai.MasterBondsHonor masterBondsHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondsHonor(data.id);
				honorContentView.Refresh(masterBondsHonor, data.level, data.wordId, data.fullSize, data.inverse, data.useUnitVirtualSinger);
				honorContentView.name = masterBondsHonor.name;
				break;
			}
			}
			return honorContentView;
		}

		public static ProfileContentViewBase InstantiateCollectionContent(GenerateCollectionData data)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable.TryGetValue(ResourceType.collection, out var value))
			{
				GenerateCollectionData data2 = data;
				global::System.Predicate<global::Sekai.CustomProfile.MasterResource> match = (MasterResource x) =>
				{
					GenerateCollectionData generateCollectionData = data;
					return x.id == generateCollectionData.id;
				};
				return InstantiateCollectionContent(data2, value.Find(match));
			}
			global::CP.LogUtility.LogError("コレクションデータの取得に失敗しました");
			return null;
		}

		public static ProfileContentViewBase InstantiateCollectionContent(GenerateCollectionData data, MasterResource resource)
		{
			switch (resource.ResourceCollectionType)
			{
			case ResourceCollectionType.omikuji:
			{
				CollectionCustomPrefabContentView collectionCustomPrefabContentView = UnityEngine.Object.Instantiate(global::UnityEngine.Resources.Load<CollectionCustomPrefabContentView>("CustomProfile/ContentView/CollectionCustomPrefabContentView"));
				collectionCustomPrefabContentView.RefreshAsync(data, resource, (global::UnityEngine.GameObject _gameObject) =>
				{
					ResourceCollectionType resourceCollectionType = resource.ResourceCollectionType;
					GenerateCollectionData generateData = data;
					global::UnityEngine.GameObject gameObject = _gameObject;
					RefreshCollectionObjectViewTo(ref gameObject, resourceCollectionType, generateData);
				});
				global::Sekai.LotteryGame.MasterOmikuji masterOmikuji = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterOmikuji(data.targetId);
				string text = global::Sekai.WordingManager.Get("WORD_" + masterOmikuji.fortuneType.ToUpper());
				string name = global::Sekai.UnitUtility.GetName(masterOmikuji.UnitType);
				collectionCustomPrefabContentView.gameObject.name = text + " " + name + " " + resource.name;
				return collectionCustomPrefabContentView;
			}
			default:
			{
				GenerateCollectionData generateCollectionData2 = data;
				MasterResource masterResource2 = resource;
				return InstantiateImageContent(ContentType.Collection, new GenerateImageData(generateCollectionData2.id, masterResource2.resourceLoadVal, masterResource2.fileName, masterResource2.name));
			}
			case ResourceCollectionType.can_badge:
			{
				GenerateCollectionData generateCollectionData = data;
				MasterResource masterResource = resource;
				ImageContentView imageContentView = InstantiateImageContent(ContentType.Collection, new GenerateImageData(generateCollectionData.id, masterResource.resourceLoadVal, masterResource.fileName, masterResource.name));
				global::UnityEngine.Texture2D texture = imageContentView.Image.sprite.texture;
				imageContentView.Image.material = global::UnityEngine.Resources.Load<global::UnityEngine.Material>("UI/Materials/badgeSprite");
				imageContentView.Image.material.SetTexture("BaseMap", texture);
				return imageContentView;
			}
			}
		}

		private static void RefreshCollectionObjectViewTo(ref global::UnityEngine.GameObject gameObject, ResourceCollectionType type, GenerateCollectionData generateData)
		{
			if (type == ResourceCollectionType.omikuji)
			{
				gameObject.GetComponent<global::Sekai.LotteryGame.LotteryResultView>().Setup(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterOmikuji(generateData.targetId));
			}
		}

		public static ProfileTemplateLayoutData ReadTemplateLayoutData()
		{
			global::UnityEngine.TextAsset textAsset = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.TextAsset>("custom_profile/template", "TemplateLayout");
			ProfileTemplateLayoutData result = new ProfileTemplateLayoutData();
			if (textAsset != null)
			{
				result = global::CP.JsonSerializer.FromJson<ProfileTemplateLayoutData>(textAsset.text);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate("custom_profile/template");
			return result;
		}

		public static string EncodeCardTexture(global::UnityEngine.Texture2D texture)
		{
			return global::CP.Base64Utility.Encode(texture.EncodeToJPG());
		}

		public static global::UnityEngine.Texture2D DecodeCardTexture(string base64RawData)
		{
			global::UnityEngine.Texture2D texture2D = new global::UnityEngine.Texture2D(1, 1);
			bool flag = texture2D.LoadImage(global::CP.Base64Utility.Decode(base64RawData));
			return texture2D;
		}

		public static bool ExistDiffCardData(ProfileCardData source, ProfileCardData target)
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.GeneralData> generals = source.generals;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.GeneralData> generals2 = target.generals;
			if (generals.Count == generals2.Count)
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> generalBackgrounds = source.generalBackgrounds;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> generalBackgrounds2 = target.generalBackgrounds;
				if (generalBackgrounds.Count == generalBackgrounds2.Count)
				{
					global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> storyBackgrounds = source.storyBackgrounds;
					global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> storyBackgrounds2 = target.storyBackgrounds;
					if (storyBackgrounds.Count == storyBackgrounds2.Count)
					{
						global::System.Collections.Generic.List<global::Sekai.CustomProfile.HonorData> honors = source.honors;
						global::System.Collections.Generic.List<global::Sekai.CustomProfile.HonorData> honors2 = target.honors;
						if (honors.Count == honors2.Count)
						{
							global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> standMembers = source.standMembers;
							global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> standMembers2 = target.standMembers;
							if (standMembers.Count == standMembers2.Count)
							{
								global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardData> cardMembers = source.cardMembers;
								global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardData> cardMembers2 = target.cardMembers;
								if (cardMembers.Count == cardMembers2.Count)
								{
									global::System.Collections.Generic.List<global::Sekai.CustomProfile.TextData> texts = source.texts;
									global::System.Collections.Generic.List<global::Sekai.CustomProfile.TextData> texts2 = target.texts;
									if (texts.Count == texts2.Count)
									{
										global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> stamps = source.stamps;
										global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> stamps2 = target.stamps;
										if (stamps.Count == stamps2.Count)
										{
											if (source.version >= 2)
											{
												global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData> shapes = source.shapes;
												global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData> shapes2 = target.shapes;
												if (shapes.Count != shapes2.Count)
												{
													return true;
												}
											}
											ProfileCardData profileCardData = new ProfileCardData(source);
											profileCardData.version = 4;
											target.version = 4;
											global::System.Text.Encoding uTF = global::System.Text.Encoding.UTF8;
											byte[] bytes = uTF.GetBytes(global::CP.JsonSerializer.ToJson(profileCardData));
											byte[] bytes2 = uTF.GetBytes(global::CP.JsonSerializer.ToJson(target));
											int num = bytes.Length;
											if (num == bytes2.Length)
											{
												if (num >= 1)
												{
													int num2 = 0;
													long num3 = 0L;
													byte b;
													byte b2;
													while (true)
													{
														if (0 - num + num2 == 0)
														{
															throw new global::System.IndexOutOfRangeException();
														}
														b = bytes[(nint)num3];
														b2 = bytes2[(nint)num3];
														if (0 - num + num2 == -1)
														{
															break;
														}
														if (b == b2)
														{
															num3 = (uint)(num2 + 1);
															num2++;
															continue;
														}
														return b != b2;
													}
													return b != b2;
												}
												return false;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			return true;
		}

		public static global::System.Collections.Generic.List<(global::Sekai.UserCard card, int seq, bool afterSpecialTraining)> GetSelectableUserCards(global::Sekai.CardRarityFilterType[] filterRarities, global::System.Collections.Generic.List<int> filterCharacterIds, SortType sortType, global::Sekai.SortOrderBy order)
		{
			global::System.Collections.Generic.List<(global::Sekai.UserCard, int, bool)> list;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CardList != null)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CardList.userCards == null)
				{
					list = new global::System.Collections.Generic.List<(global::Sekai.UserCard, int, bool)>();
				}
				else
				{
					global::System.Collections.Generic.List<global::Sekai.UserCard> list2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CardList.userCards.ToList();
					list = new global::System.Collections.Generic.List<(global::Sekai.UserCard, int, bool)>(list2.Count);
					int rarityOrderByScale = 2;
					int sortOrderByScale = 4;
					switch (sortType)
					{
					case SortType.Get:
						list2.Sort((global::Sekai.UserCard a, global::Sekai.UserCard b) =>
						{
							if (a == null)
							{
								throw new global::System.NullReferenceException();
							}
							int cardId = b.cardId;
							int num5 = a.cardId.CompareTo(cardId);
							int sortRarityValue = global::Sekai.CardUtility.GetSortRarityValue(a, b);
							long createdAt = b.createdAt;
							int num6 = rarityOrderByScale;
							int num7 = a.createdAt.CompareTo(createdAt);
							return num5 + num6 * sortRarityValue + sortOrderByScale * num7;
						});
						break;
					case SortType.Rarity:
						list2.Sort((global::Sekai.UserCard a, global::Sekai.UserCard b) =>
						{
							if (a == null)
							{
								throw new global::System.NullReferenceException();
							}
							int cardId = b.cardId;
							int num5 = a.cardId.CompareTo(cardId);
							int sortRarityValue = global::Sekai.CardUtility.GetSortRarityValue(a, b);
							return num5 + sortOrderByScale * sortRarityValue;
						});
						break;
					}
					if (order == global::Sekai.SortOrderBy.Desc)
					{
						list2.Reverse();
					}
					if (list2.Count >= 1)
					{
						int num = 0;
						while (true)
						{
							global::Sekai.MasterCard masterCard = global::Sekai.CardUtility.GetMasterCard(list2[num]);
							if ((filterRarities == null || filterRarities.Contains(masterCard.RarityFilterType)) && (filterCharacterIds == null || filterCharacterIds.Contains(masterCard.characterId)))
							{
								if (!masterCard.IsOnlyAfterTraining)
								{
									global::Sekai.UserCard item = list2[num];
									int seq = masterCard.seq;
									(global::Sekai.UserCard, int, bool) tuple = default;
									list.Add((item, seq, false));
								}
								if (list2[num].DoneSpecialTraining)
								{
									global::Sekai.UserCard item2 = list2[num];
									int seq2 = masterCard.seq;
									(global::Sekai.UserCard, int, bool) tuple2 = default;
									list.Add((item2, seq2, true));
								}
							}
							if (num + 1 >= list2.Count)
							{
								break;
							}
							num++;
						}
					}
				}
			}
			else
			{
				list = new global::System.Collections.Generic.List<(global::Sekai.UserCard, int, bool)>();
			}
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResourceExcludeCard> exculExcludeCards = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileMemberResourceExcludeCards;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResourceExcludeCard> list3 = exculExcludeCards;
			int i = 0;
			int num2 = 0;
			while (num2 < list3.Count)
			{
				int num3 = list.RemoveAll(((global::Sekai.UserCard card, int seq, bool afterSpecialTraining) x) =>
				{
					global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResourceExcludeCard> list4 = exculExcludeCards;
					int index = i;
					return x.card.cardId == list4[index].cardId;
				});
				int num4 = i;
				list3 = exculExcludeCards;
				i = num4 + 1;
				num2 = num4 + 1;
			}
			return list;
		}

		public static global::System.Collections.Generic.List<(global::Sekai.UserCard card, int seq, bool afterSpecialTraining)> GetAllSelectableUserCards()
		{
			return GetSelectableUserCards(null, null, SortType.Get, global::Sekai.SortOrderBy.Desc);
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> GetAllStandMemberImageData(global::System.Collections.Generic.List<int> filterCharacterIds)
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> allStandMemberImageData = GetAllStandMemberImageData();
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> list = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(allStandMemberImageData.Count);
			if (allStandMemberImageData.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					if (filterCharacterIds.Contains(allStandMemberImageData[num].characterId))
					{
						list.Add(allStandMemberImageData[num]);
					}
					if (num + 1 >= allStandMemberImageData.Count)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> GetAllStandMemberImageData()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> collection;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable.TryGetValue(ResourceType.member_standing_picture, out var value))
			{
				collection = value;
			}
			else
			{
				global::CP.LogUtility.LogError("メンバーの立ち絵マスターデータが見つかりません");
				collection = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>();
			}
			return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(collection);
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> GetAllGeneralBackgroundMasterData()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> collection;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable.TryGetValue(ResourceType.general_background, out var value))
			{
				collection = value;
			}
			else
			{
				global::CP.LogUtility.LogError("汎用背景マスターデータが見つかりません");
				collection = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>();
			}
			return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(collection);
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> GetAllStoryBackgroundMasterData()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> collection;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable.TryGetValue(ResourceType.story_background, out var value))
			{
				collection = value;
			}
			else
			{
				global::CP.LogUtility.LogError("ストーリー背景マスターデータが見つかりません");
				collection = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>();
			}
			return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(collection);
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> GetAllGeneralMasterData()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> collection;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable.TryGetValue(ResourceType.player_info, out var value))
			{
				collection = value;
			}
			else
			{
				global::CP.LogUtility.LogError("基本情報マスターデータが見つかりません");
				collection = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>();
			}
			return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(collection);
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> GetAllOtherMasterData()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> collection;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable.TryGetValue(ResourceType.etc, out var value))
			{
				collection = value;
			}
			else
			{
				global::CP.LogUtility.LogError("その他マスターデータが見つかりません");
				collection = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>();
			}
			return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(collection);
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> GetAllCollectionMasterData()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> collection;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable.TryGetValue(ResourceType.collection, out var value))
			{
				collection = value;
			}
			else
			{
				global::CP.LogUtility.LogError("コレクションマスターデータが見つかりません");
				collection = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>();
			}
			return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(collection);
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> GetAllShapeMasterData()
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable.TryGetValue(ResourceType.shape, out var value))
			{
				global::CP.LogUtility.LogError("図形マスターデータが見つかりません");
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> list = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>();
				string[] array = new string[6] { "heart", "round", "square", "square_r50", "star", "triangle" };
				if (array.Length < 1)
				{
					return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(list);
				}
				int num = 1;
				while (true)
				{
					MasterResource masterResource = new MasterResource();
					masterResource.id = num;
					masterResource.name = array[num + -1];
					masterResource.fileName = array[num + -1];
					masterResource.seq = num;
					masterResource.resourceLoadType = ResourceType.shape.ToString();
					masterResource.resourceLoadVal = "custom_profile/shape";
					list.Add(masterResource);
					if (num + 1 > array.Length)
					{
						break;
					}
					num++;
				}
				return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(list);
			}
			return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(value);
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> GetAllStampMasterData()
		{
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable.TryGetValue(ResourceType.stamp, out var value);
			return new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource>(value);
		}

		public static MasterResource GetShapeMasterData(int id)
		{
			foreach (MasterResource allShapeMasterDatum in GetAllShapeMasterData())
			{
				if (allShapeMasterDatum.id != id)
				{
					continue;
				}
				return allShapeMasterDatum;
			}
			return null;
		}

		public static global::UnityEngine.Sprite LoadShapeImage(MasterResource resource)
		{
			if (resource != null)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.Sprite>(resource.resourceLoadVal, resource.fileName);
			}
			global::CP.LogUtility.LogError("図形の画像取得に失敗");
			return null;
		}

		public static global::Sekai.MasterCustomProfileUserInterfaceIconResource GetUserInterfaceIconMasterData(int id)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileUserInterfaceIconResource> customProfileUserInterfaceIconResources = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileUserInterfaceIconResources;
			if (customProfileUserInterfaceIconResources != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileUserInterfaceIconResource>.Enumerator enumerator = customProfileUserInterfaceIconResources.GetEnumerator();
				while (true)
				{
					try
					{
						if (enumerator.MoveNext())
						{
							if (enumerator.Current == null)
							{
								throw new global::System.NullReferenceException();
							}
							goto IL_00b2;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00b2:
					if (enumerator.Current.id != id)
					{
						continue;
					}
					((global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileUserInterfaceIconResource>.Enumerator)enumerator).Dispose();
					return enumerator.Current;
				}
			}
			return null;
		}

		public static global::UnityEngine.Sprite LoadIconImage(global::Sekai.MasterCustomProfileUserInterfaceIconResource resource)
		{
			if (resource != null)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.Sprite>(resource.resourceLoadVal, resource.fileName);
			}
			global::CP.LogUtility.LogError("その他アイコンの画像取得に失敗");
			return null;
		}

		public static string BuildIconViewName(ContentType type, string baseName, string featureName)
		{
			string text = ((baseName == null) ? string.Empty : baseName);
			string arg;
			if (type != ContentType.IconOther)
			{
				string key;
				switch (type)
				{
				case ContentType.MemberIcon:
					key = "WORD_DEFORMED_FACE";
					break;
				default:
					return text;
				case ContentType.IconItem:
					key = "WORD_ITEM_ICON";
					break;
				}
				arg = global::Sekai.WordingManager.Get(key);
			}
			else
			{
				bool flag = string.IsNullOrEmpty(featureName);
				arg = global::Sekai.WordingManager.Get("WORD_ICON");
				if (!flag)
				{
					return $"[{arg}]{text}({featureName})";
				}
			}
			return $"[{arg}]{text}";
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> GetAllHasResourceUserData(ResourceType type, int profileId)
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> list;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomProfileResources != null)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomProfileResourceUsages == null)
				{
					list = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource>();
				}
				else
				{
					global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> list2 = global::Sekai.CPEditor.CPServer.Owned(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomProfileResources.FindAll((UserCustomProfileResource x) => x.ResourceType == type));
					global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResourceUsages> list3 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomProfileResourceUsages.FindAll((UserCustomProfileResourceUsages x) => x.customProfileId == profileId);
					global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> copyResources = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource>(list2.Count);
					int resourceIndex;
					int num2;
					if (list2.Count >= 1)
					{
						int num = 0;
						while (true)
						{
							copyResources.Add(new UserCustomProfileResource(list2[num]));
							if (num + 1 >= list2.Count)
							{
								break;
							}
							num++;
						}
						list = copyResources;
						resourceIndex = 0;
						num2 = 0;
					}
					else
					{
						list = copyResources;
						resourceIndex = 0;
						num2 = 0;
					}
					while (num2 < list.Count)
					{
						global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResourceUsages> list4 = list3.FindAll((UserCustomProfileResourceUsages x) =>
						{
							global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> list5 = copyResources;
							int index = resourceIndex;
							return x.customProfileResourceId == list5[index].customProfileResourceId;
						});
						if (list4.Count >= 1)
						{
							int num3 = 0;
							while (true)
							{
								UserCustomProfileResource userCustomProfileResource = copyResources[resourceIndex];
								userCustomProfileResource.quantity -= list4[num3].quantity;
								if (num3 + 1 >= list4.Count)
								{
									break;
								}
								num3++;
							}
						}
						int num4 = resourceIndex;
						list = copyResources;
						resourceIndex = num4 + 1;
						num2 = num4 + 1;
					}
				}
			}
			else
			{
				list = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource>();
			}
			return list;
		}

		public static string BuildCardThumbnailAccessUrl(string imagePath)
		{
			return global::System.IO.Path.Combine(path2: global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToString("custom_profile_thumbnail_path_prefix"), path1: global::Sekai.EnvironmentConfig.SekaiGameAPIDomain, path3: imagePath);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> SaveCardAPI(int profileId, int cardId, ProfileCardData cardData, string thumbnailData)
		{
			// SekaiCP: no server, the local store answers.
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			return global::Sekai.CPEditor.CPStore.SaveCard(profileId, cardId, cardData, thumbnailData);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> DeleteCardAPI(int profileId, int cardId)
		{
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			return global::Sekai.CPEditor.CPStore.DeleteCard(profileId, cardId);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> ChangeProfileNameAPI(int profileId, string name)
		{
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			return global::Sekai.CPEditor.CPStore.ChangeProfileName(profileId, name);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> ReorderCardAPI(int profileId, global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> orders)
		{
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			return global::Sekai.CPEditor.CPStore.ReorderCards(profileId, orders);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> SaveProfileAPI(int profileId, string name, global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> orders, bool showLoadindicator)
		{
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			return global::Sekai.CPEditor.CPStore.SaveProfile(profileId, name, orders);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> SetProfileAPI(int profileId)
		{
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			return global::Sekai.CPEditor.CPStore.SetProfile(profileId);
		}

		public static global::Sekai.HonorRarityAndSizeSelectDialog OpenHonorRaityAndSizeSelectDialog(global::Sekai.HonorUtility.HonorGroupData groupData, global::System.Action<global::Sekai.HonorUtility.ViewData, global::Sekai.HonorSlot> onSelected)
		{
			global::Sekai.HonorRarityAndSizeSelectDialog honorRarityAndSizeSelectDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.HonorRarityAndSizeSelectDialog>(global::Sekai.DialogType.HonorRarityAndSizeSelectDialog, null, null);
			honorRarityAndSizeSelectDialog.Setup(groupData);
			honorRarityAndSizeSelectDialog.OnSelected = onSelected;
			honorRarityAndSizeSelectDialog.ChangeDecideButtonSE("SE_UI_LAYER_ADD");
			return honorRarityAndSizeSelectDialog;
		}

		public static global::Sekai.HonorBackgroundAndWordSelectDialog OpenHonorBackgroundAndWordSelectDialog(global::Sekai.HonorUtility.HonorGroupData groupData, global::System.Action<global::Sekai.HonorUtility.HonorCustomizeSelect> onSelected)
		{
			global::Sekai.HonorBackgroundAndWordSelectDialog honorBackgroundAndWordSelectDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.HonorBackgroundAndWordSelectDialog>(global::Sekai.DialogType.HonorBackgroundAndWordSelectDialog, null, null);
			honorBackgroundAndWordSelectDialog.Setup(groupData, useSizeSelector: true);
			honorBackgroundAndWordSelectDialog.OnSelected = onSelected;
			honorBackgroundAndWordSelectDialog.ChangeDecideButtonSE("SE_UI_LAYER_ADD");
			return honorBackgroundAndWordSelectDialog;
		}

		public static CustomProfileSelectCardTypeDialog OpenSelectMemberCardTypeDialog(int cardId, bool afterSpecialTraining, global::System.Action<global::Sekai.CustomProfile.CardMemberType, bool> onSelected)
		{
			CustomProfileSelectCardTypeDialog customProfileSelectCardTypeDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<CustomProfileSelectCardTypeDialog>(global::Sekai.DialogType.CustomProfileSelectCardTypeDialog, null, null);
			customProfileSelectCardTypeDialog.Refresh(cardId, afterSpecialTraining);
			customProfileSelectCardTypeDialog.OnSelected = onSelected;
			return customProfileSelectCardTypeDialog;
		}

		public static global::Sekai.Common2ButtonDialog OpenCleanupDialog(global::System.Action<bool> callback)
		{
			return global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, "WORD_SELECT_CLEANUP_TITLE", "MSG_CHECK_REVERT_BEFORE_EDIT", "WORD_REVERT_BEFORE_EDIT", "WORD_CANCEL", () =>
			{
				global::CP.SystemUtility.SafeCallback(callback, true);
			}, null);
		}

		public static global::Sekai.CustomProfileCheckSaveDialog OpenCheckBackScreenDialog(global::System.Action<global::Sekai.CustomProfileCheckSaveDialog.SelectType> onClosed)
		{
			global::Sekai.CustomProfileCheckSaveDialog customProfileCheckSaveDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.CustomProfileCheckSaveDialog>(global::Sekai.DialogType.CustomProfileCheckSaveDialog, null);
			customProfileCheckSaveDialog.onClosed = onClosed;
			return customProfileCheckSaveDialog;
		}

		public static CustomProfileCheckDeleteDialog OpenCheckDeleteCardDialog(global::UnityEngine.Texture texture, global::System.Action onOk, global::System.Action onCancel)
		{
			CustomProfileCheckDeleteDialog customProfileCheckDeleteDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<CustomProfileCheckDeleteDialog>(global::Sekai.DialogType.CustomProfileCheckDeleteDialog, onOk, onCancel);
			customProfileCheckDeleteDialog.Setup(texture);
			return customProfileCheckDeleteDialog;
		}

		public static global::Sekai.Common1ButtonDialog OpenConnectionErrorDialog()
		{
			return OpenConnectionErrorDialog(null);
		}

		public static global::Sekai.Common1ButtonDialog OpenConnectionErrorDialog(global::System.Action onClickOk)
		{
			return global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, "WORD_API_ERROR", "MSG_NETWORK_CONNECTION_ERROR", "WORD_CLOSE", onClickOk);
		}

		public static global::Sekai.Common1ButtonDialog OpneMaxPlaceContentCountDialog(global::System.Action onOk)
		{
			return global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, "WORD_ERROR", "MSG_MAX_PLACE_COUNT", "WORD_CLOSE", onOk);
		}

		public static global::Sekai.Common1ButtonDialog OpenCollectionUseLimitDialog(global::System.Action onOk)
		{
			return global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonMediumDialog, "WORD_CUSTOM_PROFILE_COLLECTION_ALERT_TITLE", "MSG_CUSTOM_PROFILE_COLLECTION_ALERT", "WORD_OK", onOk);
		}

		public static void AddScreenSelectTemplate(ProfileTemplateLayoutData templateData, global::System.Action<global::Sekai.CustomProfile.ProfileCardData> onSelect)
		{
			global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<SelectProfileTemplateWindowDialog>(null, null, allowCloseExternal: true, global::Sekai.DialogType.SelectProfileTemplateWindowDialog).Setup(templateData, onSelect);
		}

		public static string GetFont(int id)
		{
			string result = string.Empty;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileFont.ContainsKey(id))
			{
				result = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileFont[id].fontName;
			}
			return result;
		}

		public static string[] GetFont()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			foreach (MasterFont value in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileFont.Values)
			{
				list.Add(value.fontName);
			}
			return list.ToArray();
		}

		public static string GetFontName(int id)
		{
			return GetFontName()[id];
		}

		public static string[] GetFontName()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			foreach (MasterFont value in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileFont.Values)
			{
				list.Add(value.name);
			}
			return list.ToArray();
		}

		public static global::Sekai.CustomProfileColorPickerSubWindow OpenColorPicker(global::System.Action<global::UnityEngine.Color> onSelectColor, string titleKey, int selectedColorId)
		{
			global::Sekai.CustomProfileColorPickerSubWindow customProfileColorPickerSubWindow = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.CustomProfileColorPickerSubWindow>(null, null, allowCloseExternal: true, global::Sekai.DialogType.CustomProfileColorPickerSubWindow);
			string title = global::Sekai.WordingManager.Get(titleKey);
			global::System.Collections.Generic.List<string> list = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileTextColors
				orderby x.Value.seq
				select x.Value.colorCode).ToList();
			global::System.Collections.Generic.List<global::UnityEngine.Color> colors = new global::System.Collections.Generic.List<global::UnityEngine.Color>();
			list.ForEach((string x) =>
			{
				colors.Add(global::Sekai.ColorUtility.Create(x));
			});
			customProfileColorPickerSubWindow.Setup(selectedColor: GetColorFromColorId(selectedColorId), colorList: colors.ToArray(), onSelect: onSelectColor, title: title);
			return customProfileColorPickerSubWindow;
		}

		public static global::Sekai.CustomProfileFontSelectorSubWindow OpenFontSelector(global::System.Action<global::Sekai.CustomProfile.MasterFont> onSelectFont, int selectedFontId)
		{
			global::Sekai.CustomProfileFontSelectorSubWindow customProfileFontSelectorSubWindow = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.CustomProfileFontSelectorSubWindow>(null, null, allowCloseExternal: true, global::Sekai.DialogType.CustomProfileFontSelectorSubWindow);
			customProfileFontSelectorSubWindow.Setup(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileFont.Values.OrderBy((MasterFont x) => x.id).ToList(), onSelectFont, selectedFontId);
			return customProfileFontSelectorSubWindow;
		}

		public static MasterTextColor GetMasterColorFromColorCode(string colorCode)
		{
			int length = colorCode.Length;
			string lower = ((length >= 8) ? colorCode.Remove(length + -2, 2) : colorCode).ToLower();
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileTextColors.Values.ToList().Find((MasterTextColor x) => x.colorCode == lower);
		}

		public static MasterTextColor GetMasterColorFromColorId(int colorId)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileTextColors.TryGetValue(colorId, out var value))
			{
				return value;
			}
			MasterTextColor[] array = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileTextColors.Values.ToArray();
			if (array.Length == 0)
			{
				return value;
			}
			return array[0];
		}

		public static global::UnityEngine.Color GetColorFromColorId(int colorId)
		{
			return global::Sekai.ColorUtility.Create(GetMasterColorFromColorId(colorId).colorCode);
		}

		public static global::System.Collections.Generic.List<global::Sekai.HonorUtility.ViewData> GetSelectableUserHonor()
		{
			global::System.Collections.Generic.List<global::Sekai.HonorUtility.ViewData> list = new global::System.Collections.Generic.List<global::Sekai.HonorUtility.ViewData>();
			foreach (global::Sekai.UserHonor value in global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userHonors.Values)
			{
				global::Sekai.MasterHonor masterHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(value.honorId);
				if (masterHonor == null)
				{
					list = null;
					break;
				}
				global::Sekai.HonorUtility.ViewData viewData = new global::Sekai.HonorUtility.ViewData(masterHonor);
				if (viewData.HonorGroup.honorType == "birthday" && list.Any((global::Sekai.HonorUtility.ViewData x) =>
				{
					global::Sekai.MasterHonorGroup honorGroup = x.HonorGroup;
					global::Sekai.MasterHonorGroup honorGroup2 = viewData.HonorGroup;
					return honorGroup.id == honorGroup2.id;
				}))
				{
					if (list.Where((global::Sekai.HonorUtility.ViewData x) =>
					{
						global::Sekai.MasterHonorGroup honorGroup = x.HonorGroup;
						global::Sekai.MasterHonorGroup honorGroup2 = viewData.HonorGroup;
						return honorGroup.id == honorGroup2.id;
					}).Any((global::Sekai.HonorUtility.ViewData x) =>
					{
						if (x.GetHonorRarity() < viewData.GetHonorRarity())
						{
							return true;
						}
						if (x.GetHonorRarity() == viewData.GetHonorRarity())
						{
							global::Sekai.UserHonor userData = x.UserData;
							global::Sekai.UserHonor userData2 = viewData.UserData;
							return userData.level <= userData2.level;
						}
						return false;
					}))
					{
						int num = list.RemoveAll((global::Sekai.HonorUtility.ViewData x) =>
						{
							global::Sekai.MasterHonorGroup honorGroup = x.HonorGroup;
							global::Sekai.MasterHonorGroup honorGroup2 = viewData.HonorGroup;
							return honorGroup.id == honorGroup2.id;
						});
						list.Add(viewData);
					}
				}
				else
				{
					list.Add(viewData);
				}
			}
			return list;
		}

		public static void SetFont(global::TMPro.TextMeshProUGUI textMeshPro, int fontId)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileFont.ContainsKey(fontId))
			{
				textMeshPro.font = global::Sekai.CPEditor.CPServer.LoadFont(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileFont[fontId].fontName);
			}
			else
			{
				global::CP.LogUtility.LogError("指定IDのフォントがないです");
			}
		}

		public static global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.UserCustomProfileResource> GetValidateRemainCollectionResources(global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> collectionResources, global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> placedContents)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.UserCustomProfileResource> dictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.UserCustomProfileResource>(collectionResources.Count);
			if (collectionResources.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					dictionary.Add(collectionResources[num].customProfileResourceId, new UserCustomProfileResource(collectionResources[num]));
					if (num + 1 >= collectionResources.Count)
					{
						break;
					}
					num++;
				}
			}
			if (placedContents.Count >= 1)
			{
				int num2 = 0;
				while (true)
				{
					ProfileContentViewBase profileContentViewBase = placedContents[num2];
					if (profileContentViewBase.Type == ContentType.Collection && profileContentViewBase.IsValid && profileContentViewBase != null)
					{
						int key = ((profileContentViewBase is ImageContentView) ? (profileContentViewBase as ImageContentView).DataId : ((profileContentViewBase is CollectionCustomPrefabContentView) ? (profileContentViewBase as CollectionCustomPrefabContentView).CollectionData.id : 0));
						if (dictionary.ContainsKey(key))
						{
							UserCustomProfileResource userCustomProfileResource = dictionary[key];
							userCustomProfileResource.quantity += -1;
						}
					}
					if (num2 + 1 >= placedContents.Count)
					{
						break;
					}
					num2++;
				}
				return dictionary;
			}
			return dictionary;
		}

		public static global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.UserCustomProfileResource> GetValidateRemainCollectionResources(global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> collectionResources, global::System.Collections.Generic.List<global::Sekai.CustomProfile.CollectionData> collections)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.UserCustomProfileResource> dictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.UserCustomProfileResource>(collectionResources.Count);
			if (collectionResources.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					ResourceType resourceType = collectionResources[num].ResourceType;
					int customProfileResourceId = collectionResources[num].customProfileResourceId;
					if (resourceType == ResourceType.collection)
					{
						dictionary.Add(customProfileResourceId, new UserCustomProfileResource(collectionResources[num]));
					}
					else
					{
						global::CP.LogUtility.LogError($"コレクションリソースではないリソースが含まれています。{customProfileResourceId},{collectionResources[num].ResourceType}");
					}
					if (num + 1 >= collectionResources.Count)
					{
						break;
					}
					num++;
				}
			}
			if (collections.Count >= 1)
			{
				int num2 = 0;
				while (true)
				{
					CollectionData collectionData = collections[num2];
					// SekaiCP: a card from the other server may hold one this server has not got.
					if (collectionData != null && dictionary.TryGetValue(collectionData.id, out UserCustomProfileResource userCustomProfileResource))
					{
						userCustomProfileResource.quantity += -1;
					}
					if (num2 + 1 >= collections.Count)
					{
						break;
					}
					num2++;
				}
				return dictionary;
			}
			return dictionary;
		}

		public static global::System.Collections.IEnumerator GetCacheOrDownloadProfileThumbnailTexture(string imagePath, global::System.Action<global::UnityEngine.Texture2D> callback)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			string filePath = CacheDirectoryPath + "/" + imagePath;
			string path = filePath;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
			string directoryName = global::System.IO.Path.GetDirectoryName(path);
			if (!global::System.IO.Directory.Exists(directoryName))
			{
				global::System.IO.Directory.CreateDirectory(directoryName);
			}
			global::UnityEngine.Texture2D texture = null;
			if (global::System.IO.File.Exists(filePath))
			{
				byte[] data = global::System.IO.File.ReadAllBytes(filePath);
				texture = new global::UnityEngine.Texture2D(1, 1);
				texture.LoadImage(data);
				texture.Apply();
			}
			else
			{
				using global::CP.UnityWebRequestClient client = new global::CP.UnityWebRequestClient();
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				string text = BuildCardThumbnailAccessUrl(imagePath);
				global::UnityEngine.Networking.UnityWebRequest.ClearCookieCache(new global::System.Uri(text));
				client.Get(text, new global::UnityEngine.Networking.DownloadHandlerTexture());
				client.SendRequest();
				yield return client.WaitForResponse();
				global::CP.UnityWebRequestClient unityWebRequestClient = client;
				global::CP.HttpResult resultInfo = unityWebRequestClient.ResultInfo;
				if (resultInfo.HttpStatus == global::CP.HttpResult.Status.Success)
				{
					texture = unityWebRequestClient.ResponseTexture;
				}
				else
				{
					global::CP.LogUtility.LogError($"Download image failed because of [{resultInfo.StatusCode}]: {client.ResultInfo.ErrorMessage}");
				}
				global::UnityEngine.WaitForEndOfFrame waitForEndOfFrame = new global::UnityEngine.WaitForEndOfFrame();
				global::UnityEngine.Texture2D saveBuffer = new global::UnityEngine.Texture2D(texture.width, texture.height);
				saveBuffer.SetPixels32(texture.GetPixels32());
				saveBuffer.Apply();
				yield return waitForEndOfFrame;
				global::System.IO.File.WriteAllBytes(filePath, saveBuffer.EncodeToPNG());
				yield return waitForEndOfFrame;
				UnityEngine.Object.DestroyImmediate(saveBuffer);
				yield return waitForEndOfFrame;
			}
			callback(texture);
		}

		public static void CleanThumbnailCache()
		{
			if (global::System.IO.Directory.Exists(CacheDirectoryPath))
			{
				global::System.IO.Directory.Delete(CacheDirectoryPath, recursive: true);
			}
		}

		public static void DeleteThumbnailCache(string imagePath)
		{
			string path = CacheDirectoryPath + "/" + imagePath;
			if (global::System.IO.File.Exists(path))
			{
				global::System.IO.File.Delete(path);
			}
		}

		public static int GetOmikujiCountOf(int omikujiGroupId)
		{
			global::Sekai.LotteryGame.UserOmikuji[] omikujis = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.omikujis;
			int num = 4;
			long num2 = 4L;
			int num3 = 0;
			while (num + -4 < omikujis.Length)
			{
				global::Sekai.LotteryGame.UserOmikuji[] omikujis2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.omikujis;
				if ((uint)(num + -4) >= (uint)omikujis2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (omikujis2[(nint)(num2 + -4L)].omikujiGroupId == omikujiGroupId)
				{
					global::Sekai.LotteryGame.UserOmikuji[] omikujis3 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.omikujis;
					if ((uint)(num + -4) >= (uint)omikujis3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num3 = omikujis3[(nint)(num2 + -4L)].drawCount + num3;
				}
				omikujis = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.omikujis;
				num++;
				num2++;
			}
			return num3;
		}

		public static void OpenSelectOmikujiDaialog(global::System.Collections.Generic.List<global::Sekai.LotteryGame.UserOmikuji> omikujis, global::System.Action<global::Sekai.LotteryGame.MasterOmikuji> onSelected, global::System.Action onCancel)
		{
			global::Sekai.LotteryGame.SelectOmikujiRarityDialog selectOmikujiRarityDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.LotteryGame.SelectOmikujiRarityDialog>(global::Sekai.DialogType.SelectOmikujiRarityDialog, "WORD_SELECT_COLLECTION", string.Empty, "WORD_CANCEL", onCancel);
			selectOmikujiRarityDialog.OnSelected.AddListener(onSelected.Invoke);
			global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::System.Collections.Generic.List<global::Sekai.LotteryGame.UserOmikuji>> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::System.Collections.Generic.List<global::Sekai.LotteryGame.UserOmikuji>>(7);
			if (omikujis.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					global::Sekai.LotteryGame.MasterOmikuji masterOmikuji = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterOmikuji(omikujis[num].omikujiId);
					if (!dictionary.ContainsKey(masterOmikuji.UnitType))
					{
						dictionary.Add(masterOmikuji.UnitType, new global::System.Collections.Generic.List<global::Sekai.LotteryGame.UserOmikuji>(omikujis.Count));
					}
					dictionary[masterOmikuji.UnitType].Add(omikujis[num]);
					if (num + 1 >= omikujis.Count)
					{
						break;
					}
					num++;
				}
				selectOmikujiRarityDialog.Refresh(dictionary);
			}
			else
			{
				selectOmikujiRarityDialog.Refresh(dictionary);
			}
		}

		public static global::Sekai.UserMusicResult[] ExcludeLimitedTimeMusic(global::Sekai.UserMusicResult[] result)
		{
			global::Sekai.ApiData.MasterLimitedTimeMusic[] limitedTimeMusics = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMasterLimitedTimeMusics();
			return result.Where((global::Sekai.UserMusicResult x) => !limitedTimeMusics.Any((global::Sekai.ApiData.MasterLimitedTimeMusic limitedTimeMusic) =>
			{
				global::Sekai.UserMusicResult userMusicResult = x;
				return limitedTimeMusic.musicId == userMusicResult.musicId;
			})).ToArray();
		}

		public static void OpenCantCopyCardSetDialog()
		{
			global::Sekai.Common1ButtonDialog common1ButtonDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, "MSG_CANT_COPY_CARD_SET", "WORD_CLOSE", null);
		}

		public static bool IsCollectionSufficientForSave(int selectedProfileId, ProfileCardData cardData)
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.CustomProfile.UserCustomProfileResource>> list = (from x in GetValidateRemainCollectionResources(GetAllHasResourceUserData(ResourceType.collection, selectedProfileId), cardData.collections)
				where (uint)x.Value.quantity >> 31 != 0
				select x).ToList();
			int count = list.Count;
			if (count >= 1)
			{
				OpenNeedCollectionDialog(list);
			}
			return count < 1;
		}

		public static void OpenNeedCollectionDialog(global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.CustomProfile.UserCustomProfileResource>> remainResources)
		{
			global::Sekai.ResourceShortageDialog resourceShortageDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.ResourceShortageDialog>(global::Sekai.DialogType.ResourceShortageDialog, null);
			global::Sekai.ResourceShortageDialogCell.CellData[] array = new global::Sekai.ResourceShortageDialogCell.CellData[remainResources.Count];
			if (remainResources.Count >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					remainResources[num].Deconstruct(out var _, out var value);
					global::Sekai.ResourceShortageDialogCell.CellData cellData = new global::Sekai.ResourceShortageDialogCell.CellData(new global::Sekai.UserResource(value.customProfileResourceId, Sekai.Constants.ResourceType.custom_profile_collection_resource, 0, 0), value.quantity);
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (cellData != null && !(cellData is global::Sekai.ResourceShortageDialogCell.CellData))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[(nint)num2] = cellData;
					if (num2 + 1L >= remainResources.Count)
					{
						break;
					}
					num++;
					num2++;
				}
				resourceShortageDialog.Setup(array);
				resourceShortageDialog.SetCollectionShortageText();
			}
			else
			{
				resourceShortageDialog.Setup(array);
				resourceShortageDialog.SetCollectionShortageText();
			}
		}

		public static void OpenCopyProfileCardDialog(string profileName, global::UnityEngine.Texture texture, global::System.Action onOk)
		{
			global::Sekai.CopyProfileCardDialog copyProfileCardDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.CopyProfileCardDialog>(global::Sekai.DialogType.CopyProfileCardDialog, null, "WORD_COPY", "WORD_CANCEL", onOk, null);
			copyProfileCardDialog.SetMessageBodyText(global::Sekai.WordingManager.GetFormat("MSG_COPY_CARD_CONFIRMATION", profileName));
			copyProfileCardDialog.Setup(texture);
		}
	}
}
