using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.FSM;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.CustomProfile
{
	public class ScreenLayerCustomProfileCardEditor : global::Sekai.ScreenLayer
	{
		public class BootArgs
		{
			public int ProfileId { get; }

			public int CardId { get; }

			public int Seq { get; }

			public ProfileCardData ReferenceData { get; }

			public BootArgs(int groupId, int cardId, int seq)
			{
				ProfileId = groupId;
				CardId = cardId;
				Seq = seq;
			}

			public BootArgs(int profileId, int cardId, int seq, ProfileCardData reference)
			{
				ReferenceData = reference;
				ProfileId = profileId;
				CardId = cardId;
				Seq = seq;
			}

			public BootArgs(ProfileCardData referenceData)
			{
				ReferenceData = referenceData;
				ProfileId = 0;
				CardId = 0;
			}
		}

		private readonly float MIN_INTERVAL_TIME_SEC = 0.1f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		[global::UnityEngine.SerializeField]
		private EditCategoryList categoryList;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsToggle snapToggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsToggle hierarchyVisibleToggle;

		[global::UnityEngine.SerializeField]
		private ProfileCardView profileCardView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton saveButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton revertButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton previewButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton redoButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton undoButton;

		[global::UnityEngine.SerializeField]
		private PointerHandle redoHandler;

		[global::UnityEngine.SerializeField]
		private PointerHandle undoHandler;

		[global::UnityEngine.SerializeField]
		private EditTargetUtilityButtonGroup editButtonGroup;

		[global::UnityEngine.SerializeField]
		private FrameViewController frameViewController;

		[global::UnityEngine.SerializeField]
		private global::Sekai.DynamicAtlasStudio dynamicAtlasStudio;

		[global::UnityEngine.SerializeField]
		private PreviewScreen previewScreen;

		[global::UnityEngine.SerializeField]
		private ProfileCardWorkSpaceView workSpaceView;

		[global::UnityEngine.SerializeField]
		private ContentHierarchyView hierarchyView;

		[global::UnityEngine.SerializeField]
		private SaveNoticeView saveNoticeView;

		[global::UnityEngine.SerializeField]
		private CustomProfileMenu menu;

		[global::UnityEngine.SerializeField]
		private ScreenShotEffect screenShotEffect;

		private int beginOrderLayer;

		private global::Sekai.FSM.StateMachine<global::Sekai.CustomProfile.CardEditorStateType> stateMachine;

		private EditCommandController commandController;

		private global::UnityEngine.EventSystems.EventSystem eventSystem;

		private global::UnityEngine.EventSystems.PointerEventData cachedPointerEventData;

		private global::System.Collections.Generic.Stack<global::System.Action<bool>> backActionQueue;

		private ProfileCardData profileCardData;

		private global::System.Collections.Generic.HashSet<global::Sekai.CustomProfile.ContentCategoryType> openScreenSet;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterResource> otherImageMasterData;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterResource> otherImageMasterDataTable;

		private global::Sekai.GetUserProfileResponse userProfileData;

		public BootArgs BootData { get; private set; }

		public IProfileContentSelectable CurrentContentSelector { get; set; }

		public CustomProfileSelectorSubWindowBase CurrentSelectorWindow { get; set; }

		public ProfileContentViewBase EditTarget { get; private set; }

		public int PlacedContentCount => profileCardView.ContentCount;

		public global::UnityEngine.Rect ProfileCardRect => profileCardView.RectTransform.rect;

		public global::UnityEngine.RectTransform ProfileCardRectTransform => profileCardView.RectTransform;

		public EditTargetUtilityButtonGroup EditButtonGroup => editButtonGroup;

		public FrameViewController FrameViewController => frameViewController;

		public ProfileCardWorkSpaceView WorkSpaceView => workSpaceView;

		public global::Sekai.DynamicAtlasStudio DynamicAtlasStudio => dynamicAtlasStudio;

		public PreviewScreen PreviewScreen => previewScreen;

		public bool IsSelectFromHierarchy { get; set; }

		public bool UseSnaoControl => snapToggle.ToggleState == global::Sekai.UIPartsToggleBase.State.On;

		public global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.ResourceType, global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource>> UserResourceTable { get; private set; }

		public bool IsSaving { get; set; }

		public bool LatestSaveResult { get; set; }

		public bool EnableSavedNotice { get; private set; } = true;

		private CustomProfileSelectMemberSubWindow.FilterSortData _memberSelectFilterSortData = new CustomProfileSelectMemberSubWindow.FilterSortData();

		private readonly global::System.Collections.Generic.Dictionary<long, global::Sekai.UserHonor> userHonorTable = new global::System.Collections.Generic.Dictionary<long, global::Sekai.UserHonor>();

		private readonly global::System.Collections.Generic.Dictionary<long, global::Sekai.UserBondsHonor> userBondsHonorTable = new global::System.Collections.Generic.Dictionary<long, global::Sekai.UserBondsHonor>();

		public void ChangeStateTo(CardEditorStateType to)
		{
			stateMachine.ChangeTo(to);
		}

		public ProfileContentViewBase GetPlacedContentOf(int index)
		{
			ProfileContentViewBase profileContentViewBase = profileCardView.GetContentOf(index);
			if (profileContentViewBase is IScrollableContent scrollableContent)
			{
				scrollableContent.SetEnableVerticalScroll(vertical: false);
				profileContentViewBase = ((scrollableContent != null) ? profileContentViewBase : null);
			}
			if (profileContentViewBase is IClickableContent clickableContent)
			{
				clickableContent.SetEnableButton(enable: false);
				profileContentViewBase = ((clickableContent != null) ? profileContentViewBase : null);
			}
			return profileContentViewBase;
		}

		public void OnFinishLoadRenderInfo(global::Sekai.DynamicAtlasStudio.RendererInfo info)
		{
			dynamicAtlasStudio.AddRenderInfo(info);
		}

		public void ApplyToCard(ProfileContentViewBase content)
		{
			ApplyToCard(content, global::UnityEngine.Vector3.zero, global::UnityEngine.Quaternion.identity);
		}

		public void ApplyToCard(ProfileContentViewBase content, global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotation)
		{
			content.RectTransform.SetParent(profileCardView.RectTransform, worldPositionStays: false);
			content.RectTransform.localPosition = position;
			content.RectTransform.rotation = rotation;
			content.Layer = profileCardView.ContentCount;
			global::UnityEngine.Rect rect = profileCardView.RectTransform.rect;
			global::UnityEngine.Rect rect2 = content.RectTransform.rect;
			global::UnityEngine.RectTransform rectTransform = content.RectTransform;
			float num = global::UnityEngine.Vector3.one.x;
			float num2 = global::UnityEngine.Vector3.one.y;
			float num3 = global::UnityEngine.Vector3.one.z;
			if ((rect.width < rect2.width) | (rect.height < rect2.height))
			{
				float num4 = ((!(rect.width / rect2.width < rect.height / rect2.height)) ? (rect.height / rect2.height) : (rect.width / rect2.width)) * num;
				float num5 = ((!(rect.width / rect2.width < rect.height / rect2.height)) ? (rect.height / rect2.height) : (rect.width / rect2.width)) * num2;
				num3 = ((!(rect.width / rect2.width < rect.height / rect2.height)) ? (rect.height / rect2.height) : (rect.width / rect2.width)) * num3;
				num2 = num5;
				num = num4;
			}
			rectTransform.localScale = new global::UnityEngine.Vector3
			{
				x = num,
				y = num2,
				z = num3
			};
			ExecuteControlCommand(new CreateCommand(content, content.Layer));
			profileCardView.AddContent(content);
			SelectEditTarget(content, isPlaySound: false, isSelectFromHierarchy: false);
			OnChangePlaceStatus();
			if (hierarchyView.IsActivate)
			{
				hierarchyView.AddContentToFront(content);
				hierarchyView.SelectTo(0, autoScrollSelectContent: true);
			}
		}

		public void DuplicateContentToCard(ProfileContentViewBase source)
		{
			ProfileContentViewBase profileContentViewBase = DuplicateContent(source);
			if (profileContentViewBase != null)
			{
				profileContentViewBase.transform.SetParent(profileCardView.RectTransform, worldPositionStays: false);
				global::UnityEngine.Vector2 anchoredPosition = source.RectTransform.anchoredPosition;
				global::UnityEngine.Vector3 localScale = source.RectTransform.localScale;
				global::UnityEngine.Vector3 vector = source.RectTransform.localRotation.eulerAngles;
				global::UnityEngine.Vector3 vector2 = vector;
				global::UnityEngine.RectTransform rectTransform = profileContentViewBase.RectTransform;
				float x = global::UnityEngine.Vector2.one.x;
				float y = global::UnityEngine.Vector2.one.y;
				rectTransform.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = anchoredPosition.x + x * 30f,
					y = anchoredPosition.y + y * 30f
				};
				profileContentViewBase.RectTransform.localScale = localScale;
				profileContentViewBase.RectTransform.localRotation = global::UnityEngine.Quaternion.Euler(vector2.x, vector2.y, vector2.z);
				profileCardView.AddContent(profileContentViewBase);
				SelectEditTarget(profileContentViewBase, isPlaySound: false, isSelectFromHierarchy: false);
				OnChangePlaceStatus();
				if (hierarchyView.IsActivate)
				{
					hierarchyView.AddContentToFront(profileContentViewBase);
					hierarchyView.SelectTo(0, autoScrollSelectContent: true);
				}
				ExecuteControlCommand(new DuplicateCommand(profileContentViewBase));
			}
			else
			{
				global::CP.LogUtility.LogError($"ContentTypeの値が一致しませんでした。contentType : {source.Type}");
			}
		}

		private ProfileContentViewBase DuplicateContent(IContentAccesable source)
		{
			ContentType type = source.Type;
			if ((uint)(type + -6) <= 8u)
			{
				switch (type + -6)
				{
				case ContentType.Other:
				{
					bool flag4 = source is IconShapeContentView;
					if (!flag4)
					{
						break;
					}
					IconShapeContentView iconShapeContentView = source as IconShapeContentView;
					if (!flag4)
					{
						return null;
					}
					return CustomProfileUtility.InstantiateIconShapeContent(new GenerateIconShapeData(iconShapeContentView.DataId, iconShapeContentView.MainColorId, iconShapeContentView.MainAlpha));
				}
				case ContentType.Text:
				{
					ImageContentView iconItemContent = source as ImageContentView;
					if (source is ImageContentView)
					{
						ImageContentView imageContentView3 = source as ImageContentView;
					}
					if (iconItemContent is null)
					{
						break;
					}
					global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileMaterialResource> customProfileMaterialResources = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileMaterialResources;
					if (customProfileMaterialResources == null)
					{
						return null;
					}
					global::Sekai.MasterCustomProfileMaterialResource masterCustomProfileMaterialResource = customProfileMaterialResources.FirstOrDefault((global::Sekai.MasterCustomProfileMaterialResource x) =>
					{
						ImageContentView imageContentView5 = iconItemContent;
						return x.id == imageContentView5.DataId;
					});
					if (masterCustomProfileMaterialResource == null)
					{
						return null;
					}
					return CustomProfileUtility.InstantiateImageContent(ContentType.IconItem, new GenerateImageData(viewName: CustomProfileUtility.BuildIconViewName(ContentType.IconItem, masterCustomProfileMaterialResource.name, null), id: masterCustomProfileMaterialResource.id, assetBundleName: masterCustomProfileMaterialResource.resourceLoadVal, fileName: masterCustomProfileMaterialResource.fileName));
				}
				case ContentType.Honor:
				{
					ImageContentView memberIconContent = source as ImageContentView;
					if (source is ImageContentView)
					{
						ImageContentView imageContentView = source as ImageContentView;
					}
					if (memberIconContent is null)
					{
						break;
					}
					global::System.Collections.Generic.List<global::Sekai.MasterCustomProfileCharacterIconResource> customProfileCharacterIconResources = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileCharacterIconResources;
					if (customProfileCharacterIconResources == null)
					{
						return null;
					}
					global::Sekai.MasterCustomProfileCharacterIconResource masterCustomProfileCharacterIconResource = customProfileCharacterIconResources.FirstOrDefault((global::Sekai.MasterCustomProfileCharacterIconResource x) =>
					{
						ImageContentView imageContentView5 = memberIconContent;
						return x.id == imageContentView5.DataId;
					});
					if (masterCustomProfileCharacterIconResource == null)
					{
						return null;
					}
					return CustomProfileUtility.InstantiateImageContent(ContentType.MemberIcon, new GenerateImageData(viewName: CustomProfileUtility.BuildIconViewName(ContentType.MemberIcon, masterCustomProfileCharacterIconResource.name, null), id: masterCustomProfileCharacterIconResource.id, assetBundleName: masterCustomProfileCharacterIconResource.resourceLoadVal, fileName: masterCustomProfileCharacterIconResource.fileName));
				}
				case ContentType.CardMember:
				{
					bool flag6 = source is ImageContentView;
					if (!flag6)
					{
						break;
					}
					ImageContentView imageContentView4 = source as ImageContentView;
					if (!flag6)
					{
						return null;
					}
					return CustomProfileUtility.InstantiateStampContent(new GenerateStampData(imageContentView4.DataId));
				}
				case ContentType.StandMember:
				{
					GenerateCollectionData generateCollectionData;
					if (source is ImageContentView)
					{
						generateCollectionData = new GenerateCollectionData((source as ImageContentView).DataId, 0);
					}
					else
					{
						if (!(source is CollectionCustomPrefabContentView))
						{
							break;
						}
						generateCollectionData = new GenerateCollectionData((source as CollectionCustomPrefabContentView).CollectionData);
					}
					if (generateCollectionData == null)
					{
						break;
					}
					return CustomProfileUtility.InstantiateCollectionContent(generateCollectionData);
				}
				case ContentType.StoryBackground:
				{
					bool flag7 = source is ShapeContentView;
					if (!flag7)
					{
						break;
					}
					ShapeContentView shapeContentView = source as ShapeContentView;
					if (!flag7)
					{
						return null;
					}
					return CustomProfileUtility.InstantiateShapeContent(new GenerateShapeData(shapeContentView.DataId, shapeContentView.MainColorId, shapeContentView.OutlineColorId, shapeContentView.MainAlpha, shapeContentView.OutlineAlpha, shapeContentView.OutlineSize));
				}
				case ContentType.GeneralBackground:
				{
					bool flag5 = source is ImageContentView;
					if (flag5)
					{
						ImageContentView imageContentView2 = source as ImageContentView;
						if (!flag5)
						{
							return null;
						}
						if (otherImageMasterDataTable.TryGetValue(imageContentView2.DataId, out var value3))
						{
							return CustomProfileUtility.InstantiateImageContent(ContentType.Other, new GenerateImageData(value3.id, value3.resourceLoadVal, value3.fileName, value3.name));
						}
					}
					break;
				}
				case ContentType.General:
				{
					bool flag3 = source is TextContentView;
					if (!flag3)
					{
						break;
					}
					TextContentView textContentView = source as TextContentView;
					if (!flag3)
					{
						return null;
					}
					return CustomProfileUtility.InstantiateTextContent(new GenerateTextData(textContentView.Value, textContentView.FontId, (int)textContentView.Align, textContentView.FontSize, textContentView.OutlineSize, textContentView.FontColorId, textContentView.OutlineColorId, textContentView.LineSpacing));
				}
				default:
				{
					bool flag = source is HonorContentView;
					if (!flag)
					{
						break;
					}
					HonorContentView honorContentView = source as HonorContentView;
					if (!flag)
					{
						return null;
					}
					global::Sekai.UserBondsHonor value2;
					if (honorContentView.Honor.Type == global::Sekai.HonorType.normal)
					{
						if (userHonorTable.TryGetValue(honorContentView.DataId, out var value))
						{
							return CustomProfileUtility.InstantiateHonorContent(new GenerateHonorData(honorContentView.DataId, value.level, fullSize: honorContentView.FullSize, honorBackgroundId: honorContentView.Customize.BackgroundId, honorWordId: honorContentView.Customize.WordId, missionProgress: honorContentView.MissionProgress));
						}
					}
					else if (userBondsHonorTable.TryGetValue(honorContentView.DataId, out value2))
					{
						global::Sekai.UIPartsBondsHonorImage uIPartsBondsHonorImage = honorContentView.Honor as global::Sekai.UIPartsBondsHonorImage;
						global::Sekai.HonorViewType viewType = uIPartsBondsHonorImage.ViewType;
						bool inverse;
						bool useUnitVirtualSinger;
						switch (viewType)
						{
						case global::Sekai.HonorViewType.reverse:
							inverse = true;
							useUnitVirtualSinger = viewType == global::Sekai.HonorViewType.reverse_unit_virtual_singer;
							break;
						default:
							inverse = viewType == global::Sekai.HonorViewType.reverse_unit_virtual_singer;
							useUnitVirtualSinger = viewType == global::Sekai.HonorViewType.reverse_unit_virtual_singer;
							break;
						case global::Sekai.HonorViewType.normal_unit_virtual_singer:
						{
							bool flag2 = viewType == global::Sekai.HonorViewType.reverse_unit_virtual_singer;
							useUnitVirtualSinger = true;
							inverse = flag2;
							break;
						}
						}
						return CustomProfileUtility.InstantiateHonorContent(new GenerateHonorData(honorContentView.DataId, value2.level, 0, uIPartsBondsHonorImage.WordId, honorContentView.FullSize, inverse, useUnitVirtualSinger));
					}
					break;
				}
				}
			}
			return null;
		}

		public void SelectEditTarget(ProfileContentViewBase content, bool isPlaySound, bool isSelectFromHierarchy)
		{
			global::Sekai.FSM.StateMachine<global::Sekai.CustomProfile.CardEditorStateType> stateMachine = this.stateMachine;
			if (stateMachine.CurrentKey == CardEditorStateType.EditContent)
			{
				stateMachine.Exit();
			}
			EditTarget = content;
			bool flag = EditTarget != null;
			CardEditorStateType to;
			if (!flag)
			{
				to = (flag ? CardEditorStateType.EditContent : CardEditorStateType.Top);
			}
			else if (!isPlaySound)
			{
				to = (flag ? CardEditorStateType.EditContent : CardEditorStateType.Top);
			}
			else
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
				to = CardEditorStateType.EditContent;
			}
			ChangeStateTo(to);
			if (hierarchyView.IsActivate)
			{
				if (TryGetIndexInValidContents(content, out var index))
				{
					ContentHierarchyView contentHierarchyView = hierarchyView;
					global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> sortedAllValidContents = GetSortedAllValidContents();
					if (contentHierarchyView is null)
					{
						throw new global::System.NullReferenceException();
					}
					contentHierarchyView.SelectTo(sortedAllValidContents.Count + ~index, !isSelectFromHierarchy);
				}
				else
				{
					global::CP.LogUtility.LogError("選択された要素に対応するインデックスが見つかりません");
				}
			}
			IsSelectFromHierarchy = isSelectFromHierarchy;
		}

		public void DeselectEditTarget()
		{
			if (hierarchyView.IsActivate)
			{
				hierarchyView.DeselectAll();
			}
			EditTarget = null;
		}

		public void DestroyContentInCard(IContentAccesable content)
		{
			ExecuteControlCommand(new DestroyCommand(content));
		}

		public void ExecuteControlCommand(EditCommandBase command)
		{
			commandController.Execute(command);
			UpdateUndoRedoStatus();
		}

		public bool TryGetRaycastHitAllContent(global::UnityEngine.Vector2 screenPosition, bool enableLockAnimation, out global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> hitContents, out bool onlyHitEmptySpace, out bool hitMenu)
		{
			onlyHitEmptySpace = false;
			hitMenu = false;
			cachedPointerEventData.position = screenPosition;
			global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult> list = new global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult>();
			global::UnityEngine.EventSystems.EventSystem.current.RaycastAll(cachedPointerEventData, list);
			hitContents = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase>(list.Count);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> list2 = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase>(list.Count);
			bool flag;
			FrameViewController frameViewController;
			int num2;
			if (list.Count >= 1)
			{
				int num = 0;
				flag = false;
				frameViewController = null;
				while (true)
				{
					global::UnityEngine.EventSystems.RaycastResult raycastResult = list[num];
					ProfileContentViewBase component = raycastResult.gameObject.GetComponent<ProfileContentViewBase>();
					if (component != null && component.IsValid && (component.Alpha >= 1f || component == EditTarget))
					{
						if (component.Lock)
						{
							flag = flag || (hitContents.Count <= 0 && frameViewController == null);
							list2.Add(component);
						}
						else
						{
							hitContents.Add(component);
						}
					}
					else if (!(raycastResult.gameObject.GetComponent<MenuTag>() != null) && !(raycastResult.gameObject.GetComponent<global::UnityEngine.UI.ScrollRect>() != null))
					{
						if (EditTarget != null && EditTarget.IsValid && frameViewController == null && !EditTarget.Lock)
						{
							frameViewController = list[num].gameObject.GetComponent<FrameViewController>();
						}
					}
					else
					{
						hitMenu = true;
					}
					if (num + 1 >= list.Count)
					{
						break;
					}
					num++;
				}
				num2 = ((!hitMenu && flag) ? (((list2.Count > 0) ? 1 : 0) & 1) : 0);
			}
			else
			{
				flag = false;
				frameViewController = null;
				num2 = 0;
			}
			if (((enableLockAnimation ? 1 : 0) & num2) != 0)
			{
				workSpaceView.SafePlayLockAlphaAnimation(list2[0]);
			}
			else if (!flag && enableLockAnimation)
			{
				workSpaceView.StopLockAlphaAnimation();
			}
			if (frameViewController != null)
			{
				hitContents.Add(EditTarget);
			}
			bool flag2 = (onlyHitEmptySpace = list.Count >= 1 && list[0].gameObject.GetComponent<EditEmptySpaceTag>() != null);
			onlyHitEmptySpace = (byte)(sbyte)((uint)(byte)((hitContents.Count <= 0) ? ((byte)(((!hitMenu) ? 1 : 0) & 1)) : 0) | (flag2 ? 1u : 0u)) != 0;
			return hitContents.Count > 0;
		}

		public ProfileCardView DuplicateProfileCardView(global::UnityEngine.Transform parent)
		{
			return UnityEngine.Object.Instantiate(profileCardView, parent);
		}

		public void CompletedSaveNotice(ref global::UnityEngine.Texture2D texture, ProfileCardData newCardData)
		{
			if (saveNoticeView.IsPlaying)
			{
				saveNoticeView.Stop();
			}
			saveNoticeView.Play(ref texture);
			profileCardData = newCardData;
		}

		public void DeselectCategoryButton()
		{
			categoryList.AllDeselect();
		}

		public void UpdateSelectContentStatus()
		{
			if (EditTarget == null)
			{
				return;
			}
			ProfileContentViewBase profileContentViewBase = EditTarget;
			if (profileContentViewBase.Lock)
			{
				editButtonGroup.Hide();
			}
			else
			{
				bool isValid = profileContentViewBase.IsValid;
				EditTargetUtilityButtonGroup editTargetUtilityButtonGroup = editButtonGroup;
				if (!isValid)
				{
					editTargetUtilityButtonGroup.Hide();
				}
				else
				{
					editTargetUtilityButtonGroup.Show();
				}
			}
			frameViewController.ChangeEnableStatus(EditTarget);
		}

		public void PushBackButtonCallback(global::System.Action<bool> callback)
		{
			backActionQueue.Push(callback);
			if (global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride == null)
			{
				global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = (bool _isWaitAnimation) =>
				{
					StartCoroutine(OverwriteBackCallBackCoroutine(_isWaitAnimation));
				};
			}
		}

		public void PopBackButtonCallback()
		{
			backActionQueue.Pop();
		}

		public void UpdateHierarchy()
		{
			if (!hierarchyView.IsActivate)
			{
				return;
			}
			hierarchyView.UpdateView(GetSortedAllValidContents());
			if (EditTarget != null)
			{
				int index;
				if (!EditTarget.IsValid)
				{
					hierarchyView.DeselectAll();
				}
				else if (!TryGetIndexInValidContents(EditTarget, out index))
				{
					hierarchyView.DeselectAll();
				}
				else
				{
					hierarchyView.SelectTo(GetSortedAllValidContents().Count + ~index, autoScrollSelectContent: true);
				}
			}
			else
			{
				hierarchyView.DeselectAll();
			}
		}

		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> GetContentsTypeOf(ContentType type)
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> list = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase>(this.profileCardView.ContentCount);
			ProfileCardView profileCardView = this.profileCardView;
			for (int num = 0; num < profileCardView.ContentCount; num++)
			{
				ProfileContentViewBase contentOf = this.profileCardView.GetContentOf(num);
				if (contentOf.Type == type)
				{
					list.Add(contentOf);
				}
				profileCardView = this.profileCardView;
			}
			return list;
		}

		public void SafeOpenEditParamScreen(ProfileContentViewBase editTarget)
		{
			if (editTarget == null || (editTarget.Type != ContentType.Text && editTarget.Type != ContentType.Shape && editTarget.Type != ContentType.IconOther) || global::Sekai.ScreenManager.Instance.IsActiveDialog<CustomProfileEditParameterSubWindow>() || editTarget.Lock)
			{
				return;
			}
			categoryList.AllDeselect();
			switch (editTarget.Type)
			{
			case ContentType.Text:
				categoryList.Select(ContentCategoryType.Text);
				break;
			case ContentType.Shape:
				categoryList.Select(ContentCategoryType.Shape);
				break;
			case ContentType.IconOther:
				categoryList.Select(ContentCategoryType.Icon);
				break;
			}
			CustomProfileEditParameterSubWindow customProfileEditParameterSubWindow = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<CustomProfileEditParameterSubWindow>(null, null, allowCloseExternal: true, global::Sekai.DialogType.CustomProfileEditParameterSubWindow);
			customProfileEditParameterSubWindow.Setup(new CustomProfileSubWindowData(null, null, this, editTarget));
			if (!hierarchyView.IsActivate)
			{
				return;
			}
			customProfileEditParameterSubWindow.OnUpdateTarget = (ProfileContentViewBase target) =>
			{
				int num = GetSortedAllValidContents().FindIndex((ProfileContentViewBase x) => x == EditTarget);
				if ((uint)num >> 31 << 31 == 0)
				{
					ContentHierarchyView contentHierarchyView = hierarchyView;
					contentHierarchyView.RenameTo((contentHierarchyView.Elements?.Count ?? 0) + ~num, EditTarget.name);
				}
			};
		}

		public ProfileCardData BuildCardData()
		{
			this.profileCardView.SortContents();
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			int maxPlaceContentCount = CustomProfileUtility.MaxPlaceContentCount;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.GeneralData> list = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.GeneralData>((int)((uint)((maxPlaceContentCount >= 0) ? maxPlaceContentCount : (maxPlaceContentCount + 3)) >> 2 << 2) >> 2);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> list2 = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>((int)((uint)((maxPlaceContentCount >= 0) ? maxPlaceContentCount : (maxPlaceContentCount + 3)) >> 2 << 2) >> 2);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> list3 = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>((int)((uint)((maxPlaceContentCount >= 0) ? maxPlaceContentCount : (maxPlaceContentCount + 3)) >> 2 << 2) >> 2);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> list4 = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>((int)((uint)((maxPlaceContentCount >= 0) ? maxPlaceContentCount : (maxPlaceContentCount + 3)) >> 2 << 2) >> 2);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardData> list5 = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardData>((int)((uint)((maxPlaceContentCount >= 0) ? maxPlaceContentCount : (maxPlaceContentCount + 3)) >> 2 << 2) >> 2);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.HonorData> list6 = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.HonorData>((int)((uint)((maxPlaceContentCount >= 0) ? maxPlaceContentCount : (maxPlaceContentCount + 3)) >> 2 << 2) >> 2);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.TextData> list7 = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.TextData>((int)((uint)((maxPlaceContentCount >= 0) ? maxPlaceContentCount : (maxPlaceContentCount + 3)) >> 2 << 2) >> 2);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.CollectionData> list8 = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.CollectionData>((int)((uint)((maxPlaceContentCount >= 0) ? maxPlaceContentCount : (maxPlaceContentCount + 3)) >> 2 << 2) >> 2);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> list9 = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>((int)((uint)((maxPlaceContentCount >= 0) ? maxPlaceContentCount : (maxPlaceContentCount + 3)) >> 2 << 2) >> 2);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData> list10 = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData>((int)((uint)((maxPlaceContentCount >= 0) ? maxPlaceContentCount : (maxPlaceContentCount + 3)) >> 2 << 2) >> 2);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData> list11 = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData>((int)((uint)((maxPlaceContentCount >= 0) ? maxPlaceContentCount : (maxPlaceContentCount + 3)) >> 2 << 2) >> 2);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> list12 = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>((int)((uint)((maxPlaceContentCount >= 0) ? maxPlaceContentCount : (maxPlaceContentCount + 3)) >> 2 << 2) >> 2);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> list13 = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>((int)((uint)((maxPlaceContentCount >= 0) ? maxPlaceContentCount : (maxPlaceContentCount + 3)) >> 2 << 2) >> 2);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> list14 = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>((int)((uint)((maxPlaceContentCount >= 0) ? maxPlaceContentCount : (maxPlaceContentCount + 3)) >> 2 << 2) >> 2);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.IconShapeData> list15 = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.IconShapeData>((int)((uint)((maxPlaceContentCount >= 0) ? maxPlaceContentCount : (maxPlaceContentCount + 3)) >> 2 << 2) >> 2);
			ProfileCardView profileCardView = this.profileCardView;
			int num = 0;
			int num2 = 0;
			while (num < profileCardView.ContentCount)
			{
				ProfileContentViewBase contentOf = this.profileCardView.GetContentOf(num);
				if (contentOf.IsValid)
				{
					if (num2 >= 1)
					{
						contentOf.Layer -= num2;
					}
					ContentType type = contentOf.Type;
					if ((uint)(type + -1) <= 13u)
					{
						switch (type + -1)
						{
						case ContentType.IconItem:
							list15.Add(new IconShapeData(contentOf as IconShapeContentView));
							break;
						case ContentType.MemberIcon:
							list14.Add(new ImageData(contentOf as ImageContentView));
							break;
						case ContentType.Stamp:
							list13.Add(new ImageData(contentOf as ImageContentView));
							break;
						case ContentType.Collection:
							list12.Add(new ImageData(contentOf as ImageContentView));
							break;
						case ContentType.Shape:
							list8.Add(new CollectionData(contentOf));
							break;
						case ContentType.Other:
							list10.Add(new ShapeData(contentOf as ShapeContentView));
							break;
						case ContentType.Text:
							list9.Add(new ImageData(contentOf as ImageContentView));
							break;
						case ContentType.Honor:
							list7.Add(new TextData(contentOf as TextContentView));
							break;
						case ContentType.CardMember:
						{
							HonorContentView honorContentView = contentOf as HonorContentView;
							if (honorContentView.Honor.Type == global::Sekai.HonorType.normal)
							{
								list6.Add(new HonorData(honorContentView));
							}
							else
							{
								list11.Add(new BondsHonorData(honorContentView));
							}
							break;
						}
						case ContentType.StandMember:
							list5.Add(new CardData(contentOf as CardMemberContentViewBase));
							break;
						case ContentType.StoryBackground:
							list4.Add(new ImageData(contentOf as ImageContentView));
							break;
						case ContentType.GeneralBackground:
							list3.Add(new ImageData(contentOf as ImageContentView));
							break;
						case ContentType.General:
							list2.Add(new ImageData(contentOf as ImageContentView));
							break;
						default:
							list.Add(new GeneralData(contentOf as GeneralContentViewBase));
							break;
						}
					}
				}
				else
				{
					num2++;
				}
				profileCardView = this.profileCardView;
				num++;
			}
			return new ProfileCardData(list, list2, list3, list4, list5, list6, list11, list7, list8, list9, list10, list12, list13, list14, list15);
		}

		public void RemoveScreenEditParameterIfActive()
		{
			if (global::Sekai.ScreenManager.Instance.TryGetActiveDialog<CustomProfileEditParameterSubWindow>(out var dialog))
			{
				dialog.Close();
			}
		}

		public global::Sekai.UI.TextureFromUIFactory CreateImageFactory(global::UnityEngine.Vector2 generateImageSize)
		{
			global::Sekai.UI.TextureFromUIFactory textureFromUIFactory = UnityEngine.Object.Instantiate(global::UnityEngine.Resources.Load<global::Sekai.UI.TextureFromUIFactory>("CustomProfile/TextureFromUIFactory"));
			long num;
			if ((float)global::System.Math.Ceiling(generateImageSize.y) == float.PositiveInfinity)
			{
				num = long.MinValue;
			}
			else
			{
				float num2 = (float)global::System.Math.Ceiling(generateImageSize.y);
				num = (long)((ulong)(uint)((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0) << 32);
			}
			uint num3 = (uint)(num & 0xFFFFFFFFL);
			long num4;
			if ((float)global::System.Math.Ceiling(generateImageSize.x) == float.PositiveInfinity)
			{
				num4 = 2147483648L;
			}
			else
			{
				float num5 = (float)global::System.Math.Ceiling(generateImageSize.x);
				num4 = (uint)((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			int x = (int)num3 | (int)(num4 & 0xFFFFFFFFL);
			long num6;
			if ((float)global::System.Math.Ceiling(generateImageSize.y) == float.PositiveInfinity)
			{
				num6 = long.MinValue;
			}
			else
			{
				float num7 = (float)global::System.Math.Ceiling(generateImageSize.y);
				num6 = (long)((ulong)(uint)((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0) << 32);
			}
			uint num8 = (uint)((ulong)num6 >> 32);
			long num9;
			if ((float)global::System.Math.Ceiling(generateImageSize.x) == float.PositiveInfinity)
			{
				num9 = 2147483648L;
			}
			else
			{
				float num10 = (float)global::System.Math.Ceiling(generateImageSize.x);
				num9 = (uint)((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
			}
			textureFromUIFactory.Setup(new global::UnityEngine.Vector2Int(x, (int)num8 | (int)((ulong)num9 >> 32)), 0f);
			return textureFromUIFactory;
		}

		public async global::Cysharp.Threading.Tasks.UniTask ScreenShotAsync(global::Sekai.UI.TextureFromUIFactory imageFactory, global::System.Action<global::UnityEngine.Texture2D> finishCreatedTextureTask)
		{
			canvasGroup.interactable = false;
			ProfileCardView cloneCardView = DuplicateProfileCardView(imageFactory.Root);
			cloneCardView.RectTransform.localPosition = global::UnityEngine.Vector3.zero;
			global::UnityEngine.Vector2 renderTextureSize = imageFactory.RenderTextureSize;
			global::UnityEngine.Vector2 sizeDelta = cloneCardView.RectTransform.sizeDelta;
			global::UnityEngine.RectTransform rectTransform = cloneCardView.RectTransform;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			float x = global::UnityEngine.Vector3.one.x;
			rectTransform.localScale = new global::UnityEngine.Vector3
			{
				x = ((!(renderTextureSize.x / sizeDelta.x < renderTextureSize.y / sizeDelta.y)) ? (renderTextureSize.y / sizeDelta.y) : (renderTextureSize.x / sizeDelta.x)) * x,
				y = ((!(renderTextureSize.x / sizeDelta.x < renderTextureSize.y / sizeDelta.y)) ? (renderTextureSize.y / sizeDelta.y) : (renderTextureSize.x / sizeDelta.x)) * y,
				z = ((!(renderTextureSize.x / sizeDelta.x < renderTextureSize.y / sizeDelta.y)) ? (renderTextureSize.y / sizeDelta.y) : (renderTextureSize.x / sizeDelta.x)) * z
			};
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			global::UnityEngine.Texture2D createTexture = null;
			imageFactory.CreateAsync(cloneCardView, (global::UnityEngine.Texture2D _tex) =>
			{
				createTexture = _tex;
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => createTexture == null);
			finishCreatedTextureTask(createTexture);
			UnityEngine.Object.Destroy(cloneCardView.gameObject);
			canvasGroup.interactable = true;
		}

		private void OnPostScreenShotProcess(global::UnityEngine.Texture2D texture)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_PHOTO");
			try
			{
				// SekaiCP: saved as PNG under Pictures/SekaiCP (on Android 10+ that is the gallery, see CPStore.SavePicture).
				string path = global::Sekai.CPEditor.CPStore.SavePicture(texture.EncodeToPNG());
				global::UnityEngine.Debug.Log("[SekaiCP] card picture saved: " + path);
				screenShotEffect.Play(texture, () =>
				{
					UnityEngine.Object.Destroy(texture);
				});
			}
			catch (global::System.Exception ex)
			{
				UnityEngine.Object.Destroy(texture);
				global::CP.LogUtility.LogError("ScreenShot save failed: " + ex.Message);
			}
		}

		public void DestroyImageFactory(ref global::Sekai.UI.TextureFromUIFactory imageFactory)
		{
			imageFactory.Release();
			UnityEngine.Object.Destroy(imageFactory.gameObject);
		}

		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> GetSortedAllValidContents()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> list = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase>(this.profileCardView.ContentCount);
			this.profileCardView.SortContents();
			ProfileCardView profileCardView = this.profileCardView;
			for (int num = 0; num < profileCardView.ContentCount; num++)
			{
				ProfileContentViewBase contentOf = this.profileCardView.GetContentOf(num);
				if (!(contentOf == null) && contentOf.IsValid)
				{
					list.Add(contentOf);
				}
				profileCardView = this.profileCardView;
			}
			return list;
		}

		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> GetAllValidateContents()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> list = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase>(this.profileCardView.ContentCount);
			ProfileCardView profileCardView = this.profileCardView;
			for (int num = 0; num < profileCardView.ContentCount; num++)
			{
				ProfileContentViewBase contentOf = this.profileCardView.GetContentOf(num);
				if (!(contentOf == null) && contentOf.IsValid)
				{
					list.Add(contentOf);
				}
				profileCardView = this.profileCardView;
			}
			return list;
		}

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			global::Sekai.OutGameController.Instance.PlayBgm(global::Sekai.OutGameController.OutGameBgmType.CustomProfile);
			canvasGroup.blocksRaycasts = false;
			ProfileCardView profileCardView = this.profileCardView;
			IsSaving = false;
			LatestSaveResult = false;
			EnableSavedNotice = true;
			profileCardView.EnableAutoOrganize = true;
			openScreenSet = new global::System.Collections.Generic.HashSet<global::Sekai.CustomProfile.ContentCategoryType>();
			global::Sekai.ScreenManager.Instance.ShowBackground(global::Sekai.ScreenLayerBackground.BackgroundType.Common);
			backActionQueue = new global::System.Collections.Generic.Stack<global::System.Action<bool>>(3);
			eventSystem = global::UnityEngine.EventSystems.EventSystem.current;
			cachedPointerEventData = new global::UnityEngine.EventSystems.PointerEventData(eventSystem);
			global::Sekai.DynamicAtlasStudio dynamicAtlasStudio = this.dynamicAtlasStudio;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			if (dynamicAtlasStudio is null)
			{
				throw new global::System.NullReferenceException();
			}
			dynamicAtlasStudio.Setup(CustomProfileUtility.DYNAMIC_ATLAS_TEXTURE_SIZE, CustomProfileUtility.DYNAMIC_ATLAS_CAMERA_SIZE);
			commandController = new EditCommandController();
			stateMachine = new global::Sekai.FSM.StateMachine<global::Sekai.CustomProfile.CardEditorStateType>(5);
			stateMachine.Add(CardEditorStateType.Top, new EditorTopState(this));
			stateMachine.Add(CardEditorStateType.EditContent, new EditContentState(this));
			stateMachine.Add(CardEditorStateType.SelectContent, new SelectContentState(this));
			stateMachine.Add(CardEditorStateType.Preview, new PreviewCardState(this));
			stateMachine.Add(CardEditorStateType.Save, new SaveCardState(this));
			if (ScreenInsertDirection != global::Sekai.ScreenLayer.InsertDirection.Forward)
			{
				if (BootData == null)
				{
					BootData = new BootArgs(1, 1, 1);
					this.profileCardData = new ProfileCardData();
					ScreenBootDone();
				}
			}
			else
			{
				if (global::Sekai.ScreenManager.Instance.BootArgObject != null)
				{
					object bootArgObject = global::Sekai.ScreenManager.Instance.BootArgObject;
					BootData = ((bootArgObject == null) ? null : (bootArgObject as BootArgs));
					if (BootData == null)
					{
						BootData = new BootArgs(1, 1, 1);
					}
				}
				else
				{
					BootData = new BootArgs(1, 1, 1);
				}
				BootArgs bootArgs = BootData;
				ProfileCardData profileCardData = bootArgs.ReferenceData;
				if (profileCardData == null)
				{
					profileCardData = CustomProfileUtility.GetCardData(bootArgs.ProfileId, bootArgs.CardId);
				}
				this.profileCardData = profileCardData;
				global::UnityEngine.Coroutine coroutine = StartCoroutine(OnBootCoroutine());
			}
			UserResourceTable = new global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.ResourceType, global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource>>(11);
			int num = 0;
			while (true)
			{
				_003C_003Ec__DisplayClass120_0 obj = new _003C_003Ec__DisplayClass120_0();
				obj.resources = CustomProfileUtility.GetAllHasResourceUserData((ResourceType)num, BootData.ProfileId);
				if ((uint)(num + -1) <= 5u)
				{
					switch (num + -1)
					{
					case 5:
					{
						_003C_003Ec__DisplayClass120_6 obj8 = new _003C_003Ec__DisplayClass120_6();
						obj8.CS_0024_003C_003E8__locals6 = obj;
						_003C_003Ec__DisplayClass120_0 obj9 = obj8.CS_0024_003C_003E8__locals6;
						obj8.i = 0;
						int num8 = 0;
						while (true)
						{
							global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> list4 = obj9.resources;
							if (num8 >= list4.Count)
							{
								break;
							}
							UserCustomProfileResource userCustomProfileResource4 = list4[num8];
							ProfileCardData profileCardData5 = this.profileCardData;
							int quantity4 = userCustomProfileResource4.quantity;
							userCustomProfileResource4.quantity = profileCardData5.others.FindAll(obj8._003COnBoot_003Eb__5).Count + quantity4;
							int num9 = obj8.i;
							obj9 = obj8.CS_0024_003C_003E8__locals6;
							obj8.i = num9 + 1;
							num8 = num9 + 1;
						}
						break;
					}
					case 4:
					{
						_003C_003Ec__DisplayClass120_5 obj12 = new _003C_003Ec__DisplayClass120_5();
						obj12.CS_0024_003C_003E8__locals5 = obj;
						_003C_003Ec__DisplayClass120_0 obj13 = obj12.CS_0024_003C_003E8__locals5;
						obj12.i = 0;
						int num12 = 0;
						while (true)
						{
							global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> list6 = obj13.resources;
							if (num12 >= list6.Count)
							{
								break;
							}
							UserCustomProfileResource userCustomProfileResource6 = list6[num12];
							ProfileCardData profileCardData6 = this.profileCardData;
							int quantity6 = userCustomProfileResource6.quantity;
							userCustomProfileResource6.quantity = profileCardData6.others.FindAll(obj12._003COnBoot_003Eb__4).Count + quantity6;
							int num13 = obj12.i;
							obj13 = obj12.CS_0024_003C_003E8__locals5;
							obj12.i = num13 + 1;
							num12 = num13 + 1;
						}
						break;
					}
					case 3:
					{
						_003C_003Ec__DisplayClass120_4 obj4 = new _003C_003Ec__DisplayClass120_4();
						obj4.CS_0024_003C_003E8__locals4 = obj;
						_003C_003Ec__DisplayClass120_0 obj5 = obj4.CS_0024_003C_003E8__locals4;
						obj4.i = 0;
						int num4 = 0;
						while (true)
						{
							global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> list2 = obj5.resources;
							if (num4 >= list2.Count)
							{
								break;
							}
							UserCustomProfileResource userCustomProfileResource2 = list2[num4];
							ProfileCardData profileCardData3 = this.profileCardData;
							int quantity2 = userCustomProfileResource2.quantity;
							userCustomProfileResource2.quantity = profileCardData3.standMembers.FindAll(obj4._003COnBoot_003Eb__3).Count + quantity2;
							int num5 = obj4.i;
							obj5 = obj4.CS_0024_003C_003E8__locals4;
							obj4.i = num5 + 1;
							num4 = num5 + 1;
						}
						break;
					}
					case 2:
					{
						_003C_003Ec__DisplayClass120_3 obj10 = new _003C_003Ec__DisplayClass120_3();
						obj10.CS_0024_003C_003E8__locals3 = obj;
						_003C_003Ec__DisplayClass120_0 obj11 = obj10.CS_0024_003C_003E8__locals3;
						obj10.i = 0;
						int num10 = 0;
						while (true)
						{
							global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> list5 = obj11.resources;
							if (num10 >= list5.Count)
							{
								break;
							}
							UserCustomProfileResource userCustomProfileResource5 = list5[num10];
							global::System.Collections.Generic.List<global::Sekai.CustomProfile.CollectionData> collections = this.profileCardData.collections;
							int quantity5 = userCustomProfileResource5.quantity;
							userCustomProfileResource5.quantity = collections.FindAll(obj10._003COnBoot_003Eb__2).Count + quantity5;
							int num11 = obj10.i;
							obj11 = obj10.CS_0024_003C_003E8__locals3;
							obj10.i = num11 + 1;
							num10 = num11 + 1;
						}
						break;
					}
					case 1:
					{
						_003C_003Ec__DisplayClass120_2 obj6 = new _003C_003Ec__DisplayClass120_2();
						obj6.CS_0024_003C_003E8__locals2 = obj;
						_003C_003Ec__DisplayClass120_0 obj7 = obj6.CS_0024_003C_003E8__locals2;
						obj6.i = 0;
						int num6 = 0;
						while (true)
						{
							global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> list3 = obj7.resources;
							if (num6 >= list3.Count)
							{
								break;
							}
							UserCustomProfileResource userCustomProfileResource3 = list3[num6];
							ProfileCardData profileCardData4 = this.profileCardData;
							int quantity3 = userCustomProfileResource3.quantity;
							userCustomProfileResource3.quantity = profileCardData4.storyBackgrounds.FindAll(obj6._003COnBoot_003Eb__1).Count + quantity3;
							int num7 = obj6.i;
							obj7 = obj6.CS_0024_003C_003E8__locals2;
							obj6.i = num7 + 1;
							num6 = num7 + 1;
						}
						break;
					}
					default:
					{
						_003C_003Ec__DisplayClass120_1 obj2 = new _003C_003Ec__DisplayClass120_1();
						obj2.CS_0024_003C_003E8__locals1 = obj;
						_003C_003Ec__DisplayClass120_0 obj3 = obj2.CS_0024_003C_003E8__locals1;
						obj2.i = 0;
						int num2 = 0;
						while (true)
						{
							global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> list = obj3.resources;
							if (num2 >= list.Count)
							{
								break;
							}
							UserCustomProfileResource userCustomProfileResource = list[num2];
							ProfileCardData profileCardData2 = this.profileCardData;
							int quantity = userCustomProfileResource.quantity;
							userCustomProfileResource.quantity = profileCardData2.generalBackgrounds.FindAll(obj2._003COnBoot_003Eb__0).Count + quantity;
							int num3 = obj2.i;
							obj3 = obj2.CS_0024_003C_003E8__locals1;
							obj2.i = num3 + 1;
							num2 = num3 + 1;
						}
						break;
					}
					}
				}
				UserResourceTable.Add((ResourceType)num, obj.resources);
				if (num + 1 == 11)
				{
					break;
				}
				num++;
			}
			otherImageMasterData = CustomProfileUtility.GetAllOtherMasterData();
			otherImageMasterDataTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterResource>(otherImageMasterData.Count);
			foreach (MasterResource otherImageMasterDatum in otherImageMasterData)
			{
				otherImageMasterDataTable.Add(otherImageMasterDatum.id, otherImageMasterDatum);
			}
			userProfileData = CustomProfileUtility.GetClientUserProfileData();
			global::Sekai.UserHonor[] userHonors = userProfileData.userHonors;
			if (userHonors.Length >= 1)
			{
				long num14 = 0L;
				int num15 = 0;
				while (true)
				{
					global::Sekai.UserHonor userHonor = userHonors[(nint)num14];
					userHonorTable.Add(userHonor.honorId, userHonor);
					if (num15 + 1 >= userHonors.Length)
					{
						break;
					}
					num14 = (uint)(num15 + 1);
					num15++;
				}
			}
			global::Sekai.UserBondsHonor[] userBondsHonors = userProfileData.userBondsHonors;
			if (userBondsHonors.Length < 1)
			{
				return;
			}
			long num16 = 0L;
			int num17 = 0;
			while (true)
			{
				global::Sekai.UserBondsHonor userBondsHonor = userBondsHonors[(nint)num16];
				userBondsHonorTable.Add(userBondsHonor.bondsHonorId, userBondsHonor);
				if (num17 + 1 >= userBondsHonors.Length)
				{
					break;
				}
				num16 = (uint)(num17 + 1);
				num17++;
			}
		}

		protected override void OnInitComponent()
		{
			hierarchyView.RefreshParams();
			PushBackButtonCallback(OnCheckBackScreen);
			categoryList.Initialize();
			categoryList.OnSelected = OnSelectCategoryMenuType;
			_memberSelectFilterSortData = new CustomProfileSelectMemberSubWindow.FilterSortData();
			saveButton.onClick.AddListener(() =>
			{
				stateMachine.ChangeTo(CardEditorStateType.Save);
			});
			revertButton.onClick.AddListener(OnStartSelectRevertType);
			previewButton.onClick.AddListener(() =>
			{
				stateMachine.ChangeTo(CardEditorStateType.Preview);
			});
			PointerHandle pointerHandle = redoHandler;
			global::System.Delegate obj = global::System.Delegate.Combine(pointerHandle.OnDown, (global::System.Action<global::UnityEngine.EventSystems.PointerEventData, global::Sekai.CustomProfile.EditCommandType>)((global::UnityEngine.EventSystems.PointerEventData _eventData, EditCommandType type) =>
			{
				OnRedo();
				StartCoroutine(IntervalProcessCoroutine(OnRedo, () => redoHandler.IsDown && commandController.CanRedo, 0.3f, 0.02f));
			}));
			global::System.Action<global::UnityEngine.EventSystems.PointerEventData, global::Sekai.CustomProfile.EditCommandType> action;
			if (obj is not null)
			{
				action = obj as global::System.Action<global::UnityEngine.EventSystems.PointerEventData, global::Sekai.CustomProfile.EditCommandType>;
				if (action == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				action = null;
			}
			pointerHandle.OnDown = action;
			PointerHandle pointerHandle2 = undoHandler;
			global::System.Delegate obj2 = global::System.Delegate.Combine(pointerHandle2.OnDown, (global::System.Action<global::UnityEngine.EventSystems.PointerEventData, global::Sekai.CustomProfile.EditCommandType>)((global::UnityEngine.EventSystems.PointerEventData _eventData, EditCommandType type) =>
			{
				OnUndo();
				StartCoroutine(IntervalProcessCoroutine(OnUndo, () => undoButton.enabled && undoHandler.IsDown && commandController.CanUndo, 0.3f, 0.02f));
			}));
			global::System.Action<global::UnityEngine.EventSystems.PointerEventData, global::Sekai.CustomProfile.EditCommandType> action2;
			if (obj2 is not null)
			{
				action2 = obj2 as global::System.Action<global::UnityEngine.EventSystems.PointerEventData, global::Sekai.CustomProfile.EditCommandType>;
				if (action2 == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				action2 = null;
			}
			pointerHandle2.OnDown = action2;
			menu.Setup();
			menu.menuCleanButton.onClick.AddListener(OnStartSelectRevertType);
			menu.menuPreviewButton.onClick.AddListener(() =>
			{
				ChangeStateTo(CardEditorStateType.Preview);
			});
			menu.menuExportImageButton.onClick.AddListener(OnCheckSaveImagePermission);
			hierarchyVisibleToggle.OnToggleOn = () =>
			{
				OnOpenHierarchy();
			};
			hierarchyVisibleToggle.OnToggleOff = () =>
			{
				OnCloseHierarchy();
			};
			hierarchyVisibleToggle.Setup(global::Sekai.UIPartsToggleBase.State.Off);
			snapToggle.Setup(CustomProfileUtility.SnapToggleState);
			OnChangePlaceStatus();
			UpdateUndoRedoStatus();
			hierarchyView.gameObject.SetActive(value: false);
			editButtonGroup.gameObject.SetActive(value: false);
			frameViewController.gameObject.SetActive(value: false);
			previewScreen.gameObject.SetActive(value: false);
			EditTarget = null;
			stateMachine.ChangeTo(CardEditorStateType.Top);
		}

		protected override void OnScreenStart()
		{
			canvasGroup.blocksRaycasts = true;
			global::UnityEngine.Rect rect = profileCardView.RectTransform.rect;
			global::UnityEngine.Vector3 localPosition = profileCardView.RectTransform.localPosition;
			global::UnityEngine.Vector2 sizeDelta = hierarchyView.RectTransform.sizeDelta;
			hierarchyView.RectTransform.localPosition = new global::UnityEngine.Vector3
			{
				x = rect.width + rect.x - localPosition.x - sizeDelta.x,
				y = rect.height + rect.y - localPosition.y,
				z = 0f - localPosition.z
			};
			ContentHierarchyView contentHierarchyView = hierarchyView;
			if (!contentHierarchyView.IsMaximumSize)
			{
				contentHierarchyView.OnChangeSize(maximum: true);
			}
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			global::Sekai.UIPartsToggleBase.State snapToggleState = CustomProfileUtility.SnapToggleState;
			global::Sekai.UIPartsToggleBase.State toggleState = snapToggle.ToggleState;
			if (snapToggleState != toggleState)
			{
				CustomProfileUtility.SnapToggleState = toggleState;
			}
			canvasGroup.blocksRaycasts = false;
			RemoveScreenEditParameterIfActive();
			redoHandler.OnDown = null;
			undoHandler.OnDown = null;
			saveButton.onClick.RemoveAllListeners();
			revertButton.onClick.RemoveAllListeners();
			previewButton.onClick.RemoveAllListeners();
			undoButton.onClick.RemoveAllListeners();
			redoButton.onClick.RemoveAllListeners();
			menu.ReleaseAllButtonEvents();
			hierarchyVisibleToggle.OnToggleOff = null;
			hierarchyVisibleToggle.OnToggleOn = null;
			categoryList.OnSelected = null;
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
			global::Sekai.ScreenManager.Instance.HideBackground();
			global::Sekai.ScreenLayerHeader layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerHeader>(global::Sekai.MenuScreenType.Header);
			if (layerComponent != null)
			{
				layerComponent.ShowMenuButton();
			}
			stateMachine.Exit();
		}

		protected override void OnExited()
		{
			backActionQueue = null;
			if (saveNoticeView.IsPlaying)
			{
				saveNoticeView.Stop();
			}
			if (hierarchyView.IsActivate)
			{
				OnCloseHierarchy();
			}
			dynamicAtlasStudio.GetRendererInfo(out var rendererInfo);
			if (0 < rendererInfo.Count)
			{
				int num = 0;
				while (true)
				{
					UnityEngine.Object.Destroy(rendererInfo[num].Obj);
					if (num + 1 < rendererInfo.Count)
					{
						num++;
						continue;
					}
					break;
				}
			}
			userHonorTable.Clear();
			userBondsHonorTable.Clear();
			dynamicAtlasStudio.Release();
			profileCardView.Clear();
			commandController.Clear();
			stateMachine.Clear();
			openScreenSet.Clear();
			global::Sekai.OutGameController.Instance.PlayBgm(global::Sekai.OutGameController.OutGameBgmType.Area);
		}

		protected override void OnExitScene()
		{
		}

		private global::System.Collections.IEnumerator OnBootCoroutine()
		{
			categoryList.Interactable = false;
			if (!this.dynamicAtlasStudio.gameObject.activeSelf)
			{
				this.dynamicAtlasStudio.gameObject.SetActive(value: true);
			}
			this.profileCardView.EnableAutoOrganize = false;
			global::Sekai.GetUserProfileResponse clientUserProfileData = CustomProfileUtility.GetClientUserProfileData();
			ProfileCardData profileCardData = this.profileCardData;
			global::Sekai.DynamicAtlasStudio dynamicAtlasStudio = this.dynamicAtlasStudio;
			global::Cysharp.Threading.Tasks.UniTask<global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase content, global::Sekai.CustomProfile.ObjectData data)>> buildTask = CustomProfileUtility.BuildCardObjectsAsync(clientUserProfileData, profileCardData, dynamicAtlasStudio, dynamicAtlasStudio.AddRangeRenderInfo, ignoreHideContent: false, new global::System.Threading.CancellationTokenSource());
			global::UnityEngine.WaitForEndOfFrame waitForEndOfFrame = new global::UnityEngine.WaitForEndOfFrame();
			while (buildTask.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				yield return waitForEndOfFrame;
			}
			if (this is null)
			{
				throw new global::System.NullReferenceException();
			}
			CustomProfileUtility.ApplyBuildConentInCardView(buildData: new global::Cysharp.Threading.Tasks.UniTask<global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)>>.Awaiter(in buildTask).GetResult(), view: ref this.profileCardView);
			ProfileCardView profileCardView = this.profileCardView;
			for (int num = 0; num < profileCardView.ContentCount; num++)
			{
				ProfileContentViewBase contentOf = this.profileCardView.GetContentOf(num);
				if (contentOf.Type == ContentType.General)
				{
					GeneralContentViewBase generalContentViewBase = contentOf as GeneralContentViewBase;
					generalContentViewBase.Interactable = false;
					if (generalContentViewBase is IScrollableContent scrollableContent)
					{
						scrollableContent.SetEnableVerticalScroll(vertical: false);
					}
				}
				profileCardView = this.profileCardView;
			}
			yield return new global::UnityEngine.WaitForSeconds(0.1f);
			this.profileCardView.EnableAutoOrganize = true;
			categoryList.Interactable = true;
			ScreenBootDone();
		}

		private void Update()
		{
			if (!global::Sekai.ScreenManager.Instance.ExistsDialog() && !IsSaving && !redoHandler.IsDown && !undoHandler.IsDown)
			{
				stateMachine.Update();
			}
		}

		private void OnSelectCategoryMenuType(ContentCategoryType type)
		{
			if (type == ContentCategoryType.Invalid)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> sortedAllValidContents = GetSortedAllValidContents();
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			int count = sortedAllValidContents.Count;
			if (CustomProfileUtility.MaxPlaceContentCount > count)
			{
				if (type == ContentCategoryType.Text)
				{
					global::System.Collections.Generic.KeyValuePair<int, global::Sekai.CustomProfile.MasterTextColor> keyValuePair = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileTextColors.First();
					string text = global::Sekai.WordingManager.Get("WORD_INIT_TEMPLATE_TEXT");
					int id = keyValuePair.Value.id;
					TextContentView textContentView = CustomProfileUtility.InstantiateTextContent(new GenerateTextData(text, 1, 513, 24f, 0f, id, id, 0f));
					ApplyToCard(textContentView);
					if (textContentView != null)
					{
						EditTarget = textContentView;
						stateMachine.ChangeTo(CardEditorStateType.EditContent);
						SafeOpenEditParamScreen(textContentView);
					}
				}
				else
				{
					CreateSelectorSubWindow(type);
				}
			}
			else
			{
				categoryList.AllDeselect();
				CustomProfileUtility.OpneMaxPlaceContentCountDialog(null);
			}
		}

		private void CreateSelectorSubWindow(ContentCategoryType type)
		{
			CurrentSelectorWindow = CustomProfileUtility.CreateSelectorSubWindow(type, UserResourceTable, profileCardView);
			stateMachine.ChangeTo(CardEditorStateType.SelectContent);
			if (type == ContentCategoryType.Member)
			{
				(CurrentSelectorWindow as CustomProfileSelectMemberSubWindow).SetupFilterSortData(_memberSelectFilterSortData, (CustomProfileSelectMemberSubWindow.FilterSortData filterSortData) =>
				{
					_memberSelectFilterSortData = filterSortData;
				});
			}
		}

		private void UpdateUndoRedoStatus()
		{
			EditCommandController editCommandController = commandController;
			redoButton.interactable = editCommandController.CanRedo;
			global::Sekai.UI.CustomButton customButton = redoButton;
			if (customButton.interactable)
			{
				customButton.HideCover();
			}
			else
			{
				customButton.ShowCover();
			}
			EditCommandController editCommandController2 = commandController;
			undoButton.interactable = editCommandController2.CanUndo;
			global::Sekai.UI.CustomButton customButton2 = undoButton;
			if (customButton2.interactable)
			{
				customButton2.HideCover();
			}
			else
			{
				customButton2.ShowCover();
			}
			EditCommandController editCommandController3 = commandController;
			redoHandler.enabled = editCommandController3.CanRedo;
			EditCommandController editCommandController4 = commandController;
			undoHandler.enabled = editCommandController4.CanUndo;
		}

		private void OnCheckBackScreen(bool isWaitAnimation)
		{
			if (CustomProfileUtility.ExistDiffCardData(target: BuildCardData(), source: profileCardData))
			{
				CustomProfileUtility.OpenCheckBackScreenDialog((global::Sekai.CustomProfileCheckSaveDialog.SelectType _select) =>
				{
					switch (_select)
					{
					case global::Sekai.CustomProfileCheckSaveDialog.SelectType.Save:
						SaveAndReturnTopAsync();
						break;
					case global::Sekai.CustomProfileCheckSaveDialog.SelectType.NotSave:
						global::Sekai.ScreenManager.Instance.BackUIScreen(isWaitAnimation);
						break;
					case global::Sekai.CustomProfileCheckSaveDialog.SelectType.None:
					{
						ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor = this;
						screenLayerCustomProfileCardEditor.PushBackButtonCallback(screenLayerCustomProfileCardEditor.OnCheckBackScreen);
						break;
					}
					}
				});
			}
			else
			{
				global::Sekai.ScreenManager.Instance.BackUIScreen(isWaitAnimation);
			}
		}

		private void OnStartSelectRevertType()
		{
			CustomProfileUtility.OpenCleanupDialog(OnCheckRevertOf);
		}

		private void OnCheckRevertOf(bool revert)
		{
			if (revert)
			{
				commandController.AllUndo();
				commandController.Clear();
				UpdateUndoRedoStatus();
				OnChangePlaceStatus();
				UpdateHierarchy();
				stateMachine.ChangeTo(CardEditorStateType.Top);
			}
		}

		private void OnUndo()
		{
			commandController.Undo();
			if (!(EditTarget != null) || EditTarget.IsValid)
			{
				if (EditTarget != null && EditTarget.IsValid)
				{
					stateMachine.ChangeTo(CardEditorStateType.EditContent);
				}
			}
			else
			{
				stateMachine.ChangeTo(CardEditorStateType.Top);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_CANCEL");
			UpdateUndoRedoStatus();
			OnChangePlaceStatus();
			UpdateHierarchy();
		}

		private void OnRedo()
		{
			commandController.Redo();
			if (!(EditTarget != null) || EditTarget.IsValid)
			{
				if (EditTarget != null && EditTarget.IsValid)
				{
					stateMachine.ChangeTo(CardEditorStateType.EditContent);
				}
			}
			else
			{
				stateMachine.ChangeTo(CardEditorStateType.Top);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
			UpdateUndoRedoStatus();
			OnChangePlaceStatus();
			UpdateHierarchy();
		}

		private global::System.Collections.IEnumerator IntervalProcessCoroutine(global::System.Action action, global::System.Func<bool> continueCondition, float intervalTimeSec, float decreaseLoopPerSec)
		{
			while (continueCondition())
			{
				float num = intervalTimeSec;
				float time = num;
				while (num > 0f && continueCondition())
				{
					time -= global::UnityEngine.Time.deltaTime;
					yield return null;
					num = time;
				}
				if (continueCondition())
				{
					action();
				}
				float num2 = intervalTimeSec;
				float mIN_INTERVAL_TIME_SEC = MIN_INTERVAL_TIME_SEC;
				intervalTimeSec = ((!(num2 - decreaseLoopPerSec > mIN_INTERVAL_TIME_SEC)) ? mIN_INTERVAL_TIME_SEC : (num2 - decreaseLoopPerSec));
			}
		}

		private void OnChangePlaceStatus()
		{
			ProfileCardView profileCardView = this.profileCardView;
			int num = 0;
			int num2 = 0;
			while (num < profileCardView.ContentCount)
			{
				bool isValid = GetPlacedContentOf(num).IsValid;
				profileCardView = this.profileCardView;
				num++;
				num2 += (isValid ? 1 : 0);
			}
			workSpaceView.SetActiveNoPlaceText(num2 < 1);
		}

		private global::System.Collections.IEnumerator OverwriteBackCallBackCoroutine(bool isWaitAnimation)
		{
			yield return null;
			global::CP.SystemUtility.SafeCallback(backActionQueue.Pop(), isWaitAnimation);
			if (backActionQueue.Count >= 1)
			{
				global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = (bool _isWaitAnimation) =>
				{
					StartCoroutine(OverwriteBackCallBackCoroutine(_isWaitAnimation));
				};
			}
		}

		private void OnOpenHierarchy()
		{
			categoryList.AllDeselect();
			if (hierarchyView.IsActivate)
			{
				return;
			}
			hierarchyView.OnChangeState = (ContentHierarchyView.StateType _state) =>
			{
				if (_state == ContentHierarchyView.StateType.DeleteContent)
				{
					ChangeStateTo(CardEditorStateType.Top);
				}
			};
			hierarchyView.OnSelectedContent.AddListener((ContentHierarchyView.StateType _state, int _layer) =>
			{
				if (_state != ContentHierarchyView.StateType.DeleteContent)
				{
					int validateContentCount = profileCardView.ValidateContentCount;
					if (TryGetValidContentFromLayer(validateContentCount + ~_layer, out var result))
					{
						SelectEditTarget(result, isPlaySound: false, isSelectFromHierarchy: true);
						if (result.Lock && result.Alpha >= 1f)
						{
							workSpaceView.SafePlayLockAlphaAnimation(result);
						}
					}
					else
					{
						global::CP.LogUtility.LogError($"指定されたレイヤー番号は無効、もしくは存在しません [{validateContentCount + ~_layer}]");
					}
				}
			});
			hierarchyView.OnSelectedContentLock = (ContentHierarchyView.StateType _hierarchyState, int _layer, bool _enable) =>
			{
				int validateContentCount = profileCardView.ValidateContentCount;
				if (TryGetValidContentFromLayer(validateContentCount + ~_layer, out var result))
				{
					result.Lock = _enable;
					if (_hierarchyState == ContentHierarchyView.StateType.ReorderContent)
					{
						SelectEditTarget(result, isPlaySound: false, isSelectFromHierarchy: true);
						UpdateSelectContentStatus();
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"指定されたレイヤー番号は無効、もしくは存在しません [{validateContentCount + ~_layer}]");
				}
			};
			hierarchyView.OnSelectedContentVisible = (ContentHierarchyView.StateType _hierarchyState, int _layer, bool _enable) =>
			{
				int validateContentCount = profileCardView.ValidateContentCount;
				if (TryGetValidContentFromLayer(validateContentCount + ~_layer, out var result))
				{
					result.Alpha = ((!_enable) ? 0f : 1f);
					if (_hierarchyState == ContentHierarchyView.StateType.ReorderContent)
					{
						SelectEditTarget(result, isPlaySound: false, isSelectFromHierarchy: true);
						UpdateSelectContentStatus();
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"指定されたレイヤー番号は無効、もしくは存在しません [{validateContentCount + ~_layer}]");
				}
			};
			hierarchyView.reorderableList.OnBeginOrder.AddListener((int _layer) =>
			{
				int validateContentCount = profileCardView.ValidateContentCount;
				beginOrderLayer = validateContentCount + ~_layer;
				if (TryGetValidContentFromLayer(validateContentCount + ~_layer, out var result))
				{
					if (EditTarget != result)
					{
						SelectEditTarget(result, isPlaySound: false, isSelectFromHierarchy: true);
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"指定されたレイヤー番号は無効、もしくは存在しません [{beginOrderLayer}]");
				}
			});
			hierarchyView.reorderableList.OnUpdateOrder.AddListener((int _layer) =>
			{
				if (!(EditTarget == null))
				{
					int validateContentCount = this.profileCardView.ValidateContentCount;
					ProfileCardView profileCardView = this.profileCardView;
					int num2 = beginOrderLayer;
					int num3 = 0;
					int num4 = 0;
					while (num3 < profileCardView.ContentCount)
					{
						ProfileContentViewBase contentOf = this.profileCardView.GetContentOf(num3);
						if (!contentOf.IsValid)
						{
							num4 = ((contentOf.Layer <= validateContentCount + ~_layer) ? (num4 + 1) : num4);
						}
						profileCardView = this.profileCardView;
						if (profileCardView is null)
						{
							throw new global::System.NullReferenceException();
						}
						num3++;
					}
					EditTarget.Layer = (((uint)(num2 - (validateContentCount + ~_layer)) >> 31 << 31 != 0) ? (validateContentCount + ~_layer - num4) : (num4 + (validateContentCount + ~_layer)));
				}
			});
			hierarchyView.reorderableList.OnEndOrder.AddListener((int _layer) =>
			{
				if (!(EditTarget == null))
				{
					int validateContentCount = profileCardView.ValidateContentCount;
					if (TryGetValidContentFromLayer(validateContentCount + ~_layer, out var result))
					{
						if (beginOrderLayer != result.Layer)
						{
							ExecuteControlCommand(new ChangeLayerCommand(prevLayer: beginOrderLayer, accesable: EditTarget, newLayer: result.Layer));
						}
					}
					else
					{
						global::CP.LogUtility.LogError($"指定されたレイヤー番号は無効、もしくは存在しません [{validateContentCount + ~_layer}]");
					}
				}
			});
			hierarchyView.OnDestroyElements.AddListener((global::System.Collections.Generic.List<int> _layers) =>
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> sortedAllValidContents2 = GetSortedAllValidContents();
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.IContentAccesable> list = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.IContentAccesable>(sortedAllValidContents2.Count);
				if (_layers.Count >= 1)
				{
					int num2 = 0;
					while (true)
					{
						list.Add(sortedAllValidContents2[sortedAllValidContents2.Count + ~_layers[num2]]);
						if (num2 + 1 >= _layers.Count)
						{
							break;
						}
						num2++;
					}
					ExecuteControlCommand(new DestroyCommand(list));
					ChangeStateTo(CardEditorStateType.Top);
				}
				else
				{
					ExecuteControlCommand(new DestroyCommand(list));
					ChangeStateTo(CardEditorStateType.Top);
				}
			});
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> sortedAllValidContents = GetSortedAllValidContents();
			hierarchyView.Activate(sortedAllValidContents);
			if (EditTarget != null)
			{
				int num = sortedAllValidContents.FindIndex((ProfileContentViewBase x) => x == EditTarget);
				if ((uint)num >> 31 << 31 == 0)
				{
					ContentHierarchyView contentHierarchyView = hierarchyView;
					contentHierarchyView.SelectTo((contentHierarchyView.Elements?.Count ?? 0) + ~num, autoScrollSelectContent: true);
				}
			}
		}

		private void OnCloseHierarchy()
		{
			if (!hierarchyView.IsActivate)
			{
				return;
			}
			if (EditTarget != null)
			{
				ProfileContentViewBase profileContentViewBase = EditTarget;
				if (!profileContentViewBase.Lock)
				{
					if (!(profileContentViewBase.Alpha >= 1f))
					{
						DeselectEditTarget();
						ChangeStateTo(CardEditorStateType.Top);
					}
				}
				else
				{
					DeselectEditTarget();
					ChangeStateTo(CardEditorStateType.Top);
				}
			}
			hierarchyView.OnDestroyElements.RemoveAllListeners();
			hierarchyView.reorderableList.OnEndOrder.RemoveAllListeners();
			hierarchyView.reorderableList.OnUpdateOrder.RemoveAllListeners();
			hierarchyView.reorderableList.OnBeginOrder.RemoveAllListeners();
			hierarchyView.OnSelectedContentVisible = null;
			hierarchyView.OnSelectedContentLock = null;
			hierarchyView.OnSelectedContent.RemoveAllListeners();
			hierarchyView.Inactivate();
		}

		private bool TryGetValidContentFromLayer(int layer, out ProfileContentViewBase result)
		{
			result = null;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> sortedAllValidContents = GetSortedAllValidContents();
			int count = sortedAllValidContents.Count;
			int num;
			if (count >= 1)
			{
				num = 0;
				while (true)
				{
					if (layer != num)
					{
						if (count != num + 1)
						{
							num++;
							continue;
						}
						num++;
						break;
					}
					result = sortedAllValidContents[layer];
					break;
				}
			}
			else
			{
				num = 0;
			}
			return num < count;
		}

		private bool TryGetIndexInValidContents(ProfileContentViewBase targetContent, out int index)
		{
			index = -1;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> sortedAllValidContents = GetSortedAllValidContents();
			bool flag;
			if (sortedAllValidContents.Count >= 1)
			{
				int num = 0;
				flag = false;
				while (true)
				{
					if (sortedAllValidContents[num] != targetContent)
					{
						if (num + 1 < sortedAllValidContents.Count)
						{
							int num2 = num + 1;
							flag = (uint)(num + 1) >> 31 != 0;
							num = num2;
							continue;
						}
						flag = (uint)index >> 31 != 0;
						break;
					}
					index = num;
					break;
				}
			}
			else
			{
				flag = (uint)index >> 31 != 0;
			}
			return !flag;
		}

		private void OnCheckSaveImagePermission()
		{
			// SekaiCP: no gallery permission to ask for; the picture goes to Pictures/SekaiCP (CPStore.SavePicture).
			global::Sekai.UI.TextureFromUIFactory textureFromUIFactory = CreateImageFactory(profileCardView.RectTransform.sizeDelta);
			ScreenShotAsync(textureFromUIFactory, (global::UnityEngine.Texture2D _tex) =>
			{
				OnPostScreenShotProcess(_tex);
				DestroyImageFactory(ref textureFromUIFactory);
			}).Forget();
		}

		private async void SaveAndReturnTopAsync()
		{
			EnableSavedNotice = false;
			ChangeStateTo(CardEditorStateType.Save);
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => IsSaving);
			bool flag = LatestSaveResult;
			EnableSavedNotice = true;
			if (flag)
			{
				global::Sekai.ScreenManager.Instance.BackUIScreen();
			}
			else
			{
				PushBackButtonCallback(OnCheckBackScreen);
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass120_0
		{
			public global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> resources;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass120_6
		{
			public int i;

			public _003C_003Ec__DisplayClass120_0 CS_0024_003C_003E8__locals6;

			internal bool _003COnBoot_003Eb__5(ImageData x)
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> list = CS_0024_003C_003E8__locals6.resources;
				int index = i;
				return x.id == list[index].customProfileResourceId;
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass120_5
		{
			public int i;

			public _003C_003Ec__DisplayClass120_0 CS_0024_003C_003E8__locals5;

			internal bool _003COnBoot_003Eb__4(ImageData x)
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> list = CS_0024_003C_003E8__locals5.resources;
				int index = i;
				return x.id == list[index].customProfileResourceId;
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass120_4
		{
			public int i;

			public _003C_003Ec__DisplayClass120_0 CS_0024_003C_003E8__locals4;

			internal bool _003COnBoot_003Eb__3(ImageData x)
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> list = CS_0024_003C_003E8__locals4.resources;
				int index = i;
				return x.id == list[index].customProfileResourceId;
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass120_3
		{
			public int i;

			public _003C_003Ec__DisplayClass120_0 CS_0024_003C_003E8__locals3;

			internal bool _003COnBoot_003Eb__2(CollectionData x)
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> list = CS_0024_003C_003E8__locals3.resources;
				int index = i;
				return x.id == list[index].customProfileResourceId;
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass120_2
		{
			public int i;

			public _003C_003Ec__DisplayClass120_0 CS_0024_003C_003E8__locals2;

			internal bool _003COnBoot_003Eb__1(ImageData x)
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> list = CS_0024_003C_003E8__locals2.resources;
				int index = i;
				return x.id == list[index].customProfileResourceId;
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass120_1
		{
			public int i;

			public _003C_003Ec__DisplayClass120_0 CS_0024_003C_003E8__locals1;

			internal bool _003COnBoot_003Eb__0(ImageData x)
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource> list = CS_0024_003C_003E8__locals1.resources;
				int index = i;
				return x.id == list[index].customProfileResourceId;
			}
		}
	}
}
