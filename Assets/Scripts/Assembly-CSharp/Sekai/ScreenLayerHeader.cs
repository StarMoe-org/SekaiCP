using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Beebyte.Obfuscator;
using CP;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerHeader : ScreenLayer
	{
		public sealed class BoostData : BootArgBase, global::System.IDisposable
		{
			public global::System.Action OnSelectedMenu { get; private set; }

			public BoostData(global::System.Action onSelectedMenu)
			{
				OnSelectedMenu = onSelectedMenu;
			}

			public void Dispose()
			{
				OnSelectedMenu = null;
			}
		}

		private enum DisplayState
		{
			Unknown,
			Show,
			Hide,
			Swap
		}

		public enum MenuStateType
		{
			Wait,
			Open,
			Cancel
		}

		[global::System.SerializableAttribute]
		public class BoostConfigData
		{
			public readonly int BOOST_AUTO_RECOVER_MAX;

			public readonly int BOOST_HAVE_MAX;

			public BoostConfigData()
			{
				BOOST_AUTO_RECOVER_MAX = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetBoostAutoRecoverMax();
				BOOST_HAVE_MAX = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("boost_max_count");
			}
		}

		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Action _003C_003E9__164_1;

			public static global::System.Action _003C_003E9__164_3;

			internal void _003COnClickBlockListButton_003Eb__164_1()
			{
			}

			internal void _003COnClickBlockListButton_003Eb__164_3()
			{
			}
		}

		private global::UnityEngine.Vector3 screenDisplayHidePosition;

		private bool cachedScreenDisplayHidePosition;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh rankText;

		[global::UnityEngine.SerializeField]
		private UIPartsGaugeExp rankExpGauge;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh liveBoostText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject liveBoostRecoverCountObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh liveBoostRecoverCountText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh currencyText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh currencyPaidText;

		[global::UnityEngine.SerializeField]
		private TweenPosition playerInfoTween;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup backUIScreenCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton backUIScreenButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup menuButtonCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup screenNameCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage screenNameImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText screenSubNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage iconRankImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject playerInfoCover;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject rankRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject currencyRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject currencyPaidRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject liveBoostRoot;

		[global::UnityEngine.SerializeField]
		private EventItemHeaderExtension eventItemHeader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton menuButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _menuButtonPadding;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject menuBadge;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton liveBoostButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton currencyButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage iconJewelImage;

		[global::UnityEngine.SerializeField]
		private BlockListButton blockListButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton communityReportButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton idCopyButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup optionButtonFadeRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _playerRankButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonBalloon _nextPlayerRankExpBalloon;

		private IScreenInOutAnim screenInOutAnim;

		public static BoostConfigData boostConfigData;

		private DisplayState screenDisplayState;

		private DisplayState backUIScreenDisplayState;

		private DisplayState menuButtonDisplayState;

		private DisplayState screenNameDisplayState;

		private DisplayState playerInfoDisplayState;

		private HeaderCategory currentHeaderCategory = HeaderCategory.Default;

		private global::System.Action<global::Sekai.HeaderCategory> swapCurrentHeaderAction;

		private HeaderExtensionBase currentHeaderExtension;

		public global::System.Action OnClickHeaderAction;

		public global::System.Func<global::Sekai.ScreenLayerHeader.MenuStateType> OnClickMenu;

		private bool enableButton;

		private int boostAutoRecoverMax;

		private BoostData _boostData;

		public HeaderCategory CurrentHeaderCategory => currentHeaderCategory;

		public MenuStateType MenuState { get; set; } = MenuStateType.Open;

		public global::Sekai.UI.CustomButton LiveBoostButton => liveBoostButton;

		public global::System.Action<global::Sekai.BlockListButton.BlockStatus> OnChangeBlockListEvent { get; set; }

		public bool EnableMenuButton
		{
			get
			{
				return menuButton.enabled;
			}
			set
			{
				menuButton.enabled = value;
			}
		}

		public bool IsMenuButtonShown => menuButtonDisplayState == DisplayState.Show;

		public bool EnableBackUIScreen
		{
			get
			{
				return backUIScreenButton.enabled;
			}
			set
			{
				backUIScreenButton.enabled = value;
			}
		}

		public bool EnableButton
		{
			get
			{
				return enableButton;
			}
			set
			{
				global::Sekai.UI.CustomButton customButton = currencyButton;
				global::Sekai.UI.CustomButton customButton2 = menuButton;
				global::Sekai.UI.CustomButton customButton3 = liveBoostButton;
				customButton.enabled = value;
				customButton3.enabled = value;
				customButton2.enabled = value;
				enableButton = value;
			}
		}

		public bool EnableLiveBoostButton
		{
			get
			{
				return liveBoostButton.enabled;
			}
			set
			{
				liveBoostButton.enabled = value;
			}
		}

		public bool EnableCurrencyButton
		{
			get
			{
				return currencyButton.enabled;
			}
			set
			{
				currencyButton.enabled = value;
			}
		}

		public bool AutoUpdateRankEnabled { get; set; }

		public global::UnityEngine.RectTransform RankIconRectTransform => iconRankImage.rectTransform;

		public global::UnityEngine.RectTransform JewelIconRectTransform => iconJewelImage.rectTransform;

		protected override void OnBoot(BootArgBase bootArg)
		{
			if (bootArg != null)
			{
				_boostData = bootArg as BoostData;
				BoostData boostData = bootArg as BoostData;
			}
			else
			{
				_boostData = null;
			}
			AutoUpdateRankEnabled = true;
			ScreenBootDone();
			boostConfigData = new BoostConfigData();
		}

		protected override void OnInitComponent()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance is null)
			{
				throw new global::System.NullReferenceException();
			}
			UpdatePlayerInfo();
			currentHeaderExtension?.UpdateInfo();
			HideBackUIScreen();
			// SekaiCP: nothing behind the menu's notification mark.
			if (menuBadge != null)
			{
				menuBadge.SetActive(value: false);
			}
			SetupOnUpdateUserDataCallBack();
			SetActivePlayerInfoHeader((HeaderCategory)0);
			ScreenManager.Instance.BackKeyChecker.BackButton = backUIScreenButton;
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.OnUpdateUserInformation -= OnUpdateUserData;
		}

		protected override void OnExited()
		{
			ScreenManager.Instance.BackKeyChecker.BackButton = null;
		}

		protected override void OnExitScene()
		{
		}

		private void OnUpdateUserData(UserInformationModel information)
		{
			UpdatePlayerInfo();
			currentHeaderExtension?.UpdateInfo();
		}

		public void ShowScreen(bool isAnim = true)
		{
			if (screenDisplayState == DisplayState.Show)
			{
				return;
			}
			screenDisplayState = DisplayState.Show;
			if (isAnim)
			{
				if (!screenData.EnableTapScreenAnimation)
				{
					ScreenManager.Instance.DisableTapScreen(this);
				}
				PlayShowAnimation();
			}
			else
			{
				OnFinishShowAnim();
				screenRootObject.transform.localPosition = global::UnityEngine.Vector3.zero;
			}
		}

		public void ShowScreenImmediate()
		{
			ShowScreen(isAnim: false);
			global::UnityEngine.CanvasGroup component = screenRootObject.GetComponent<global::UnityEngine.CanvasGroup>();
			if (component != null)
			{
				component.blocksRaycasts = true;
			}
		}

		public void SetActivePlayerInfoHeader(HeaderCategory category)
		{
			currentHeaderCategory = category;
			if ((((uint)category >> 8) & 1) << 8 == 0)
			{
				HideMenuButton(isAnim: false);
			}
			else
			{
				ShowMenuButton(isAnim: false);
			}
			rankRoot.SetActive((category & HeaderCategory.Rank) != 0);
			currencyRoot.SetActive((((uint)category >> 1) & 1) != 0);
			currencyPaidRoot.SetActive((((uint)category >> 10) & 1) != 0);
			liveBoostRoot.SetActive((((uint)category >> 2) & 1) != 0);
			eventItemHeader.gameObject.SetActive((((uint)category >> 6) & 1) != 0);
		}

		private void PlayShowAnimation()
		{
			DestroyScreenInOutAnimation();
			CacheScreenDisplayHidePosition();
			screenInOutAnim = CreateSlideInOutAnimation(screenDisplayHidePosition, global::UnityEngine.Vector3.zero);
			screenInOutAnim.Play(OnFinishShowAnim);
		}

		private void CacheScreenDisplayHidePosition()
		{
			if (!cachedScreenDisplayHidePosition)
			{
				cachedScreenDisplayHidePosition = true;
				float y = ScreenManager.Instance.ContentSize.y;
				screenDisplayHidePosition = new global::UnityEngine.Vector3
				{
					y = y * 1.2f * 0.25f
				};
			}
		}

		private void OnFinishShowAnim()
		{
			DestroyScreenInOutAnimation();
			if (!screenData.EnableTapScreenAnimation)
			{
				ScreenManager.Instance.EnableTapScreen(this);
			}
		}

		private IScreenInOutAnim CreateSlideInOutAnimation(global::UnityEngine.Vector3 start, global::UnityEngine.Vector3 target)
		{
			ScreenSlideInOut screenSlideInOut = screenRootObject.AddComponent<ScreenSlideInOut>();
			screenSlideInOut.Setup(screenRootObject);
			screenSlideInOut.SetVector(start, target);
			return screenSlideInOut;
		}

		private void DestroyScreenInOutAnimation()
		{
			IScreenInOutAnim screenInOutAnim = this.screenInOutAnim;
			if (screenInOutAnim == null)
			{
				return;
			}
			screenInOutAnim.Destory();
			IScreenInOutAnim screenInOutAnim2 = this.screenInOutAnim;
			if (screenInOutAnim2 != null)
			{
				bool flag = screenInOutAnim2 is ScreenInOutAnimBase;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
				ScreenInOutAnimBase screenInOutAnimBase = screenInOutAnim2 as ScreenInOutAnimBase;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
			}
			UnityEngine.Object.Destroy(screenInOutAnim2 as ScreenInOutAnimBase);
			this.screenInOutAnim = null;
		}

		public void HideScreen(bool isAnim = true)
		{
			if (screenDisplayState == DisplayState.Hide)
			{
				return;
			}
			screenDisplayState = DisplayState.Hide;
			if (isAnim)
			{
				if (!screenData.EnableTapScreenAnimation)
				{
					ScreenManager.Instance.DisableTapScreen(this);
				}
				PlayHideAnimation();
			}
			else
			{
				OnFinishHideAnim();
				CacheScreenDisplayHidePosition();
				screenRootObject.transform.localPosition = screenDisplayHidePosition;
			}
		}

		private void PlayHideAnimation()
		{
			DestroyScreenInOutAnimation();
			CacheScreenDisplayHidePosition();
			screenInOutAnim = CreateSlideInOutAnimation(screenRootObject.transform.localPosition, screenDisplayHidePosition);
			screenInOutAnim.Play(OnFinishHideAnim);
		}

		private void OnFinishHideAnim()
		{
			if (!screenData.EnableTapScreenAnimation)
			{
				ScreenManager.Instance.EnableTapScreen(this);
			}
			DestroyScreenInOutAnimation();
		}

		private void UpdateDisplay()
		{
			UpdatePlayerInfo();
			currentHeaderExtension?.UpdateInfo();
		}

		public void UpdatePlayerInfo()
		{
			UpdateExp();
			UpdateLiveBoostText();
			bool flag = UpdateLiveBoostCount();
			currencyText.SetText(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.chargedCurrency.Total.ToString());
			currencyPaidText.SetText(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.chargedCurrency.paid.ToString());
		}

		public void UpdateExp()
		{
			if (AutoUpdateRankEnabled)
			{
				SetRankInfo(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.rank, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.totalExp);
			}
		}

		public void SetRankInfo(int rank, int totalExp, bool enabledPlayerRankExpButton = true)
		{
			global::Sekai.UI.CustomTextMesh customTextMesh = rankText;
			int num = rank;
			customTextMesh.SetText(num.ToString());
			int lvMax = LevelUtility.GetLvMax("user");
			int needsLvUpExp = LevelUtility.GetNeedsLvUpExp("user", (num + 1 < 1) ? 1 : ((num + 1 <= lvMax) ? (num + 1) : lvMax));
			rankExpGauge.Setup(expNeedNowLv: LevelUtility.GetNeedsLvUpExp("user", num), lvNow: num, lvMax: lvMax, afterTotalExp: totalExp, expNeedNextLv: needsLvUpExp);
			SetupShowPlayerRankExpBalloonButton(num, lvMax, needsLvUpExp, totalExp, enabledPlayerRankExpButton);
		}

		private void SetupShowPlayerRankExpBalloonButton(int rank, int rankMax, int expNeedNextLv, int playerTotalExp, bool enabledPlayerRankExpButton)
		{
			_playerRankButton.interactable = enabledPlayerRankExpButton;
			string text = ((rank != rankMax) ? string.Format(WordingManager.Get("MSG_NEXT_PLAYER_EXP"), expNeedNextLv - playerTotalExp) : WordingManager.Get("MSG_NEXT_PLAYER_EXP_MAX"));
			_nextPlayerRankExpBalloon.Initialize();
			_playerRankButton.RemoveAllAndAddListener(() =>
			{
				_nextPlayerRankExpBalloon.Setup(text);
			});
		}

		public void HidePlayerRankExpBalloon()
		{
			_nextPlayerRankExpBalloon.Hide();
		}

		public void SetJewelInfo(int jewel)
		{
			currencyText.SetText(((int)jewel).ToString());
		}

		public void UpdateLiveBoost()
		{
			UpdateLiveBoostText();
			UpdateLiveBoostCount();
		}

		private void UpdateLiveBoostText()
		{
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetBoostAutoRecoverMax();
			int currentBoost = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentBoost;
			global::Sekai.UI.CustomTextMesh customTextMesh = liveBoostText;
			object arg;
			object arg2;
			string format;
			if (currentBoost > num)
			{
				arg = currentBoost;
				arg2 = num;
				format = "<color=#ff5599>{0}</color>/{1}";
			}
			else
			{
				arg = currentBoost;
				arg2 = num;
				format = "{0}/{1}";
			}
			customTextMesh.SetText(string.Format(format, arg, arg2));
		}

		private bool UpdateLiveBoostCount()
		{
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetBoostAutoRecoverMax();
			UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			global::UnityEngine.GameObject gameObject = liveBoostRecoverCountObj;
			int currentBoost = instance.CurrentBoost;
			if (currentBoost < num != gameObject.activeSelf)
			{
				liveBoostRecoverCountObj.SetActive(currentBoost < num);
			}
			if (currentBoost < num)
			{
				ulong recoveryAt = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.boost.recoveryAt;
				int current = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.boost.current;
				int masterConfigToInt = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("boost_recovery_second");
				long currentTimestamp = TimeUtility.GetCurrentTimestamp();
				long num2 = masterConfigToInt * 1000L + (long)recoveryAt - TimeUtility.GetCurrentTimestamp();
				global::Sekai.UI.CustomTextMesh customTextMesh = liveBoostRecoverCountText;
				long num3 = num2;
				long num4 = currentTimestamp - (long)recoveryAt;
				long num5 = masterConfigToInt * 1000L;
				long num6 = num4;
				long num7 = num3 + (int)((num5 switch
				{
					0L => 0L, 
					-1L => -num6, 
					_ => num6 / num5, 
				}) & 0xFFFFFFFFL) * (masterConfigToInt * 1000L);
				long num8 = num2;
				long num9 = currentTimestamp - (long)recoveryAt;
				long num10 = masterConfigToInt * 1000L;
				long num11 = num9;
				long num12 = num8 + (int)((num10 switch
				{
					0L => 0L, 
					-1L => -num11, 
					_ => num11 / num10, 
				}) & 0xFFFFFFFFL) * (masterConfigToInt * 1000L);
				long num13 = masterConfigToInt * 1000L;
				long num14 = num12;
				object arg = (num7 - num13 switch
				{
					0L => 0L, 
					-1L => -num14, 
					_ => num14 / num13, 
				} * (masterConfigToInt * 1000L)) / 60000L;
				long num15 = num2;
				long num16 = currentTimestamp - (long)recoveryAt;
				long num17 = masterConfigToInt * 1000L;
				long num18 = num16;
				long num19 = num15 + (int)((num17 switch
				{
					0L => 0L, 
					-1L => -num18, 
					_ => num18 / num17, 
				}) & 0xFFFFFFFFL) * (masterConfigToInt * 1000L);
				long num20 = num2;
				long num21 = currentTimestamp - (long)recoveryAt;
				long num22 = masterConfigToInt * 1000L;
				long num23 = num21;
				long num24 = num20 + (int)((num22 switch
				{
					0L => 0L, 
					-1L => -num23, 
					_ => num23 / num22, 
				}) & 0xFFFFFFFFL) * (masterConfigToInt * 1000L);
				long num25 = masterConfigToInt * 1000L;
				long num26 = num24;
				uint num27 = (uint)(((num19 - num25 switch
				{
					0L => 0L, 
					-1L => -num26, 
					_ => num26 / num25, 
				} * (masterConfigToInt * 1000L)) / 1000L) & 0xFFFFFFFFL);
				long num28 = num2;
				long num29 = currentTimestamp - (long)recoveryAt;
				long num30 = masterConfigToInt * 1000L;
				long num31 = num29;
				long num32 = num28 + (int)((num30 switch
				{
					0L => 0L, 
					-1L => -num31, 
					_ => num31 / num30, 
				}) & 0xFFFFFFFFL) * (masterConfigToInt * 1000L);
				long num33 = num2;
				long num34 = currentTimestamp - (long)recoveryAt;
				long num35 = masterConfigToInt * 1000L;
				long num36 = num34;
				long num37 = num33 + (int)((num35 switch
				{
					0L => 0L, 
					-1L => -num36, 
					_ => num36 / num35, 
				}) & 0xFFFFFFFFL) * (masterConfigToInt * 1000L);
				long num38 = masterConfigToInt * 1000L;
				long num39 = num37;
				uint num40 = (uint)((ulong)((int)(((num32 - num38 switch
				{
					0L => 0L, 
					-1L => -num39, 
					_ => num39 / num38, 
				} * (masterConfigToInt * 1000L)) / 1000L) & 0xFFFFFFFFL) * -2004318071L) >> 32);
				long num41 = num2;
				long num42 = currentTimestamp - (long)recoveryAt;
				long num43 = masterConfigToInt * 1000L;
				long num44 = num42;
				long num45 = num41 + (int)((num43 switch
				{
					0L => 0L, 
					-1L => -num44, 
					_ => num44 / num43, 
				}) & 0xFFFFFFFFL) * (masterConfigToInt * 1000L);
				long num46 = num2;
				long num47 = currentTimestamp - (long)recoveryAt;
				long num48 = masterConfigToInt * 1000L;
				long num49 = num47;
				long num50 = num46 + (int)((num48 switch
				{
					0L => 0L, 
					-1L => -num49, 
					_ => num49 / num48, 
				}) & 0xFFFFFFFFL) * (masterConfigToInt * 1000L);
				long num51 = masterConfigToInt * 1000L;
				long num52 = num50;
				int num53 = (int)((uint)((int)num40 + (int)(((num45 - num51 switch
				{
					0L => 0L, 
					-1L => -num52, 
					_ => num52 / num51, 
				} * (masterConfigToInt * 1000L)) / 1000L) & 0xFFFFFFFFL)) >> 5 << 5) >> 5;
				long num54 = num2;
				long num55 = currentTimestamp - (long)recoveryAt;
				long num56 = masterConfigToInt * 1000L;
				long num57 = num55;
				long num58 = num54 + (int)((num56 switch
				{
					0L => 0L, 
					-1L => -num57, 
					_ => num57 / num56, 
				}) & 0xFFFFFFFFL) * (masterConfigToInt * 1000L);
				long num59 = num2;
				long num60 = currentTimestamp - (long)recoveryAt;
				long num61 = masterConfigToInt * 1000L;
				long num62 = num60;
				long num63 = num59 + (int)((num61 switch
				{
					0L => 0L, 
					-1L => -num62, 
					_ => num62 / num61, 
				}) & 0xFFFFFFFFL) * (masterConfigToInt * 1000L);
				long num64 = masterConfigToInt * 1000L;
				long num65 = num63;
				uint num66 = (uint)((ulong)((int)(((num58 - num64 switch
				{
					0L => 0L, 
					-1L => -num65, 
					_ => num65 / num64, 
				} * (masterConfigToInt * 1000L)) / 1000L) & 0xFFFFFFFFL) * -2004318071L) >> 32);
				long num67 = num2;
				long num68 = currentTimestamp - (long)recoveryAt;
				long num69 = masterConfigToInt * 1000L;
				long num70 = num68;
				long num71 = num67 + (int)((num69 switch
				{
					0L => 0L, 
					-1L => -num70, 
					_ => num70 / num69, 
				}) & 0xFFFFFFFFL) * (masterConfigToInt * 1000L);
				long num72 = num2;
				long num73 = currentTimestamp - (long)recoveryAt;
				long num74 = masterConfigToInt * 1000L;
				long num75 = num73;
				long num76 = num72 + (int)((num74 switch
				{
					0L => 0L, 
					-1L => -num75, 
					_ => num75 / num74, 
				}) & 0xFFFFFFFFL) * (masterConfigToInt * 1000L);
				long num77 = masterConfigToInt * 1000L;
				long num78 = num76;
				customTextMesh.SetText(string.Format("{0:D2}:{1:D2}", arg, (long)((int)num27 - (num53 + (int)((uint)((int)num66 + (int)(((num71 - num77 switch
				{
					0L => 0L, 
					-1L => -num78, 
					_ => num78 / num77, 
				} * (masterConfigToInt * 1000L)) / 1000L) & 0xFFFFFFFFL)) >> 31)) * 60)));
				int currentBoost2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentBoost;
				int num79 = current;
				long num80 = currentTimestamp - (long)recoveryAt;
				long num81 = masterConfigToInt * 1000L;
				long num82 = num80;
				if (currentBoost2 < num79 + (int)((num81 switch
				{
					0L => 0L, 
					-1L => -num82, 
					_ => num82 / num81, 
				}) & 0xFFFFFFFFL))
				{
					UserDataManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
					instance2.CurrentBoost += 1;
					UpdateLiveBoostText();
					bool flag = UpdateLiveBoostCount();
					return true;
				}
			}
			if (num == boostAutoRecoverMax)
			{
				return false;
			}
			boostAutoRecoverMax = num;
			return true;
		}

		private void UpdateExtension()
		{
			currentHeaderExtension?.UpdateInfo();
		}

		public void ShowBackUIScreen(bool isAnim = true)
		{
			if (backUIScreenDisplayState == DisplayState.Show)
			{
				return;
			}
			global::UnityEngine.CanvasGroup canvasGroup = backUIScreenCanvasGroup;
			backUIScreenDisplayState = DisplayState.Show;
			canvasGroup.interactable = false;
			backUIScreenCanvasGroup.gameObject.SetActive(value: true);
			global::UnityEngine.CanvasGroup canvasGroup2 = backUIScreenCanvasGroup;
			if (isAnim)
			{
				AlphaCanvasGroup(canvasGroup2, 1f, () =>
				{
					backUIScreenCanvasGroup.interactable = true;
				});
			}
			else
			{
				KillAlphaCanvasGroupAnimation(canvasGroup2, callCompleteCallback: false);
				backUIScreenCanvasGroup.alpha = 1f;
				backUIScreenCanvasGroup.interactable = true;
			}
		}

		public void HideBackUIScreen(bool isAnim = true)
		{
			if (backUIScreenDisplayState == DisplayState.Hide)
			{
				return;
			}
			global::UnityEngine.CanvasGroup canvasGroup = backUIScreenCanvasGroup;
			backUIScreenDisplayState = DisplayState.Hide;
			canvasGroup.interactable = false;
			global::UnityEngine.CanvasGroup canvasGroup2 = backUIScreenCanvasGroup;
			if (isAnim)
			{
				AlphaCanvasGroup(canvasGroup2, 0f, () =>
				{
					backUIScreenCanvasGroup.gameObject.SetActive(value: false);
				});
			}
			else
			{
				KillAlphaCanvasGroupAnimation(canvasGroup2, callCompleteCallback: false);
				backUIScreenCanvasGroup.alpha = 0f;
				backUIScreenCanvasGroup.gameObject.SetActive(value: false);
			}
		}

		public void ShowMenuButton(bool isAnim = true)
		{
			if (menuButtonDisplayState == DisplayState.Show)
			{
				return;
			}
			global::UnityEngine.CanvasGroup canvasGroup = menuButtonCanvasGroup;
			menuButtonDisplayState = DisplayState.Show;
			canvasGroup.interactable = false;
			menuButtonCanvasGroup.gameObject.SetActive(value: true);
			_menuButtonPadding.gameObject.SetActive(value: true);
			global::UnityEngine.CanvasGroup canvasGroup2 = menuButtonCanvasGroup;
			if (isAnim)
			{
				AlphaCanvasGroup(canvasGroup2, 1f, () =>
				{
					menuButtonCanvasGroup.interactable = true;
				});
			}
			else
			{
				KillAlphaCanvasGroupAnimation(canvasGroup2, callCompleteCallback: false);
				menuButtonCanvasGroup.alpha = 1f;
				menuButtonCanvasGroup.interactable = true;
			}
		}

		public void HideMenuButton(bool isAnim = true)
		{
			if (menuButtonDisplayState == DisplayState.Hide)
			{
				return;
			}
			global::UnityEngine.CanvasGroup canvasGroup = menuButtonCanvasGroup;
			menuButtonDisplayState = DisplayState.Hide;
			canvasGroup.interactable = false;
			global::UnityEngine.CanvasGroup canvasGroup2 = menuButtonCanvasGroup;
			if (isAnim)
			{
				AlphaCanvasGroup(canvasGroup2, 0f, () =>
				{
					menuButtonCanvasGroup.gameObject.SetActive(value: false);
					_menuButtonPadding.gameObject.SetActive(value: false);
				});
			}
			else
			{
				KillAlphaCanvasGroupAnimation(canvasGroup2, callCompleteCallback: false);
				menuButtonCanvasGroup.alpha = 0f;
				menuButtonCanvasGroup.gameObject.SetActive(value: false);
				_menuButtonPadding.gameObject.SetActive(value: false);
			}
		}

		private void KillAlphaCanvasGroupAnimation(global::UnityEngine.CanvasGroup canvasGroup, bool callCompleteCallback)
		{
			global::DG.Tweening.DOTween.Kill(name + canvasGroup.name, callCompleteCallback);
		}

		private void AlphaCanvasGroup(global::UnityEngine.CanvasGroup canvasGroup, float endValue, global::DG.Tweening.TweenCallback onComplete = null)
		{
			string id = name + canvasGroup.name;
			KillAlphaCanvasGroupAnimation(canvasGroup, callCompleteCallback: false);
			float alpha = canvasGroup.alpha;
			global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> t = global::DG.Tweening.DOTween.To(() => alpha, (float a) =>
			{
				global::UnityEngine.CanvasGroup canvasGroup2 = canvasGroup;
				alpha = a;
				canvasGroup2.alpha = a;
			}, endValue, 0.2f);
			global::DG.Tweening.Tweener tweener = ((global::DG.Tweening.Tweener)t).SetId((object)id);
			global::DG.Tweening.Tweener tweener2 = ((global::DG.Tweening.Tweener)t).SetEase(global::DG.Tweening.Ease.Linear);
			((global::DG.Tweening.Tweener)t).OnComplete(onComplete);
		}

		public void SetScreenName(string screenName)
		{
			screenNameImage.SpriteName = screenName;
			screenNameImage.SetNativeSize();
		}

		public void SetScreenSubName(string screenSubName)
		{
			screenSubNameText.SetWordingText(screenSubName);
		}

		public void SetScreenSubName(string screenSubName, params object[] args)
		{
			screenSubNameText.SetWordingText(screenSubName, args);
		}

		public void SetScreenSubNameText(string text)
		{
			screenSubNameText.text = text;
		}

		public void ShowScreenName(bool isAnim = true)
		{
			if (screenNameDisplayState != DisplayState.Show)
			{
				global::UnityEngine.CanvasGroup canvasGroup = screenNameCanvasGroup;
				screenNameDisplayState = DisplayState.Show;
				canvasGroup.gameObject.SetActive(value: true);
				AlphaScreenName(1f, () =>
				{
					screenNameCanvasGroup.interactable = true;
				});
			}
		}

		public void HideScreenName(bool isAnim = true)
		{
			if (screenNameDisplayState != DisplayState.Hide)
			{
				screenNameDisplayState = DisplayState.Hide;
				AlphaScreenName(0f, () =>
				{
					screenNameCanvasGroup.gameObject.SetActive(value: false);
				});
			}
		}

		private void AlphaScreenName(float endValue, global::DG.Tweening.TweenCallback onComplete = null)
		{
			string text = name + "_screenName";
			int num = global::DG.Tweening.DOTween.Kill(text);
			float alpha = screenNameCanvasGroup.alpha;
			global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> t = global::DG.Tweening.DOTween.To(() => alpha, (float a) =>
			{
				ScreenLayerHeader screenLayerHeader = this;
				alpha = a;
				screenLayerHeader.screenNameCanvasGroup.alpha = a;
			}, endValue, 0.2f);
			global::DG.Tweening.Tweener tweener = ((global::DG.Tweening.Tweener)t).SetId((object)text);
			global::DG.Tweening.Tweener tweener2 = ((global::DG.Tweening.Tweener)t).SetEase(global::DG.Tweening.Ease.Linear);
			((global::DG.Tweening.Tweener)t).OnComplete(onComplete);
		}

		public void UpdateExtensionHeader(HeaderCategory headerCategory, global::System.Action<global::Sekai.HeaderExtensionBase> onInitialize = null)
		{
			if (currentHeaderExtension != null && currentHeaderExtension.HeaderCategory == headerCategory)
			{
				currentHeaderExtension.OnInitialize = onInitialize;
				return;
			}
			HeaderExtensionBase showExtensionHeader = GetShowExtensionHeader(headerCategory);
			if (!(showExtensionHeader == null))
			{
				currentHeaderExtension = showExtensionHeader;
				currentHeaderExtension.OnInitialize = onInitialize;
				currentHeaderExtension.Initialize();
			}
		}

		private HeaderExtensionBase GetShowExtensionHeader(HeaderCategory category)
		{
			return category switch
			{
				HeaderCategory.EventItem => eventItemHeader, 
				_ => null, 
			};
		}

		public void InitializeExtension()
		{
			currentHeaderExtension?.Initialize();
		}

		public void ShowCurrentHeaderType(HeaderCategory category, bool isShowAnim = true)
		{
			if (currentHeaderCategory != category)
			{
				global::System.Action<global::Sekai.HeaderCategory> action = swapCurrentHeaderAction;
				if (action == null)
				{
					ShowPlayerInfo(isShowAnim);
					return;
				}
				action(category);
			}
			ShowPlayerInfo(isShowAnim);
		}

		public void ShowPlayerInfo(bool isAnim = true)
		{
			if ((playerInfoDisplayState | DisplayState.Hide) != DisplayState.Swap)
			{
				playerInfoDisplayState = DisplayState.Show;
				swapCurrentHeaderAction = SetActivePlayerInfoHeader;
				playerInfoTween.gameObject.SetActive(value: true);
				playerInfoTween.ClearCallback();
				playerInfoTween.Play(TweenBase.PlayDirection.Forward);
				if (!isAnim)
				{
					playerInfoTween.ForceFinish();
				}
			}
		}

		public void HidePlayerInfo(bool isAnim = true)
		{
			if (playerInfoDisplayState != DisplayState.Hide)
			{
				playerInfoTween.ClearCallback();
				playerInfoDisplayState = DisplayState.Hide;
				swapCurrentHeaderAction = SetActivePlayerInfoHeader;
				playerInfoTween.SetCallback((TweenBase t) =>
				{
					playerInfoTween.gameObject.SetActive(value: false);
				});
				playerInfoTween.Play(TweenBase.PlayDirection.Back);
				if (!isAnim)
				{
					playerInfoTween.ForceFinish();
				}
			}
		}

		public void HeaderSwap(HeaderCategory category)
		{
			HeaderCategory category2 = category;
			if (currentHeaderCategory == category && playerInfoDisplayState == DisplayState.Show)
			{
				return;
			}
			if (category != 0)
			{
				playerInfoDisplayState = DisplayState.Swap;
				swapCurrentHeaderAction = HeaderSwap;
				playerInfoTween.ClearCallback();
				playerInfoTween.SetCallback((TweenBase _) =>
				{
					SetActivePlayerInfoHeader(category2);
					playerInfoTween.ClearCallback();
					playerInfoTween.SetCallback((TweenBase tweenBase) =>
					{
						playerInfoDisplayState = DisplayState.Show;
					});
					playerInfoTween.Play(TweenBase.PlayDirection.Forward);
					playerInfoTween.gameObject.SetActive(value: true);
				});
				playerInfoTween.Play(TweenBase.PlayDirection.Back);
			}
			else
			{
				global::CP.LogUtility.LogError("ヘッダー指定がありません。");
			}
		}

		public void VisiblePlayerInfoCover(bool visible)
		{
			playerInfoCover.SetActive(visible);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickBoostRecovery()
		{
			OnClickHeaderAction?.Invoke();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickCurrencyUp()
		{
			ScreenManager.Instance.PushUIScreen(MenuScreenType.CrystalShop);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickBackUIScreen()
		{
			ScreenManager.Instance.BackUIScreen();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickMenuButton()
		{
			StartCoroutine(CheckMenuDialog());
		}

		public async void FriendRequestProcessAsync(long userId, FriendRequestSentLocation openLocation)
		{
		}

		public void CallEventChangeFriendStatus(long userId, bool canRequest)
		{
		}

		public void ActiveFriendButton(global::System.Action onClick)
		{
			optionButtonFadeRoot.alpha = 0f;
			optionButtonFadeRoot.DOFade(1f, 0.1f);
		}

		public void DeactiveFriendButton()
		{
			int num = optionButtonFadeRoot.DOKill();
		}

		public void ActiveBlockListButton(long userId)
		{
			if (!global::CP.GameObjectUtility.IsNull(blockListButton))
			{
				blockListButton.gameObject.SetActive(value: true);
				blockListButton.UpdateStatus(userId);
				blockListButton.OnClickEvent = OnClickBlockListButton;
			}
		}

		public void DeactiveBlockListButton()
		{
			if (!global::CP.GameObjectUtility.IsNull(blockListButton))
			{
				blockListButton.gameObject.SetActive(value: false);
			}
		}

		public void UpdateBlockListButtonStatus(long userId)
		{
			if (!global::CP.GameObjectUtility.IsNull(blockListButton))
			{
				blockListButton.UpdateStatus(userId);
			}
		}

		public void OnClickBlockListButton(BlockListButton.BlockStatus status)
		{
			BlockListButton.BlockStatus status2 = status;
			ScreenManager instance = ScreenManager.Instance;
			global::System.Action onClickOK;
			global::System.Action action;
			string okButtonLabelKey;
			string messageBodyKey;
			string titleKey;
			if (status != BlockListButton.BlockStatus.block)
			{
				onClickOK = () =>
				{
					OnChangeBlockListEvent(status2);
				};
				action = () =>
				{
				};
				okButtonLabelKey = "WORD_BLOCK";
				messageBodyKey = "MSG_BLOCK_LIST_BLOCK_CONFIRM";
				titleKey = "MSG_BLOCK_LIST_BLOCK_CONFIRM_DIALOG_TITLE";
			}
			else
			{
				onClickOK = () =>
				{
					OnChangeBlockListEvent(status2);
				};
				action = () =>
				{
				};
				okButtonLabelKey = "WORD_RELEASE";
				messageBodyKey = "MSG_BLOCK_LIST_UNBLOCK_CONFIRM";
				titleKey = "WORD_BLOCK_LIST_UNBLOCK_DIALOG_TITLE";
			}
			Common2ButtonDialog common2ButtonDialog = instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, titleKey, messageBodyKey, okButtonLabelKey, "WORD_CANCEL", onClickOK, action);
		}

		public void ActiveCommunityReportButton(global::System.Action onClick, long userId)
		{
			communityReportButton.onClick.AddListener(() =>
			{
				onClick?.Invoke();
			});
			communityReportButton.gameObject.SetActive(value: true);
			optionButtonFadeRoot.alpha = 0f;
			global::DG.Tweening.Tweener tweener = optionButtonFadeRoot.DOFade(1f, 0.1f);
			EnabledCommunityReportButton(userId);
		}

		public void EnabledCommunityReportButton(long userId)
		{
			bool flag = CommunityReportUtility.CanReportUserId(userId);
			global::Sekai.UI.CustomButton customButton = communityReportButton;
			if (flag)
			{
				customButton.HideCover();
			}
			else
			{
				customButton.ShowCover();
			}
			communityReportButton.enabled = flag;
		}

		public void DetectiveCommunityReportButton()
		{
			communityReportButton.onClick.RemoveAllListeners();
			int num = optionButtonFadeRoot.DOKill();
			communityReportButton.gameObject.SetActive(value: false);
		}

		public void ActiveIdCopyButton(global::System.Action onClick)
		{
			idCopyButton.onClick.AddListener(() =>
			{
				onClick?.Invoke();
			});
			idCopyButton.gameObject.SetActive(value: true);
			optionButtonFadeRoot.alpha = 0f;
			optionButtonFadeRoot.DOFade(1f, 0.1f);
		}

		public void DeactiveIdCopyButton()
		{
			idCopyButton.onClick.RemoveAllListeners();
			int num = optionButtonFadeRoot.DOKill();
			idCopyButton.gameObject.SetActive(value: false);
		}

		private global::System.Collections.IEnumerator CheckMenuDialog()
		{
			OnClickHeaderAction?.Invoke();
			MenuState = OnClickMenu?.Invoke() ?? MenuStateType.Open;
			while (true)
			{
				switch (MenuState)
				{
				case MenuStateType.Wait:
					yield return null;
					break;
				default:
					yield break;
				case MenuStateType.Open:
					ShowMenu();
					yield break;
				}
			}
		}

		private void ShowMenu()
		{
			BoostData boostData = _boostData;
			if (boostData != null)
			{
				global::System.Action onSelectedMenu = boostData.OnSelectedMenu;
				if (onSelectedMenu == null)
				{
					DialogUtility.ShowMenu();
				}
				else
				{
					onSelectedMenu();
				}
			}
			else
			{
				DialogUtility.ShowMenu();
			}
		}

		private void Update()
		{
			if (state == State.Playing && UpdateLiveBoostCount())
			{
				UpdateLiveBoostText();
			}
		}

		public void RefreshUnreadNewsNoti()
		{
		}

		public void ShowAppealBalloon()
		{
			global::System.Collections.Generic.List<string> appealMessageListByType = AppealUtility.GetAppealMessageListByType(MasterAppeal.TargetType.billing_shop);
		}

		public void SetupOnUpdateUserDataCallBack()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.OnUpdateUserInformation += OnUpdateUserData;
		}

		public void HideAppealBalloon(float duration = 0f)
		{
		}
	}
}
