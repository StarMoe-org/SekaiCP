using System.Diagnostics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;
using uPalette.Generated;

namespace Sekai.CustomProfile
{
	public class ScreenLayerCustomProfileSelect : global::Sekai.ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsTabGroup tabGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform profileListContentRoot;

		[global::UnityEngine.SerializeField]
		private ProfileSelectCell profileSelectCellPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.ScrollRect _scrollRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh profileNameInputField;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject profileNameInputFieldIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCheckBox pageSwapCheckBox;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton deleteCardButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _decideButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _cancelButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _copyButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _copyEffectObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _contentGrayOutImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton editCardButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton slideShowButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton setProfileButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh setProfileButtonText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh countText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton leftArrowButton;

		[global::UnityEngine.SerializeField]
		private global::CP.ClickDetector leftArrowButtonClickDetector;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton rightArrowButton;

		[global::UnityEngine.SerializeField]
		private global::CP.ClickDetector rightArrowButtonClickDetector;

		private global::Sekai.UI.CustomButton[] controlableCardButtons;

		private global::Sekai.UIPartsSelectorCell.ViewData[] tabCellDataList;

		private ProfileSelectCell emptyCardCell;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileSelectCell> selectableCells = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileSelectCell>();

		private SelectCellState currentState;

		private int selectedProfileId = 1;

		private int? selectCardId;

		private const int DEFAULT_ID = int.MinValue;

		private int _selectedCopyProfileId = int.MinValue;

		private int _selectedCopyCardId = int.MinValue;

		private global::UnityEngine.Texture2D _copyTexture;

		private string _copyTexturePath;

		private global::System.Threading.CancellationTokenSource _updateScrollRectPositionCts;

		private void OnSelectTabList(int selectTab)
		{
			if (selectedProfileId != selectTab + 1)
			{
				selectCardId = null;
				OnUpdateReorderableList(selectTab + 1, useReorderApi: true);
			}
		}

		private int GetSelectedCardSeq()
		{
			int num = 0;
			while (true)
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileSelectCell> list = selectableCells;
				if (num >= list.Count)
				{
					break;
				}
				if (!list[num].IsSelect)
				{
					num++;
					continue;
				}
				return num + 1;
			}
			return 0;
		}

		private int GetUnuseCardId()
		{
			int cardId = 1;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileSelectCell> list = selectableCells;
			global::System.Predicate<global::Sekai.CustomProfile.ProfileSelectCell> match = (ProfileSelectCell x) => x.CardId == cardId;
			int num2;
			while (true)
			{
				int num = list.FindIndex(match);
				num2 = cardId;
				if ((uint)num >> 31 << 31 != 0)
				{
					break;
				}
				cardId = num2 + 1;
				list = selectableCells;
				match = (ProfileSelectCell x) => x.CardId == cardId;
			}
			return num2;
		}

		private int GetSelectedCardId()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileSelectCell> list = selectableCells;
			int num = 0;
			while (num < list.Count)
			{
				if (!list[num].IsSelect)
				{
					list = selectableCells;
					num++;
					continue;
				}
				return selectableCells[num].CardId;
			}
			return 0;
		}

		private void OnClickSelectCell(int cardId)
		{
			switch (currentState)
			{
			case SelectCellState.Swap:
				OnSelectedProfileCardCellSwap(cardId);
				break;
			case SelectCellState.Default:
			case SelectCellState.Copy:
				OnSelectedProfileCardCell(cardId);
				break;
			}
		}

		private void OnSelectedProfileCardCell(int cardId)
		{
			int cardId2 = cardId;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileSelectCell> list = selectableCells;
			if (cardId + -1 > 9)
			{
				foreach (ProfileSelectCell item in list)
				{
					item.SetSelect(isSelected: false, isSorting: false);
				}
				SetControllableCardButtonsEnabled(flag: false);
				CustomProfileUtility.AddScreenSelectTemplate(CustomProfileUtility.ReadTemplateLayoutData(), OnCreateNewCard);
			}
			else
			{
				ProfileSelectCell profileSelectCell = list.FirstOrDefault((ProfileSelectCell cell) => cell.CardId == cardId2);
				foreach (ProfileSelectCell selectableCell in selectableCells)
				{
					if (profileSelectCell == selectableCell && !profileSelectCell.IsSelect)
					{
						selectableCell.SetSelect(isSelected: true, isSorting: false);
					}
					else if (profileSelectCell != selectableCell)
					{
						selectableCell.SetSelect(isSelected: false, isSorting: false);
					}
				}
				if ((currentState | SelectCellState.Copy) == SelectCellState.Copy)
				{
					SetControllableCardButtonsEnabled(flag: true);
				}
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
		}

		private void SetControllableCardButtonsEnabled(bool flag)
		{
			global::Sekai.UI.CustomButton[] array = controlableCardButtons;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].enabled = flag;
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void OnSelectedProfileCardCellSwap(int cardId)
		{
			int cardId2 = cardId;
			if (cardId + -1 > 9)
			{
				return;
			}
			if (((int?)selectCardId).HasValue)
			{
				OnEndOrder(selectableCells.FirstOrDefault((ProfileSelectCell cell) => cell.CardId == cardId2)).Forget();
			}
			else
			{
				OnBeginOrder(cardId);
			}
		}

		private void OnBeginOrder(int cardId)
		{
			int? num = null;
			selectCardId = cardId;
			OnSelectedProfileCardCell(cardId);
			if (emptyCardCell != null)
			{
				emptyCardCell.transform.SetSiblingIndex(selectableCells.Count);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid OnEndOrder(ProfileSelectCell selectCell)
		{
			int? num = selectCardId;
			if (num.HasValue && selectCell.CardId == num.GetValueOrDefault())
			{
				selectCell.SetSelect(isSelected: false, isSorting: true);
				selectCardId = null;
				return;
			}
			selectCell.SetSelect(isSelected: true, isSorting: true);
			global::Sekai.ScreenManager.Instance.DisableTapScreen(this);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(100);
			global::Sekai.ScreenManager.Instance.EnableTapScreen(this);
			ProfileSelectCell profileSelectCell = selectableCells.FirstOrDefault((ProfileSelectCell cell) =>
			{
				if (cell is null)
				{
					throw new global::System.NullReferenceException();
				}
				bool hasValue = ((int?)selectCardId).HasValue;
				int cardId = cell.CardId;
				int valueOrDefault = ((int?)selectCardId).GetValueOrDefault();
				return hasValue && cardId == valueOrDefault;
			});
			selectCardId = null;
			int siblingIndex = profileSelectCell.transform.GetSiblingIndex();
			int siblingIndex2 = selectCell.transform.GetSiblingIndex();
			profileSelectCell.transform.SetSiblingIndex(siblingIndex2);
			selectCell.transform.SetSiblingIndex(siblingIndex);
			int index = selectableCells.IndexOf(profileSelectCell);
			int index2 = selectableCells.IndexOf(selectCell);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileSelectCell> list = selectableCells;
			ProfileSelectCell value = list[index2];
			ProfileSelectCell value2 = selectableCells[index];
			list[index] = value;
			list[index2] = value2;
			foreach (ProfileSelectCell selectableCell in selectableCells)
			{
				selectableCell.SetSelect(isSelected: false, isSorting: true);
			}
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> orders = BuildProfileCardOrders(selectedProfileId);
			int profileId = selectedProfileId;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			await CustomProfileUtility.ReorderCardAPI(profileId, orders);
		}

		private async void OnUpdateReorderableList(int profileId, bool useReorderApi)
		{
			int profileId2 = selectedProfileId;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> list = BuildProfileCardOrders(profileId2);
			int profileId3 = (selectedProfileId = profileId);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			ProfileCardGroup cardGroupData = CustomProfileUtility.GetCardGroupData(profileId3);
			foreach (ProfileSelectCell selectableCell in selectableCells)
			{
				selectableCell.ClearCache();
			}
			for (int i = profileListContentRoot.childCount - 1; i >= 0; i--)
			{
				global::UnityEngine.Object.Destroy(profileListContentRoot.GetChild(i).gameObject);
			}
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileSelectCell> list2 = selectableCells;
			_ = list2.Count;
			list2.Clear();
			if (emptyCardCell != null)
			{
				UnityEngine.Object.Destroy(emptyCardCell.gameObject);
				emptyCardCell = null;
			}
			global::System.Collections.Generic.List<(int, string, global::Sekai.CustomProfile.ProfileCardData)> cardInfoTuples = cardGroupData.cardInfoTuples;
			int num = 0;
			int count;
			while (true)
			{
				count = cardInfoTuples.Count;
				if (num >= count)
				{
					break;
				}
				ProfileSelectCell profileSelectCell = UnityEngine.Object.Instantiate(profileSelectCellPrefab, profileListContentRoot);
				(int, string, ProfileCardData) tuple = cardGroupData.cardInfoTuples[num];
				profileSelectCell.Setup(clickEvent: OnClickSelectCell, cardId: tuple.Item1, isEmpty: false);
				profileSelectCell.StartCoroutine(OnDownloadThumbnailTextureCoroutine(profileSelectCell, cardGroupData.cardInfoTuples[num].thumbnailPath));
				selectableCells.Add(profileSelectCell);
				cardInfoTuples = cardGroupData.cardInfoTuples;
				num++;
			}
			if (count <= 9)
			{
				emptyCardCell = UnityEngine.Object.Instantiate(profileSelectCellPrefab, profileListContentRoot);
				emptyCardCell.Setup(11, isEmpty: true, OnClickSelectCell);
				emptyCardCell.SetActiveLoadIndicator(active: false);
			}
			SetControllableCardButtonsEnabled(flag: false);
			global::System.Collections.Generic.List<(int, string, global::Sekai.CustomProfile.ProfileCardData)> cardInfoTuples2 = cardGroupData.cardInfoTuples;
			setProfileButton.enabled = cardInfoTuples2.Count > 0;
			global::System.Collections.Generic.List<(int, string, global::Sekai.CustomProfile.ProfileCardData)> cardInfoTuples3 = cardGroupData.cardInfoTuples;
			slideShowButton.enabled = cardInfoTuples3.Count > 0;
			countText.SetWordingText("WORD_BONUS_POINT_FORMAT", cardGroupData.cardInfoTuples.Count, 10);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			string value = ((CustomProfileUtility.SettingProfileId != profileId) ? global::Sekai.WordingManager.Get("WORD_SET_PROFILE") : global::Sekai.WordingManager.Get("WORD_RELEASE_PROFILE"));
			setProfileButtonText.SetText(value);
			global::Sekai.UI.CustomInputFieldTextMesh customInputFieldTextMesh = profileNameInputField;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			customInputFieldTextMesh.text = CustomProfileUtility.GetProfileName(profileId);
			int count2 = list.Count;
			bool flag = useReorderApi;
			if (count2 > 0 && flag)
			{
				await ReorderCardIfNeedAsync(profileId2, list);
			}
			global::UnityEngine.Transform transform = profileListContentRoot;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.LayoutRebuilder).TypeHandle);
			global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
			_scrollRect.velocity = global::UnityEngine.Vector2.zero;
			SetCopyButtons(currentState == SelectCellState.Copy);
			UpdateCellsDisplayState();
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> ReorderCardIfNeedAsync(int profileId, global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> newOrders)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> list;
			if (CustomProfileUtility.ExistProfileOf(profileId))
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> cardOrdersFrom = CustomProfileUtility.GetCardOrdersFrom(profileId);
				list = newOrders;
				if (cardOrdersFrom.Count != list.Count)
				{
					goto IL_01a0;
				}
				for (int num = 0; num < list.Count; num++)
				{
					if (list[num].customProfileCardId != cardOrdersFrom[num].customProfileCardId)
					{
						list = newOrders;
						goto IL_01a0;
					}
					list = newOrders;
				}
			}
			bool result = true;
			return result;
			IL_01a0:
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			result = await CustomProfileUtility.ReorderCardAPI(profileId, list);
			return result;
		}

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			global::Sekai.UI.CustomButton[] array = new global::Sekai.UI.CustomButton[3] { deleteCardButton, editCardButton, null };
			global::Sekai.UI.CustomButton copyButton = _copyButton;
			if (copyButton is not null)
			{
				array[2] = copyButton;
				controlableCardButtons = array;
				ScreenBootDone();
			}
			else
			{
				array[2] = copyButton;
				controlableCardButtons = array;
				ScreenBootDone();
			}
		}

		protected override void OnInitComponent()
		{
			if (ScreenInsertDirection == global::Sekai.ScreenLayer.InsertDirection.Forward)
			{
				selectedProfileId = ((!CustomProfileUtility.IsSetToCustomProfile) ? 1 : CustomProfileUtility.SettingProfileId);
			}
			global::CP.GameObjectUtility.DestroyInTransform(profileListContentRoot);
			tabCellDataList = new global::Sekai.UIPartsSelectorCell.ViewData[10];
			global::Sekai.UIPartsSelectorCell.ViewData[] array = tabCellDataList;
			long num = 0L;
			int num2 = 0;
			while (num < array.Length)
			{
				global::Sekai.UIPartsSelectorCell.ViewData viewData = new global::Sekai.UIPartsSelectorCell.ViewData(num2);
				viewData.ShowsSelectBanner = num == (uint)(CustomProfileUtility.SettingProfileId + -1);
				viewData.SelectBannerName = global::Sekai.WordingManager.Get("WORD_SETTING_UP");
				global::Sekai.UIPartsSelectorCell.ViewData[] array2 = tabCellDataList;
				object obj = viewData;
				if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) != null)
				{
					array2[(nint)num] = viewData;
					array = tabCellDataList;
					num++;
					num2++;
					continue;
				}
				throw new global::System.ArrayTypeMismatchException();
			}
			tabGroup.Setup(0, array);
			tabGroup.OnSelectCell = OnSelectTabList;
			OnUpdateTabList();
			profileNameInputField.onEndEdit.AddListener(OnChangeProfileName);
			editCardButton.onClick.AddListener(OnClickEdit);
			deleteCardButton.onClick.AddListener(OnClickDelete);
			_copyButton.onClick.AddListener(() =>
			{
				OnClickCopy().Forget();
			});
			slideShowButton.onClick.AddListener(OnClickCheckProfile);
			leftArrowButton.onClick.AddListener(OnClickLeftArrow);
			rightArrowButton.onClick.AddListener(OnClickRightArrow);
			setProfileButton.onClick.AddListener(ChangeSetProfileRequest);
			pageSwapCheckBox.OnCheckValueChanged = OnClickSwapButton;
			ProfileCardGroup cardGroupData = CustomProfileUtility.GetCardGroupData(selectedProfileId);
			profileNameInputField.text = cardGroupData.name;
			OnUpdateReorderableList(selectedProfileId, useReorderApi: false);
			if (global::UnityEngine.Application.internetReachability == global::UnityEngine.NetworkReachability.NotReachable)
			{
				global::Sekai.Common1ButtonDialog common1ButtonDialog = CustomProfileUtility.OpenConnectionErrorDialog(() =>
				{
					global::Sekai.ScreenManager.Instance.BackUIScreen();
				});
			}
			SetCopyButtons(flag: false);
			_copyEffectObject.SetActive(value: false);
		}

		private void OnClickSwapButton(bool onCheck)
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileSelectCell> list = selectableCells;
			currentState = (onCheck ? SelectCellState.Swap : SelectCellState.Default);
			selectCardId = null;
			foreach (ProfileSelectCell item in list)
			{
				item.SetSelect(isSelected: false, isSorting: true);
			}
			SetControllableCardButtonsEnabled(flag: false);
			global::Sekai.UI.CustomButton customButton;
			bool flag;
			if (onCheck)
			{
				slideShowButton.enabled = false;
				customButton = setProfileButton;
				flag = false;
			}
			else
			{
				ProfileCardGroup cardGroupData = CustomProfileUtility.GetCardGroupData(selectedProfileId);
				global::System.Collections.Generic.List<(int, string, global::Sekai.CustomProfile.ProfileCardData)> cardInfoTuples = cardGroupData.cardInfoTuples;
				slideShowButton.enabled = cardInfoTuples.Count > 0;
				global::System.Collections.Generic.List<(int, string, global::Sekai.CustomProfile.ProfileCardData)> cardInfoTuples2 = cardGroupData.cardInfoTuples;
				customButton = setProfileButton;
				flag = cardInfoTuples2.Count > 0;
			}
			customButton.enabled = flag;
			tabGroup.ShowCover(onCheck);
			global::Sekai.UIPartsSelectorCell.ViewData[] array = tabCellDataList;
			int num = array.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::Sekai.UIPartsSelectorCell.ViewData viewData = array[(nint)num3];
					viewData.ShowsBannerCover = onCheck;
					viewData.IsEnabled = !onCheck;
					if (num == num2 + 1)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
				tabGroup.Refresh();
				SetArrowInteractive(onCheck);
			}
			else
			{
				tabGroup.Refresh();
				SetArrowInteractive(onCheck);
			}
		}

		private void SetArrowInteractive(bool onCheck)
		{
			leftArrowButtonClickDetector.enabled = !onCheck;
			rightArrowButtonClickDetector.enabled = !onCheck;
			leftArrowButton.interactable = !onCheck;
			rightArrowButton.interactable = !onCheck;
			global::Sekai.UI.CustomButton customButton = leftArrowButton;
			if (onCheck)
			{
				customButton.ShowCover();
				rightArrowButton.ShowCover();
			}
			else
			{
				customButton.HideCover();
				rightArrowButton.HideCover();
			}
		}

		private void OnClickLeftArrow()
		{
			global::System.Action<int> onSelectCell = tabGroup.OnSelectCell;
			int num = selectedProfileId;
			onSelectCell((num + -1 <= 0) ? 9 : (num + -2));
			tabGroup.SetSelectedIndex((num + -1 <= 0) ? 9 : (num + -2));
		}

		private void OnClickRightArrow()
		{
			global::System.Action<int> onSelectCell = tabGroup.OnSelectCell;
			int num = selectedProfileId;
			onSelectCell((num + 1 < 11) ? num : 0);
			tabGroup.SetSelectedIndex((num + 1 < 11) ? num : 0);
		}

		private void OnUpdateTabList()
		{
			long num = 0L;
			while (true)
			{
				tabCellDataList[(nint)num].ShowsSelectBanner = num == (uint)(CustomProfileUtility.SettingProfileId + -1);
				if (num + 1L == 10L)
				{
					break;
				}
				num++;
			}
			tabGroup.OnSelectCell(selectedProfileId + -1);
			tabGroup.SetSelectedIndex(selectedProfileId + -1);
		}

		private async void ChangeSetProfileRequest()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> list = BuildProfileCardOrders(selectedProfileId);
			int num = ((list.Count >= 1 && await ReorderCardIfNeedAsync(selectedProfileId, list)) ? 1 : 0);
			int profileId = selectedProfileId;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			if ((num & ~(CustomProfileUtility.ExistProfileOf(profileId) ? 1 : 0)) != 0)
			{
				global::Sekai.UI.CustomInputFieldTextMesh customInputFieldTextMesh = profileNameInputField;
				int profileId2 = selectedProfileId;
				string text = customInputFieldTextMesh.text;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> orders = BuildProfileCardOrders(profileId2);
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				num = ((await CustomProfileUtility.SaveProfileAPI(profileId2, text, orders, showLoadindicator: true)) ? 1 : 0);
			}
			if (num != 0)
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				int settingProfileId = CustomProfileUtility.SettingProfileId;
				int num2 = selectedProfileId;
				if (settingProfileId == num2)
				{
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
					if (!(await CustomProfileUtility.SetProfileAPI(0)))
					{
						return;
					}
				}
				else
				{
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
					if (!(await CustomProfileUtility.SetProfileAPI(num2)))
					{
						return;
					}
				}
			}
			else if (num == 0)
			{
				return;
			}
			OnUpdateTabList();
			OnUpdateReorderableList(selectedProfileId, useReorderApi: true);
		}

		private void OnClickEdit()
		{
			// SekaiCP: asks first about a card made for the other server, which would look wrong.
			global::Sekai.CPEditor.CPServerPrompt.OpenCard(selectedProfileId, GetSelectedCardId(), OpenEditor, OnCreateNewCard).Forget();
		}

		private async void OpenEditor()
		{
			int profileId = selectedProfileId;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			if (CustomProfileUtility.ExistProfileOf(profileId))
			{
				global::Sekai.ScreenManager.Instance.BootArgObject = new ScreenLayerCustomProfileCardEditor.BootArgs(selectedProfileId, GetSelectedCardId(), GetSelectedCardSeq());
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CustomProfileCardEditor);
				return;
			}
			string text = profileNameInputField.text;
			int profileId2 = selectedProfileId;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> orders = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder>();
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			if (await CustomProfileUtility.SaveProfileAPI(profileId2, text, orders, showLoadindicator: true))
			{
				global::Sekai.ScreenManager.Instance.BootArgObject = new ScreenLayerCustomProfileCardEditor.BootArgs(selectedProfileId, GetSelectedCardId(), GetSelectedCardSeq());
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CustomProfileCardEditor);
			}
		}

		private async void OnCreateNewCard(ProfileCardData templateData)
		{
			int profileId = selectedProfileId;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			if (CustomProfileUtility.ExistProfileOf(profileId))
			{
				global::Sekai.ScreenManager.Instance.BootArgObject = new ScreenLayerCustomProfileCardEditor.BootArgs(selectedProfileId, GetUnuseCardId(), selectableCells.Count + 1, templateData);
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CustomProfileCardEditor);
				global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = null;
				return;
			}
			string text = profileNameInputField.text;
			int profileId2 = selectedProfileId;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> orders = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder>();
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			if (await CustomProfileUtility.SaveProfileAPI(profileId2, text, orders, showLoadindicator: true))
			{
				global::Sekai.ScreenManager.Instance.BootArgObject = new ScreenLayerCustomProfileCardEditor.BootArgs(selectedProfileId, GetUnuseCardId(), selectableCells.Count + 1, templateData);
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CustomProfileCardEditor);
				global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = null;
			}
		}

		private void OnClickCheckProfile()
		{
			int selectedCardSeq = GetSelectedCardSeq();
			global::Sekai.GetUserProfileResponse clientUserProfileData = CustomProfileUtility.GetClientUserProfileData();
			ProfileCardGroup cardGroupData = CustomProfileUtility.GetCardGroupData(selectedProfileId);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> orders = BuildProfileCardOrders(selectedProfileId);
			global::System.Collections.Generic.List<(int, string, global::Sekai.CustomProfile.ProfileCardData)> list = new global::System.Collections.Generic.List<(int, string, global::Sekai.CustomProfile.ProfileCardData)>(orders.Count);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> list2 = orders;
			int i = 0;
			int num = 0;
			global::System.Predicate<(int cardId, string thumbnailPath, global::Sekai.CustomProfile.ProfileCardData data)> predicate2 = default;
			while (num < list2.Count)
			{
				global::System.Predicate<(int, string, global::Sekai.CustomProfile.ProfileCardData)> predicate = predicate2;
				global::System.Collections.Generic.List<(int, string, global::Sekai.CustomProfile.ProfileCardData)> cardInfoTuples = cardGroupData.cardInfoTuples;
				if (predicate == null)
				{
					predicate = (predicate2 = ((int cardId, string thumbnailPath, ProfileCardData data) x) =>
					{
						int customProfileCardId = orders[i].customProfileCardId;
						return x.cardId == customProfileCardId;
					});
				}
				list.Add(cardInfoTuples.Find(predicate));
				int num2 = i;
				list2 = orders;
				i = num2 + 1;
				num = num2 + 1;
			}
			cardGroupData.cardInfoTuples = list;
			ScreenLayerCustomProfileViewer.BootArgs viewerArgs = new ScreenLayerCustomProfileViewer.BootArgs(clientUserProfileData, cardGroupData, (selectedCardSeq + -1) & ~((int)((uint)(selectedCardSeq + -1) >> 31 << 31) >> 31));
			// SekaiCP: the player profile screen is cropped; open the card viewer directly.
			global::Sekai.ScreenManager.Instance.BootArgObject = viewerArgs;
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CustomProfileViewer);
		}

		private async void OnClickDelete()
		{
			int selectedCardId = GetSelectedCardId();
			bool shouldDelete = false;
			ProfileSelectCell profileSelectCell = selectableCells.Find((ProfileSelectCell x) => x.CardId == selectedCardId);
			global::UnityEngine.Texture texture;
			if (profileSelectCell != null)
			{
				texture = profileSelectCell.Texture;
			}
			else
			{
				global::CP.LogUtility.LogError($"指定のカードIDのセルデータが存在しません {selectedCardId}");
				texture = null;
			}
			global::System.Action onOk = () =>
			{
				shouldDelete = true;
			};
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			CustomProfileCheckDeleteDialog dialog = CustomProfileUtility.OpenCheckDeleteCardDialog(texture, onOk, null);
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => dialog.CurrentState != global::Sekai.DialogState.PlayCloseAnimation);
			if (!shouldDelete)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> list = BuildProfileCardOrders(selectedProfileId);
			if (list.Count >= 1)
			{
				await ReorderCardIfNeedAsync(selectedProfileId, list);
			}
			int profileId = selectedProfileId;
			int cardId = selectedCardId;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			if (await CustomProfileUtility.DeleteCardAPI(profileId, cardId))
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileSelectCell> list2 = selectableCells;
				for (int num = 0; num < list2.Count; num++)
				{
					list2[num].SetSelect(isSelected: false, isSorting: false);
					list2 = selectableCells;
				}
				OnUpdateTabList();
				OnUpdateReorderableList(selectedProfileId, useReorderApi: false);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnClickCopy()
		{
			if (CheckAllProfileCardFull())
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				CustomProfileUtility.OpenCantCopyCardSetDialog();
				return;
			}
			int selectedCardId = GetSelectedCardId();
			int selectedCopyProfileId = selectedProfileId;
			_selectedCopyCardId = selectedCardId;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileSelectCell> list = selectableCells;
			_selectedCopyProfileId = selectedCopyProfileId;
			if (list.Find((ProfileSelectCell x) =>
			{
				ScreenLayerCustomProfileSelect screenLayerCustomProfileSelect = this;
				return x.CardId == screenLayerCustomProfileSelect._selectedCopyCardId;
			}) == null)
			{
				global::CP.LogUtility.LogError($"指定のカードIDのセルデータが存在しません {_selectedCopyCardId}");
				return;
			}
			global::UnityEngine.GameObject copyEffectObject = _copyEffectObject;
			currentState = SelectCellState.Copy;
			copyEffectObject.SetActive(value: true);
			int profileId = selectedProfileId;
			int selectedCopyCardId = _selectedCopyCardId;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			ProfileCardData cardData = CustomProfileUtility.GetCardData(profileId, selectedCopyCardId);
			_copyTexturePath = CustomProfileUtility.GetCardGroupData(selectedProfileId).cardInfoTuples.Find(((int cardId, string thumbnailPath, ProfileCardData data) tuple) =>
			{
				int selectedCopyCardId2 = _selectedCopyCardId;
				return tuple.cardId == selectedCopyCardId2;
			}).thumbnailPath;
			if (emptyCardCell != null)
			{
				emptyCardCell.SetActiveLoadIndicator(active: true);
			}
			string copyTexturePath = _copyTexturePath;
			global::System.Action<global::UnityEngine.Texture2D> callback = (global::UnityEngine.Texture2D tex) =>
			{
				_copyTexture = tex;
			};
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			await CustomProfileUtility.GetCacheOrDownloadProfileThumbnailTexture(copyTexturePath, callback);
			_decideButton.RemoveAllAndAddListener(() =>
			{
				OnClickDecide(cardData);
			});
			SetCopyButtons(flag: true);
			UpdateCellsDisplayState();
			global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = OnCopyCancel;
			_cancelButton.RemoveAllAndAddListener(() =>
			{
				OnCopyCancel(isWaitExitAnimation: false);
			});
			global::Sekai.HeaderUtility.HideMenuButton();
		}

		private bool CheckAllProfileCardFull()
		{
			int num = 1;
			while (num != 11)
			{
				ProfileCardGroup cardGroupData = CustomProfileUtility.GetCardGroupData(num);
				if (cardGroupData == null)
				{
					return false;
				}
				global::System.Collections.Generic.List<(int, string, global::Sekai.CustomProfile.ProfileCardData)> cardInfoTuples = cardGroupData.cardInfoTuples;
				if (cardInfoTuples != null)
				{
					if (cardInfoTuples.Count >= 10)
					{
						num++;
						continue;
					}
					return false;
				}
				return false;
			}
			return true;
		}

		private void UpdateCellsDisplayState()
		{
			if (currentState == SelectCellState.Copy)
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileSelectCell> list = selectableCells;
				int selectedCopyProfileId = _selectedCopyProfileId;
				int num = selectedProfileId;
				for (int num2 = 0; num2 < list.Count; num2++)
				{
					ProfileSelectCell profileSelectCell = list[num2];
					profileSelectCell.SetCopy(selectedCopyProfileId == num && profileSelectCell.CardId == _selectedCopyCardId);
					list = selectableCells;
				}
				if (emptyCardCell != null)
				{
					emptyCardCell.SetEmptyCopy(_copyTexture);
				}
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileSelectCell> list2 = selectableCells;
				global::Sekai.UI.CustomImage contentGrayOutImage = _contentGrayOutImage;
				int count = list2.Count;
				global::Sekai.UI.CustomButton decideButton;
				if (count > 9)
				{
					contentGrayOutImage.SetActive(active: true);
					countText.color = global::Sekai.PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.text_rd);
					decideButton = _decideButton;
				}
				else
				{
					contentGrayOutImage.SetActive(active: false);
					countText.color = global::Sekai.PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.text_wh);
					decideButton = _decideButton;
				}
				decideButton.enabled = count < 10;
				UpdateScrollRectPositionAsync(0f).Forget();
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileSelectCell> list3 = selectableCells;
				for (int num3 = 0; num3 < list3.Count; num3++)
				{
					list3[num3].SetNonCopy();
					list3 = selectableCells;
				}
				if (emptyCardCell != null)
				{
					emptyCardCell.SetNonCopy();
					emptyCardCell.ClearCache();
					emptyCardCell.SetTexture(null);
				}
				_contentGrayOutImage.SetActive(active: false);
				countText.color = global::Sekai.PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.text_wh);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask UpdateScrollRectPositionAsync(float targetPos)
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _updateScrollRectPositionCts);
			_scrollRect.verticalNormalizedPosition = targetPos;
			_scrollRect.verticalScrollbar.gameObject.SetActive(value: false);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(1, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _updateScrollRectPositionCts.Token);
			if (!_updateScrollRectPositionCts.IsCancellationRequested)
			{
				_scrollRect.verticalNormalizedPosition = targetPos;
				_scrollRect.verticalScrollbar.gameObject.SetActive(value: true);
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _updateScrollRectPositionCts);
			}
		}

		private void OnCopyCancel(bool isWaitExitAnimation)
		{
			global::UnityEngine.GameObject copyEffectObject = _copyEffectObject;
			currentState = SelectCellState.Default;
			copyEffectObject.SetActive(value: false);
			_decideButton.RemoveAllListeners();
			_cancelButton.RemoveAllListeners();
			global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = null;
			_selectedCopyProfileId = int.MinValue;
			_selectedCopyCardId = int.MinValue;
			SetCopyButtons(flag: false);
			UpdateCellsDisplayState();
			SetControllableCardButtonsEnabled(flag: false);
			UnityEngine.Object.Destroy(_copyTexture);
			_copyTexture = null;
			CustomProfileUtility.DeleteThumbnailCache(_copyTexturePath);
			global::Sekai.HeaderUtility.ShowMenuButton();
		}

		private void SetCopyButtons(bool flag)
		{
			_decideButton.SetActive(flag);
			_cancelButton.SetActive(flag);
			deleteCardButton.SetActive(!flag);
			_copyButton.SetActive(!flag);
			editCardButton.SetActive(!flag);
			slideShowButton.SetActive(!flag);
			global::Sekai.UI.CustomButton customButton;
			bool flag2;
			if (flag)
			{
				customButton = setProfileButton;
				flag2 = false;
			}
			else
			{
				global::System.Collections.Generic.List<(int, string, global::Sekai.CustomProfile.ProfileCardData)> cardInfoTuples = CustomProfileUtility.GetCardGroupData(selectedProfileId).cardInfoTuples;
				customButton = setProfileButton;
				flag2 = cardInfoTuples.Count > 0;
			}
			customButton.enabled = flag2;
			pageSwapCheckBox.Toggle.enabled = !flag;
			profileNameInputField.enabled = !flag;
			profileNameInputFieldIcon.SetActive(!flag);
		}

		private void OnClickDecide(ProfileCardData cardData)
		{
			if (CustomProfileUtility.IsCollectionSufficientForSave(selectedProfileId, cardData))
			{
				CustomProfileUtility.OpenCopyProfileCardDialog(CustomProfileUtility.GetProfileName(selectedProfileId), _copyTexture, () =>
				{
					ScreenLayerCustomProfileSelect screenLayerCustomProfileSelect = this;
					screenLayerCustomProfileSelect.OnSaveCard(screenLayerCustomProfileSelect._copyTexture, cardData).Forget();
				});
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnSaveCard(global::UnityEngine.Texture2D texture, ProfileCardData cardData)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			int copyId = GetUnuseCardId();
			if (await CustomProfileUtility.SaveCardAPI(thumbnailData: CustomProfileUtility.EncodeCardTexture(texture), profileId: selectedProfileId, cardId: copyId, cardData: cardData))
			{
				global::Sekai.CPEditor.CPServer.SetOf(selectedProfileId, copyId, global::Sekai.CPEditor.CPServer.Of(_selectedCopyProfileId, _selectedCopyCardId));
				global::UnityEngine.GameObject copyEffectObject = _copyEffectObject;
				currentState = SelectCellState.Default;
				copyEffectObject.SetActive(value: false);
				_decideButton.RemoveAllListeners();
				_cancelButton.RemoveAllListeners();
				string copyTexturePath = _copyTexturePath;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				CustomProfileUtility.DeleteThumbnailCache(copyTexturePath);
				_selectedCopyProfileId = int.MinValue;
				_selectedCopyCardId = int.MinValue;
				SetCopyButtons(flag: false);
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileSelectCell> list = selectableCells;
				for (int num = 0; num < list.Count; num++)
				{
					list[num].SetSelect(isSelected: false, isSorting: false);
					list = selectableCells;
				}
				OnUpdateTabList();
				OnUpdateReorderableList(selectedProfileId, useReorderApi: false);
				global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = null;
				global::Sekai.HeaderUtility.ShowMenuButton();
			}
		}

		private void ResetCopyIds()
		{
			_selectedCopyProfileId = int.MinValue;
			_selectedCopyCardId = int.MinValue;
		}

		private async void OnChangeProfileName(string changedName)
		{
			int profileId = selectedProfileId;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			if (!(await CustomProfileUtility.ChangeProfileNameAPI(profileId, changedName)))
			{
				global::Sekai.UI.CustomInputFieldTextMesh customInputFieldTextMesh = profileNameInputField;
				int profileId2 = selectedProfileId;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				customInputFieldTextMesh.text = CustomProfileUtility.GetProfileName(profileId2);
			}
		}

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> BuildProfileCardOrders(int profileId)
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> list = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder>(selectableCells.Count);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileSelectCell> list2 = selectableCells;
			for (int num = 0; num < list2.Count; num++)
			{
				list.Add(new UserCustomProfileCardOrder(profileId, list2[num].CardId, num + 1));
				list2 = selectableCells;
			}
			return list;
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override async void OnWillExit()
		{
			setProfileButton.onClick.RemoveAllListeners();
			leftArrowButton.onClick.RemoveAllListeners();
			rightArrowButton.onClick.RemoveAllListeners();
			slideShowButton.onClick.RemoveAllListeners();
			deleteCardButton.onClick.RemoveAllListeners();
			_copyButton.onClick.RemoveAllListeners();
			_decideButton.onClick.RemoveAllListeners();
			editCardButton.onClick.RemoveAllListeners();
			pageSwapCheckBox.OnCheckValueChanged = null;
			pageSwapCheckBox.Check = false;
			profileNameInputField.onEndEdit.RemoveAllListeners();
			int profileId = selectedProfileId;
			await ReorderCardIfNeedAsync(profileId, BuildProfileCardOrders(profileId));
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileSelectCell> list = selectableCells;
			for (int num = 0; num < list.Count; num++)
			{
				list[num].ClearCache();
				list = selectableCells;
			}
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _updateScrollRectPositionCts);
		}

		protected override void OnExitScene()
		{
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003COnDownloadThumbnailTextureCoroutine_003Ed__76))]
		private global::System.Collections.IEnumerator OnDownloadThumbnailTextureCoroutine(ProfileSelectCell cell, string imagePath)
		{
			_003COnDownloadThumbnailTextureCoroutine_003Ed__76 obj = new _003COnDownloadThumbnailTextureCoroutine_003Ed__76(0);
			obj.cell = cell;
			obj.imagePath = imagePath;
			return obj;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003COnDownloadThumbnailTextureCoroutine_003Ed__76 : global::System.Collections.Generic.IEnumerator<object>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal object _003C_003E2__current;

			public ProfileSelectCell cell;

			public string imagePath;

			internal _003C_003Ec__DisplayClass76_0 _003C_003E8__1;

			object global::System.Collections.Generic.IEnumerator<object>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003COnDownloadThumbnailTextureCoroutine_003Ed__76(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
			}

			public bool MoveNext()
			{
				switch (_003C_003E1__state)
				{
				case 0:
				{
					_003C_003E1__state = -1;
					_003C_003E8__1 = new _003C_003Ec__DisplayClass76_0();
					_003C_003E8__1.cell = cell;
					_003C_003E8__1.cell.SetActiveLoadIndicator(active: true);
					global::UnityEngine.NetworkReachability internetReachability = global::UnityEngine.Application.internetReachability;
					if (internetReachability == global::UnityEngine.NetworkReachability.NotReachable)
					{
						return (byte)(internetReachability & (global::UnityEngine.NetworkReachability)0xFF) != 0;
					}
					_003C_003E2__current = CustomProfileUtility.GetCacheOrDownloadProfileThumbnailTexture(imagePath, (global::UnityEngine.Texture2D _tex) =>
					{
						_003C_003E8__1.cell.SetTexture(_tex);
					});
					_003C_003E1__state = 1;
					return true;
				}
				case 1:
				{
					_003C_003Ec__DisplayClass76_0 obj = _003C_003E8__1;
					_003C_003E1__state = -1;
					obj.cell.SetActiveLoadIndicator(active: false);
					break;
				}
				}
				return false;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal sealed class _003C_003Ec__DisplayClass76_0
		{
			public ProfileSelectCell cell;

			internal void _003COnDownloadThumbnailTextureCoroutine_003Eb__0(global::UnityEngine.Texture2D _tex)
			{
				cell.SetTexture(_tex);
			}
		}
	}
}
