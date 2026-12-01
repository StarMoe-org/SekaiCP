using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class ScreenLayerCustomProfileViewer : global::Sekai.ScreenLayer
	{
		private enum PageType
		{
			Current,
			Next
		}

		public class BootArgs
		{
			public bool IsSelfProfile { get; }

			public global::Sekai.GetAnotherProfileResponse anotherProfileResponse { get; }

			public global::Sekai.GetUserProfileResponse userProfileResponse { get; }

			public ProfileCardGroup CardGroup { get; }

			public int StartPageIndex { get; }

			public BootArgs(global::Sekai.GetUserProfileResponse userProfileResponse, ProfileCardGroup group, int startPageIndex)
			{
				this.userProfileResponse = userProfileResponse;
				CardGroup = group;
				StartPageIndex = startPageIndex;
				IsSelfProfile = true;
			}

			public BootArgs(global::Sekai.GetAnotherProfileResponse anotherProfileResponse, ProfileCardGroup group, int startPageIndex)
			{
				this.anotherProfileResponse = anotherProfileResponse;
				CardGroup = group;
				StartPageIndex = startPageIndex;
				IsSelfProfile = false;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.DynamicAtlasStudio dynamicAtlasStudio;

		[global::UnityEngine.SerializeField]
		private ProfileCardView cardViewPrefab;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsLoadingCircle loadingCirclePrfab;

		[global::UnityEngine.SerializeField]
		private ViewerPageDot pageDotPrefab;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.SnapScroll snapScroll;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton rightArrowButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton leftArrowButton;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileCardView> cachedCardViewComponentTable;

		private ProfileCardGroup sourceCardGroup;

		private ViewerPageDot[] pageDots;

		private global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo> loadedDynamicObjectInfo;

		private global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase content, global::Sekai.CustomProfile.ObjectData transform)>[] pageInfo;

		private int selectedPageIndex;

		private int nextPageIndex;

		private global::Sekai.GetUserProfileResponse profileData;

		private global::Sekai.GetAnotherProfileResponse anotherProfileData;

		private bool startScrollProcess;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UIPartsLoadingCircle> cachedLoadingCircleTable;

		private global::System.Threading.CancellationTokenSource cancelBuildToken;

		private global::System.Threading.CancellationTokenSource cancelDestroyToken;

		private global::System.Collections.Generic.List<global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase content, global::Sekai.CustomProfile.ObjectData transform)>[]> destoryTargetBuffer;

		public global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase content, global::Sekai.CustomProfile.ObjectData transform)>[] PageInfo => pageInfo;

		public bool IsDestroying => cancelDestroyToken != null;

		public bool IsBuilding => cancelBuildToken != null;

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			object bootArgObject = global::Sekai.ScreenManager.Instance.BootArgObject;
			BootArgs bootArgs;
			if (bootArgObject != null)
			{
				bool flag = bootArgObject is BootArgs;
				if (flag && flag)
				{
					bootArgs = bootArgObject as BootArgs;
					goto IL_00fd;
				}
			}
			if (sourceCardGroup != null)
			{
				goto IL_01b0;
			}
			global::CP.LogUtility.LogError("表示するプロフィールカードが存在しません。この端末のユーザー情報と空プロフィールデータで実行します。");
			bootArgs = new BootArgs(CustomProfileUtility.GetClientUserProfileData(), new ProfileCardGroup(), 0);
			goto IL_00fd;
			IL_0320:
			int num = sourceCardGroup.cardInfoTuples.Count + -1;
			num &= ~((int)((uint)num >> 31 << 31) >> 31);
			int num2 = selectedPageIndex;
			int num3 = nextPageIndex;
			global::Sekai.UI.CustomButton customButton = rightArrowButton;
			selectedPageIndex = ((num2 >= num) ? num : num2);
			nextPageIndex = ((num3 >= num) ? num : num3);
			customButton.gameObject.SetActive(sourceCardGroup.cardInfoTuples.Count > 1);
			leftArrowButton.gameObject.SetActive(sourceCardGroup.cardInfoTuples.Count > 1);
			pageDotPrefab.transform.parent.gameObject.SetActive(sourceCardGroup.cardInfoTuples.Count > 0);
			global::Sekai.DynamicAtlasStudio dynamicAtlasStudio = this.dynamicAtlasStudio;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			if (dynamicAtlasStudio is null)
			{
				throw new global::System.NullReferenceException();
			}
			dynamicAtlasStudio.Setup(CustomProfileUtility.DYNAMIC_ATLAS_TEXTURE_SIZE, CustomProfileUtility.DYNAMIC_ATLAS_CAMERA_SIZE);
			loadedDynamicObjectInfo = new global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo>(128);
			pageDotPrefab.gameObject.SetActive(value: true);
			pageDots = new ViewerPageDot[sourceCardGroup.cardInfoTuples.Count];
			ProfileCardGroup profileCardGroup = sourceCardGroup;
			for (long num4 = 0L; num4 < profileCardGroup.cardInfoTuples.Count; num4++)
			{
				ViewerPageDot viewerPageDot = pageDotPrefab;
				ViewerPageDot[] array = pageDots;
				ViewerPageDot viewerPageDot2 = UnityEngine.Object.Instantiate(viewerPageDot, viewerPageDot.transform.parent);
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (viewerPageDot2 is not null)
				{
					object obj = viewerPageDot2;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array[(nint)num4] = viewerPageDot2;
				profileCardGroup = sourceCardGroup;
			}
			pageDotPrefab.gameObject.SetActive(value: false);
			int width = global::UnityEngine.Screen.width;
			global::UnityEngine.Rect rect = cardViewPrefab.RectTransform.rect;
			float x = global::UnityEngine.Vector2.right.x;
			float y = global::UnityEngine.Vector2.right.y;
			float num6;
			float num7;
			if (rect.width < (float)width)
			{
				int width2 = global::UnityEngine.Screen.width;
				global::UnityEngine.Rect rect2 = cardViewPrefab.RectTransform.rect;
				float num5 = width2;
				num6 = rect2.width;
				num7 = num5;
			}
			else
			{
				global::UnityEngine.Rect rect3 = cardViewPrefab.RectTransform.rect;
				int width3 = global::UnityEngine.Screen.width;
				float width4 = rect3.width;
				num6 = width3;
				num7 = width4;
			}
			global::System.Collections.Generic.List<(int, string, global::Sekai.CustomProfile.ProfileCardData)> cardInfoTuples = sourceCardGroup.cardInfoTuples;
			snapScroll.Setup(startPageIndex: selectedPageIndex, pageNum: cardInfoTuples.Count, spaceSize: new global::UnityEngine.Vector2
			{
				x = x * (num7 - num6),
				y = y * (num7 - num6)
			});
			cachedCardViewComponentTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileCardView>(2);
			SafeGetCachedComponentProfileCardView(snapScroll.CurrentPageCell).EnableAutoOrganize = false;
			SafeGetCachedComponentProfileCardView(snapScroll.NextPageCell).EnableAutoOrganize = false;
			cachedLoadingCircleTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UIPartsLoadingCircle>(2);
			SafeGetCachedLoadingCircle(snapScroll.NextPageCell).gameObject.SetActive(value: false);
			int contentCount = sourceCardGroup.cardInfoTuples[selectedPageIndex].data.ContentCount;
			SafeGetCachedLoadingCircle(snapScroll.CurrentPageCell).gameObject.SetActive(contentCount > 0);
			pageInfo = new global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)>[sourceCardGroup.cardInfoTuples.Count];
			ScreenBootDone();
			return;
			IL_00fd:
			if (bootArgs != null)
			{
				if (ScreenInsertDirection == global::Sekai.ScreenLayer.InsertDirection.Forward)
				{
					nextPageIndex = (selectedPageIndex = bootArgs.StartPageIndex);
				}
				profileData = bootArgs.userProfileResponse;
				anotherProfileData = bootArgs.anotherProfileResponse;
				sourceCardGroup = bootArgs.CardGroup;
				goto IL_0320;
			}
			IL_01b0:
			global::Sekai.GetUserProfileResponse getUserProfileResponse = profileData;
			if (getUserProfileResponse != null)
			{
				if (getUserProfileResponse.user.userGamedata.userId == global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.userId)
				{
					profileData = CustomProfileUtility.GetClientUserProfileData();
				}
			}
			else
			{
				global::Sekai.GetAnotherProfileResponse getAnotherProfileResponse = anotherProfileData;
				if (getAnotherProfileResponse != null && getAnotherProfileResponse.user.userId == global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.userId)
				{
					profileData = CustomProfileUtility.GetClientUserProfileData();
					anotherProfileData = null;
				}
			}
			goto IL_0320;
		}

		protected override void OnInitComponent()
		{
			snapScroll.OnUpdateCurrentCell.AddListener((global::UnityEngine.RectTransform _currentPage, int _index) =>
			{
				SetVisibilityCardContentOf(selectedPageIndex, visible: false);
				if (selectedPageIndex != _index)
				{
					ProfileCardView view = SafeGetCachedComponentProfileCardView(_currentPage);
					if (pageInfo[_index] != null)
					{
						DetachChildrenOf(ref view);
						CustomProfileUtility.ApplyBuildConentInCardView(ref view, pageInfo[_index]);
						if (!SafeGetCachedLoadingCircle(_currentPage).gameObject.activeSelf)
						{
							SetVisibilityCardContentOf(_index, visible: true);
							selectedPageIndex = _index;
							UpdatePageDots(_index);
							return;
						}
						SafeGetCachedLoadingCircle(_currentPage).gameObject.SetActive(value: false);
					}
					else
					{
						SafeGetCachedLoadingCircle(_currentPage).gameObject.SetActive(value: true);
					}
				}
				SetVisibilityCardContentOf(_index, visible: true);
				selectedPageIndex = _index;
				UpdatePageDots(_index);
			});
			snapScroll.OnUpdateNextCell.AddListener((global::UnityEngine.RectTransform _nextPage, int _index) =>
			{
				int num = nextPageIndex;
				if (num != _index)
				{
					if (num != selectedPageIndex)
					{
						SetVisibilityCardContentOf(num, visible: false);
					}
					ProfileCardView view = SafeGetCachedComponentProfileCardView(_nextPage);
					if (pageInfo[_index] != null)
					{
						DetachChildrenOf(ref view);
						CustomProfileUtility.ApplyBuildConentInCardView(ref view, pageInfo[_index]);
						if (!SafeGetCachedLoadingCircle(_nextPage).gameObject.activeSelf)
						{
							SetVisibilityCardContentOf(_index, visible: true);
							nextPageIndex = _index;
							return;
						}
						SafeGetCachedLoadingCircle(_nextPage).gameObject.SetActive(value: false);
					}
					else
					{
						SafeGetCachedLoadingCircle(_nextPage).gameObject.SetActive(value: true);
					}
				}
				SetVisibilityCardContentOf(_index, visible: true);
				nextPageIndex = _index;
			});
			snapScroll.OnBeginDragCell.AddListener((global::UnityEngine.RectTransform _currentPage, int _index) =>
			{
				SetEnableLongPressProcess(enable: false);
			});
			snapScroll.OnStartScroll.AddListener(() =>
			{
				global::Sekai.UI.CustomButton customButton = rightArrowButton;
				startScrollProcess = true;
				customButton.enabled = false;
				leftArrowButton.enabled = false;
				SetEnableLongPressProcess(enable: false);
			});
			snapScroll.OnEndDragCell.AddListener(() =>
			{
				if (!startScrollProcess)
				{
					SetEnableLongPressProcess(enable: true);
				}
			});
			snapScroll.OnFinishScroll.AddListener(() =>
			{
				rightArrowButton.enabled = true;
				leftArrowButton.enabled = true;
				int num = selectedPageIndex;
				int num2 = nextPageIndex;
				if (num2 != num)
				{
					SetVisibilityCardContentOf(num2, visible: false);
					num2 = selectedPageIndex;
				}
				nextPageIndex = num2;
				SetEnableLongPressProcess(enable: true);
				startScrollProcess = false;
			});
			rightArrowButton.onClick.AddListener(() =>
			{
				UpdateCurrentPageView(selectedPageIndex + 1);
			});
			leftArrowButton.onClick.AddListener(() =>
			{
				UpdateCurrentPageView(selectedPageIndex + -1);
			});
			UpdatePageDots(selectedPageIndex);
		}

		private void UpdateCurrentPageView(int targetPageIndex)
		{
			int count = sourceCardGroup.cardInfoTuples.Count;
			global::Sekai.UI.SnapScroll snapScroll = this.snapScroll;
			nextPageIndex = ((targetPageIndex < 0) ? (count + -1) : ((count > targetPageIndex) ? targetPageIndex : 0));
			snapScroll.SetPage((targetPageIndex < 0) ? (count + -1) : ((count > targetPageIndex) ? targetPageIndex : 0));
			UpdatePageDots((targetPageIndex < 0) ? (count + -1) : ((count > targetPageIndex) ? targetPageIndex : 0));
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
			if (pageInfo.Length != 0)
			{
				StartCoroutine(OnBuildCoroutine(sourceCardGroup));
			}
		}

		public override void OnWillExit()
		{
			snapScroll.OnFinishScroll.RemoveAllListeners();
			snapScroll.OnStartScroll.RemoveAllListeners();
			snapScroll.OnBeginDragCell.RemoveAllListeners();
			snapScroll.OnEndDragCell.RemoveAllListeners();
			snapScroll.OnUpdateCurrentCell.RemoveAllListeners();
			snapScroll.OnUpdateNextCell.RemoveAllListeners();
			rightArrowButton.onClick.RemoveAllListeners();
			leftArrowButton.onClick.RemoveAllListeners();
			cancelBuildToken?.Cancel();
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
			StopAllCoroutines();
			global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo> list = loadedDynamicObjectInfo;
			for (int num = 0; num < list.Count; num++)
			{
				UnityEngine.Object.Destroy(list[num].Obj);
				list = loadedDynamicObjectInfo;
			}
			list.Clear();
			dynamicAtlasStudio.Release();
			ViewerPageDot[] array = pageDots;
			int num2 = 0;
			long num3 = 0L;
			while (num2 < array.Length)
			{
				UnityEngine.Object.Destroy(array[(nint)num3].gameObject);
				array = pageDots;
				num2++;
				num3++;
			}
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsLoadingCircle> item in cachedLoadingCircleTable)
			{
				UnityEngine.Object.Destroy(item.Value.gameObject);
			}
			cachedLoadingCircleTable.Clear();
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)>[]> list2 = destoryTargetBuffer;
			if (list2 == null)
			{
				destoryTargetBuffer = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)>[]>();
				list2 = destoryTargetBuffer;
			}
			list2.Add(pageInfo);
			pageInfo = null;
			if (cancelDestroyToken == null)
			{
				DestroyAllPageInfoAsync(2);
			}
			cachedCardViewComponentTable.Clear();
			cachedCardViewComponentTable = null;
		}

		protected override void OnExitScene()
		{
			cancelBuildToken?.Cancel();
			cancelDestroyToken?.Cancel();
		}

		private void SetVisibilityCardContentOf(int index, bool visible)
		{
			global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)>[] array = pageInfo;
			if (array == null)
			{
				return;
			}
			int num = array.Length;
			if (array[index] == null)
			{
				return;
			}
			if ((uint)index >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int num2 = 0;
			while (true)
			{
				global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)> list = array[index];
				if (num2 >= list.Count)
				{
					return;
				}
				if (!(list[num2].Item1 == null))
				{
					pageInfo[index][num2].content.gameObject.SetActive(visible);
				}
				array = pageInfo;
				if ((uint)index >= (uint)array.Length)
				{
					break;
				}
				num2++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private void UpdatePageDots(int currentPageIndex)
		{
			ViewerPageDot[] array = pageDots;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				array[(nint)num2].Active = currentPageIndex == num;
				array = pageDots;
				num++;
				num2++;
			}
		}

		private global::System.Collections.IEnumerator OnBuildCoroutine(ProfileCardGroup source)
		{
			int num7 = default;
			global::UnityEngine.WaitForEndOfFrame waitForEndOfFrame = new global::UnityEngine.WaitForEndOfFrame();
			global::UnityEngine.WaitForSeconds actionInterval = new global::UnityEngine.WaitForSeconds(0.1f);
			global::System.Threading.CancellationTokenSource cancellationTokenSource = cancelDestroyToken;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				yield return waitForEndOfFrame;
				DestroyAllPageInfoAsync(10);
				while (cancelDestroyToken != null)
				{
					yield return waitForEndOfFrame;
				}
				yield return actionInterval;
			}
			cancelBuildToken = new global::System.Threading.CancellationTokenSource();
			if (!dynamicAtlasStudio.gameObject.activeSelf)
			{
				dynamicAtlasStudio.gameObject.SetActive(value: true);
			}
			global::System.Collections.Generic.HashSet<int> createdPageIndexSet = new global::System.Collections.Generic.HashSet<int>();
			while (true)
			{
				global::System.Collections.Generic.HashSet<int> hashSet = createdPageIndexSet;
				ProfileCardGroup profileCardGroup = source;
				while (true)
				{
					global::System.Collections.Generic.List<(int, string, global::Sekai.CustomProfile.ProfileCardData)> cardInfoTuples = profileCardGroup.cardInfoTuples;
					if (hashSet.Count < cardInfoTuples.Count)
					{
						if (!hashSet.Add(selectedPageIndex))
						{
							int[] array = new int[2];
							int num = array.Length;
							array[0] = 1;
							array[1] = -1;
							if (num >= 1)
							{
								long num2 = 0L;
								uint num3 = (uint)num;
								int num4;
								int num5;
								int count;
								while (true)
								{
									if ((uint)num2 >= num3)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									global::System.Collections.Generic.List<(int, string, global::Sekai.CustomProfile.ProfileCardData)> cardInfoTuples2 = source.cardInfoTuples;
									if (cardInfoTuples2 == null)
									{
										throw new global::System.NullReferenceException();
									}
									num4 = selectedPageIndex;
									num5 = array[(nint)num2];
									count = cardInfoTuples2.Count;
									if (createdPageIndexSet.Add((num5 + num4 < count) ? ((num5 + num4 < 0) ? (count + -1) : (num5 + num4)) : 0))
									{
										break;
									}
									int num6 = array.Length;
									if (num2 + 1L >= num6)
									{
										goto IL_0730;
									}
									num2++;
									num3 = (uint)num6;
								}
								if (((num5 + num4 < count) ? ((num5 + num4 < 0) ? ((uint)(count + -1) >> 31) : ((uint)(num5 + num4) >> 31)) : 0) << 31 == 0)
								{
									(int, string, ProfileCardData) tuple = source.cardInfoTuples[(num5 + num4 < count) ? ((num5 + num4 < 0) ? (count + -1) : (num5 + num4)) : 0];
									yield return OnBuiltCardUnitCoroutine((num5 + num4 < count) ? ((num5 + num4 < 0) ? (count + -1) : (num5 + num4)) : 0, tuple.Item3);
									break;
								}
							}
							goto IL_0730;
						}
						global::System.Collections.Generic.List<(int, string, global::Sekai.CustomProfile.ProfileCardData)> cardInfoTuples3 = source.cardInfoTuples;
						int index = selectedPageIndex;
						yield return OnBuiltCardUnitCoroutine(index, cardInfoTuples3[index].Item3);
						break;
					}
					cancelBuildToken = null;
					yield break;
					IL_07f1:
					yield return OnBuiltCardUnitCoroutine(num7, source.cardInfoTuples[num7].data);
					break;
					IL_0730:
					profileCardGroup = source;
					num7 = 0;
					while (true)
					{
						int count2 = profileCardGroup.cardInfoTuples.Count;
						hashSet = createdPageIndexSet;
						if (num7 >= count2)
						{
							break;
						}
						if (hashSet.Add(num7))
						{
							goto IL_07f1;
						}
						profileCardGroup = source;
						num7++;
					}
				}
			}
		}

		private global::System.Collections.IEnumerator OnBuiltCardUnitCoroutine(int index, ProfileCardData profileCard)
		{
			if (profileCard.ContentCount > 0)
			{
				yield return new global::UnityEngine.WaitForSeconds(0.1f);
				global::Sekai.GetUserProfileResponse getUserProfileResponse = profileData;
				global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)>[] array;
				global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)> result;
				long num;
				if (getUserProfileResponse != null)
				{
					global::Cysharp.Threading.Tasks.UniTask<global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase content, global::Sekai.CustomProfile.ObjectData data)>> buildTask = CustomProfileUtility.BuildCardObjectsAsync(getUserProfileResponse, profileCard, dynamicAtlasStudio, loadedDynamicObjectInfo, (global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo> _dynamicRendererInfo) =>
					{
						dynamicAtlasStudio.ClearRendererInfo();
						dynamicAtlasStudio.AddRangeRenderInfo(_dynamicRendererInfo);
					}, ignoreHideContent: true, cancelBuildToken, showCreatedDynamicContent: false);
					global::UnityEngine.WaitForEndOfFrame waitForEndOfFrame = new global::UnityEngine.WaitForEndOfFrame();
					while (buildTask.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						yield return waitForEndOfFrame;
					}
					array = pageInfo;
					result = new global::Cysharp.Threading.Tasks.UniTask<global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)>>.Awaiter(in buildTask).GetResult();
					num = (uint)index;
				}
				else
				{
					global::Sekai.GetAnotherProfileResponse getAnotherProfileResponse = anotherProfileData;
					if (getAnotherProfileResponse == null)
					{
						goto IL_059f;
					}
					global::Cysharp.Threading.Tasks.UniTask<global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase content, global::Sekai.CustomProfile.ObjectData data)>> buildTask = CustomProfileUtility.BuildCardObjectsAsync(getAnotherProfileResponse, profileCard, dynamicAtlasStudio, loadedDynamicObjectInfo, (global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo> _dynamicRendererInfo) =>
					{
						dynamicAtlasStudio.ClearRendererInfo();
						dynamicAtlasStudio.AddRangeRenderInfo(_dynamicRendererInfo);
					}, ignoreHideContent: true, cancelBuildToken, showCreatedDynamicContent: false);
					global::UnityEngine.WaitForEndOfFrame waitForEndOfFrame = new global::UnityEngine.WaitForEndOfFrame();
					while (buildTask.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						yield return waitForEndOfFrame;
					}
					array = pageInfo;
					result = new global::Cysharp.Threading.Tasks.UniTask<global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)>>.Awaiter(in buildTask).GetResult();
					num = (uint)index;
				}
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (result != null)
				{
					object obj = result;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array[(nint)num] = result;
			}
			else
			{
				global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)>[] array2 = pageInfo;
				global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)> list = new global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)>();
				if (array2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (list != null)
				{
					object obj2 = list;
					if (((!array2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array2[index] = list;
			}
			IL_059f:
			global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)>[] array3 = pageInfo;
			bool visible;
			if (array3[index] == null)
			{
				visible = false;
			}
			else if (selectedPageIndex == index)
			{
				SafeGetCachedLoadingCircle(snapScroll.CurrentPageCell).gameObject.SetActive(value: false);
				ProfileCardView view = SafeGetCachedComponentProfileCardView(snapScroll.CurrentPageCell);
				CustomProfileUtility.ApplyBuildConentInCardView(ref view, pageInfo[selectedPageIndex]);
				visible = true;
			}
			else if (nextPageIndex != index)
			{
				visible = false;
			}
			else
			{
				SafeGetCachedLoadingCircle(snapScroll.NextPageCell).gameObject.SetActive(value: false);
				ProfileCardView view2 = SafeGetCachedComponentProfileCardView(snapScroll.NextPageCell);
				if (!view2.gameObject.activeSelf)
				{
					visible = true;
				}
				else
				{
					CustomProfileUtility.ApplyBuildConentInCardView(ref view2, pageInfo[nextPageIndex]);
					visible = true;
				}
			}
			SetVisibilityCardContentOf(index, visible);
			global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)>[] array4 = pageInfo;
			int num2 = 0;
			while (true)
			{
				global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)> list2 = array4[index];
				if (num2 >= list2.Count)
				{
					yield break;
				}
				if (list2[num2].Item1.Type == ContentType.General)
				{
					(ProfileContentViewBase, ObjectData) tuple = pageInfo[index][num2];
					if (tuple.Item1 is null)
					{
						throw new global::System.NullReferenceException();
					}
					if (!(tuple.Item1 is GeneralContentViewBase))
					{
						break;
					}
					switch ((tuple.Item1 as GeneralContentViewBase).PlayerInfoResourceId)
					{
					case 1:
					{
						global::System.Action<string> onValueChanged3 = UpdateTwitterId;
						if (!(tuple.Item1 is TwitterContentView))
						{
							throw new global::System.NullReferenceException();
						}
						(tuple.Item1 as TwitterContentView).onValueChanged = onValueChanged3;
						if (!(tuple.Item1 is TwitterContentView))
						{
						}
						break;
					}
					case 4:
					{
						global::System.Action<string> onValueChanged2 = UpdateComment;
						if (!(tuple.Item1 is CommentContentView))
						{
							throw new global::System.NullReferenceException();
						}
						(tuple.Item1 as CommentContentView).onValueChanged = onValueChanged2;
						if (!(tuple.Item1 is CommentContentView))
						{
						}
						break;
					}
					case 13:
					{
						global::System.Action<string> onValueChanged = UpdateUserName;
						if (!(tuple.Item1 is EditUserNameContentView))
						{
							throw new global::System.NullReferenceException();
						}
						(tuple.Item1 as EditUserNameContentView).onValueChanged = onValueChanged;
						if (!(tuple.Item1 is EditUserNameContentView))
						{
						}
						break;
					}
					}
				}
				array4 = pageInfo;
				num2++;
			}
			throw new global::System.NullReferenceException();
		}

		private void UpdateComment(string value)
		{
			global::Sekai.GetUserProfileResponse getUserProfileResponse = profileData;
			if (getUserProfileResponse != null)
			{
				getUserProfileResponse.userProfile.word = value;
			}
			global::Sekai.GetAnotherProfileResponse getAnotherProfileResponse = anotherProfileData;
			if (getAnotherProfileResponse != null)
			{
				getAnotherProfileResponse.userProfile.word = value;
			}
			UpdateGeneralContentStringValue(4, value);
		}

		private void UpdateTwitterId(string value)
		{
			global::Sekai.GetUserProfileResponse getUserProfileResponse = profileData;
			if (getUserProfileResponse != null)
			{
				getUserProfileResponse.userProfile.twitterId = value;
			}
			global::Sekai.GetAnotherProfileResponse getAnotherProfileResponse = anotherProfileData;
			if (getAnotherProfileResponse != null)
			{
				getAnotherProfileResponse.userProfile.twitterId = value;
			}
			UpdateGeneralContentStringValue(1, value);
		}

		private void UpdateUserName(string value)
		{
			global::Sekai.GetUserProfileResponse getUserProfileResponse = profileData;
			if (getUserProfileResponse != null)
			{
				getUserProfileResponse.user.userGamedata.name = value;
			}
			global::Sekai.GetAnotherProfileResponse getAnotherProfileResponse = anotherProfileData;
			if (getAnotherProfileResponse != null)
			{
				getAnotherProfileResponse.user.name = value;
			}
			UpdateGeneralContentStringValue(13, value);
		}

		private void UpdateGeneralContentStringValue(int type, string value)
		{
			global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)>[] array = pageInfo;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (array[(nint)num2] != null)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num4 = 0;
					while (true)
					{
						global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)> list = array[(nint)num2];
						if (num4 >= list.Count)
						{
							break;
						}
						if (list[num4].Item1.Type == ContentType.General)
						{
							(ProfileContentViewBase, ObjectData) tuple = pageInfo[(nint)num2][num4];
							if (tuple.Item1 is null)
							{
								throw new global::System.NullReferenceException();
							}
							if (!(tuple.Item1 is GeneralContentViewBase))
							{
								throw new global::System.NullReferenceException();
							}
							GeneralContentViewBase generalContentViewBase = tuple.Item1 as GeneralContentViewBase;
							if (generalContentViewBase.PlayerInfoResourceId == type)
							{
								generalContentViewBase.GetComponent<IStringValueChangable>().Value = value;
							}
						}
						array = pageInfo;
						if ((uint)num2 >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num4++;
					}
				}
				int num5 = array.Length;
				if (num2 + 1L >= num5)
				{
					break;
				}
				num2++;
				num3 = (uint)num5;
			}
		}

		private void SetEnableLongPressProcess(bool enable)
		{
			global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)>[] array = pageInfo;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (array[(nint)num2] != null)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num4 = 0;
					while (true)
					{
						global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)> list = array[(nint)num2];
						if (num4 >= list.Count)
						{
							break;
						}
						list[num4].Item1.LongPressableOnViewer = enable;
						array = pageInfo;
						if ((uint)num2 >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num4++;
					}
				}
				int num5 = array.Length;
				if (num2 + 1L >= num5)
				{
					break;
				}
				num2++;
				num3 = (uint)num5;
			}
		}

		private ProfileCardView SafeGetCachedComponentProfileCardView(global::UnityEngine.RectTransform obj)
		{
			ProfileCardView profileCardView;
			if (cachedCardViewComponentTable.TryGetValue(obj.GetInstanceID(), out var value))
			{
				profileCardView = value;
			}
			else
			{
				profileCardView = obj.GetComponent<ProfileCardView>();
				cachedCardViewComponentTable.Add(obj.GetInstanceID(), profileCardView);
			}
			return profileCardView;
		}

		private global::Sekai.UIPartsLoadingCircle SafeGetCachedLoadingCircle(global::UnityEngine.RectTransform obj)
		{
			global::Sekai.UIPartsLoadingCircle uIPartsLoadingCircle;
			if (cachedLoadingCircleTable.TryGetValue(obj.GetInstanceID(), out var value))
			{
				uIPartsLoadingCircle = value;
			}
			else
			{
				uIPartsLoadingCircle = UnityEngine.Object.Instantiate(loadingCirclePrfab, obj, worldPositionStays: false);
				cachedLoadingCircleTable.Add(obj.GetInstanceID(), uIPartsLoadingCircle);
			}
			if (uIPartsLoadingCircle.transform.parent == null)
			{
				uIPartsLoadingCircle.transform.SetParent(obj, worldPositionStays: false);
			}
			global::UnityEngine.Transform transform = uIPartsLoadingCircle.transform;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			float x = global::UnityEngine.Vector3.one.x;
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = x * 3f,
				y = y * 3f,
				z = z * 3f
			};
			return uIPartsLoadingCircle;
		}

		private void DetachChildrenOf(ref ProfileCardView view)
		{
			view.RectTransform.DetachChildren();
		}

		private async void DestroyAllPageInfoAsync(int waitFramePerDestroyCount)
		{
			cancelDestroyToken = new global::System.Threading.CancellationTokenSource();
			while (destoryTargetBuffer.Count >= 1)
			{
				global::System.Threading.CancellationTokenSource cancellationTokenSource = cancelDestroyToken;
				if (cancellationTokenSource == null || cancellationTokenSource.IsCancellationRequested)
				{
					break;
				}
				global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase content, global::Sekai.CustomProfile.ObjectData transform)>[] destroyTargets = destoryTargetBuffer[0];
				int destroyCounter = 0;
				int pageIndex = 0;
				int num = 0;
				while (num < destroyTargets.Length)
				{
					global::System.Threading.CancellationTokenSource cancellationTokenSource2 = cancelDestroyToken;
					if (cancellationTokenSource2 == null || cancellationTokenSource2.IsCancellationRequested)
					{
						break;
					}
					global::System.Collections.Generic.List<(global::Sekai.CustomProfile.ProfileContentViewBase, global::Sekai.CustomProfile.ObjectData)>[] array = destroyTargets;
					int num2 = pageIndex;
					if (array[num2] != null)
					{
						int i = 0;
						long num3 = (uint)num2;
						int num4 = 0;
						while (num4 < array[(nint)num3].Count)
						{
							global::System.Threading.CancellationTokenSource cancellationTokenSource3 = cancelDestroyToken;
							if (cancellationTokenSource3 == null)
							{
								break;
							}
							if (cancellationTokenSource3.IsCancellationRequested)
							{
								num2 = pageIndex;
								break;
							}
							if (!(destroyTargets[pageIndex][i].content == null))
							{
								UnityEngine.Object.Destroy(destroyTargets[pageIndex][i].content.gameObject);
								destroyTargets[pageIndex][i] = default;
								int num5 = destroyCounter;
								destroyCounter = num5 + 1;
								int num6 = num5 + 1;
								int num7 = num5 + 1;
								int num8 = waitFramePerDestroyCount;
								int num9 = num7;
								if (num6 - num8 switch
								{
									0 => 0, 
									-1 => -num9, 
									_ => num9 / num8, 
								} * waitFramePerDestroyCount == 0)
								{
									await global::Cysharp.Threading.Tasks.UniTask.Yield();
								}
							}
							num2 = pageIndex;
							int num10 = i;
							array = destroyTargets;
							i = num10 + 1;
							num3 = (uint)num2;
							num4 = num10 + 1;
						}
					}
					pageIndex = num2 + 1;
					num = num2 + 1;
				}
				global::System.Threading.CancellationTokenSource cancellationTokenSource4 = cancelDestroyToken;
				if (cancellationTokenSource4 != null && !cancellationTokenSource4.IsCancellationRequested)
				{
					destoryTargetBuffer.RemoveAt(0);
				}
			}
			global::System.Threading.CancellationTokenSource cancellationTokenSource5 = cancelDestroyToken;
			if (cancellationTokenSource5 != null && !cancellationTokenSource5.IsCancellationRequested)
			{
				cancelDestroyToken = null;
			}
		}
	}
}
