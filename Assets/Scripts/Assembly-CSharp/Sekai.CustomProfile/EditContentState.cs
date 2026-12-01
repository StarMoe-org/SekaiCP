using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CP;
using ReSekai.Decompiler;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class EditContentState : global::Sekai.FSM.IState
	{
		private enum InputState
		{
			None,
			Single,
			Multi
		}

		private readonly int SUPPORT_MAX_INPUT_COUNT = 10;

		internal readonly ScreenLayerCustomProfileCardEditor owner;

		private global::Sekai.FSM.StateMachine<global::Sekai.CustomProfile.EditContentState.InputState> inputStateMachine;

		private float rotationOffset;

		private global::UnityEngine.Vector3 snappedMoveValue = global::UnityEngine.Vector3.zero;

		private global::System.Collections.Generic.List<float> rotationSampling;

		private global::System.Collections.Generic.List<global::UnityEngine.Vector3> moveSampling;

		private global::UnityEngine.Vector3[] editTarget4EdgeOffsets;

		public float CachedTextFontSize { get; set; }

		public ProfileContentViewBase EditTarget => owner.EditTarget;

		public int PlacedContentCount => owner.PlacedContentCount;

		public ProfileContentViewBase LatestInputHitContent { get; private set; }

		public bool IsLatestInputOnlyHitEmptySpace { get; private set; }

		public global::UnityEngine.Touch[] PrevTouches { get; private set; }

		public global::UnityEngine.Touch[] Touches { get; private set; }

		public int TouchCount { get; private set; }

		public global::System.Collections.Generic.List<int> ValidateFingers { get; private set; }

		public EditTargetUtilityButtonGroup EditButtonGroup => owner.EditButtonGroup;

		public FrameViewController FrameViewController => owner.FrameViewController;

		public ProfileCardWorkSpaceView WorkSpaceView => owner.WorkSpaceView;

		public bool UseSnapControl => owner.UseSnaoControl;

		public bool IgnoreOpenParameterEditControl { get; set; }

		public EditContentState(ScreenLayerCustomProfileCardEditor owner)
		{
			this.owner = owner;
		}

		public void UpdatePrevInputInfo()
		{
			global::UnityEngine.Touch[] array = Touches;
			long num = 0L;
			while (true)
			{
				int num2 = array.Length;
				if (num >= num2 || num >= SUPPORT_MAX_INPUT_COUNT)
				{
					return;
				}
				if ((uint)num >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Touch[] array2 = PrevTouches;
				global::UnityEngine.Touch touch = array[(nint)num];
				if ((uint)num >= (uint)array2.Length)
				{
					break;
				}
				array2[(nint)num] = touch;
				array = Touches;
				num++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		public void ChangeEditTargetTo(ProfileContentViewBase content)
		{
			owner.SelectEditTarget(content, isPlaySound: true, isSelectFromHierarchy: false);
			if (global::Sekai.ScreenManager.Instance.TryGetActiveDialog<CustomProfileEditParameterSubWindow>(out var dialog))
			{
				if (content.Type != ContentType.Text)
				{
					owner.RemoveScreenEditParameterIfActive();
					return;
				}
				ProfileContentViewBase editTarget = owner.EditTarget;
				dialog.ChangeEditTarget(editTarget);
			}
			else
			{
				owner.RemoveScreenEditParameterIfActive();
			}
		}

		public void BackTopState()
		{
			owner.ChangeStateTo(CardEditorStateType.Top);
		}

		public void DeselectEditTarget()
		{
			owner.DeselectEditTarget();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_CANCEL");
		}

		public ProfileContentViewBase GetPlacedContentInCardOf(int index)
		{
			return owner.GetPlacedContentOf(index);
		}

		public global::System.Collections.Generic.HashSet<int> GetPressMenuTagFingerSet()
		{
			global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>();
			if (TouchCount >= 1)
			{
				long num = 0L;
				while (true)
				{
					global::UnityEngine.Touch[] array = Touches;
					if ((uint)num >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					bool flag = owner.TryGetRaycastHitAllContent(array[(nint)num].position, enableLockAnimation: false, out var _, out var _, out var hitMenu);
					if (hitMenu)
					{
						global::UnityEngine.Touch[] array2 = Touches;
						if ((uint)num >= (uint)array2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						bool flag2 = hashSet.Add(array2[(nint)num].fingerId);
					}
					if (num + 1L >= TouchCount)
					{
						break;
					}
					num++;
				}
				return hashSet;
			}
			return hashSet;
		}

		public void UpdateLatestRaycastHitContent(global::UnityEngine.Vector2 screenPosition)
		{
			if (!(LatestInputHitContent == null))
			{
				return;
			}
			if (owner.TryGetRaycastHitAllContent(screenPosition, enableLockAnimation: false, out var hitContents, out var onlyHitEmptySpace, out var hitMenu))
			{
				if (hitMenu)
				{
					LatestInputHitContent = null;
				}
				else if (owner.FrameViewController.IsSelectedAnythingIgnoreLock)
				{
					LatestInputHitContent = null;
				}
				else if (owner.IsSelectFromHierarchy)
				{
					global::System.Predicate<global::Sekai.CustomProfile.ProfileContentViewBase> match = (ProfileContentViewBase x) => x == owner.EditTarget;
					LatestInputHitContent = hitContents.Find(match);
					if (LatestInputHitContent == null)
					{
						LatestInputHitContent = hitContents[0];
						owner.IsSelectFromHierarchy = false;
					}
				}
				else
				{
					LatestInputHitContent = hitContents[0];
				}
			}
			else
			{
				LatestInputHitContent = null;
			}
			IsLatestInputOnlyHitEmptySpace = onlyHitEmptySpace;
		}

		public void ClearLatestContent()
		{
			LatestInputHitContent = null;
		}

		public void ExecuteEditCommandBy(EditCommandType command)
		{
			if ((uint)(command + -1) > 10u)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> sortedAllValidContents;
			ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor5;
			ProfileContentViewBase editTarget4;
			int index;
			int num2;
			int num;
			int newLayer;
			ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor4;
			switch (command + -1)
			{
			case EditCommandType.Destroy:
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor2 = owner;
				if (screenLayerCustomProfileCardEditor2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				if (CustomProfileUtility.MaxPlaceContentCount > screenLayerCustomProfileCardEditor2.GetAllValidateContents().Count)
				{
					if (owner.EditTarget.Type == ContentType.Collection)
					{
						if (!owner.UserResourceTable.TryGetValue(ResourceType.collection, out var value))
						{
							break;
						}
						global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.UserCustomProfileResource> dictionary = CustomProfileUtility.GetValidateRemainCollectionResources(placedContents: owner.GetAllValidateContents(), collectionResources: value);
						ProfileContentViewBase editTarget2 = owner.EditTarget;
						if (!dictionary.TryGetValue((editTarget2 is not null) ? ((editTarget2 is ImageContentView) ? (editTarget2 as ImageContentView).DataId : ((editTarget2 is CollectionCustomPrefabContentView) ? (editTarget2 as CollectionCustomPrefabContentView).CollectionData.id : 0)) : 0, out var value2))
						{
							break;
						}
						if (value2.quantity < 1)
						{
							global::Sekai.Common1ButtonDialog common1ButtonDialog = CustomProfileUtility.OpenCollectionUseLimitDialog(null);
							break;
						}
					}
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_UI_LAYER_ADD");
					ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor3 = owner;
					screenLayerCustomProfileCardEditor3.DuplicateContentToCard(screenLayerCustomProfileCardEditor3.EditTarget);
				}
				else
				{
					global::Sekai.Common1ButtonDialog common1ButtonDialog2 = CustomProfileUtility.OpneMaxPlaceContentCountDialog(null);
				}
				break;
			}
			case EditCommandType.Inverse:
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_UI_LAYER_DELETE");
				ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor6 = owner;
				screenLayerCustomProfileCardEditor6.DestroyContentInCard(screenLayerCustomProfileCardEditor6.EditTarget);
				goto IL_080a;
			}
			case EditCommandType.LayerBack:
			{
				ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor = owner;
				screenLayerCustomProfileCardEditor.ExecuteControlCommand(new InverseCommand(screenLayerCustomProfileCardEditor.EditTarget));
				break;
			}
			case EditCommandType.LayerFront:
				sortedAllValidContents = owner.GetSortedAllValidContents();
				if (sortedAllValidContents.Count < 1 || owner.EditTarget.Layer == sortedAllValidContents[0].Layer)
				{
					goto IL_080a;
				}
				screenLayerCustomProfileCardEditor5 = owner;
				editTarget4 = screenLayerCustomProfileCardEditor5.EditTarget;
				index = 0;
				goto IL_05b1;
			case EditCommandType.LayerDown:
			{
				sortedAllValidContents = owner.GetSortedAllValidContents();
				if (sortedAllValidContents.Count < 1 || owner.EditTarget.Layer == sortedAllValidContents[sortedAllValidContents.Count + -1].Layer)
				{
					goto IL_080a;
				}
				screenLayerCustomProfileCardEditor5 = owner;
				int count = sortedAllValidContents.Count;
				editTarget4 = screenLayerCustomProfileCardEditor5.EditTarget;
				index = count + -1;
				goto IL_05b1;
			}
			case EditCommandType.LayerUp:
				num2 = owner.EditTarget.Layer;
				while (num2 + -1 >= 0)
				{
					if (!owner.GetPlacedContentOf(num2 + -1).IsValid)
					{
						num2 += -1;
						continue;
					}
					goto IL_0680;
				}
				goto IL_07c1;
			case EditCommandType.ScaleAndRotation:
				num = owner.EditTarget.Layer;
				while (num + 1 < owner.PlacedContentCount)
				{
					if (owner.GetPlacedContentOf(num + 1).IsValid)
					{
						goto IL_076f;
					}
					num++;
				}
				goto IL_07c1;
			case EditCommandType.Rotation:
			{
				ContentType type2 = owner.EditTarget.Type;
				ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor = owner;
				ProfileContentViewBase editTarget3 = screenLayerCustomProfileCardEditor.EditTarget;
				if (type2 == ContentType.Text)
				{
					screenLayerCustomProfileCardEditor.ExecuteControlCommand(new TextScaleAndRotationCommand((editTarget3 is not null) ? (editTarget3 as TextContentView) : null, CachedTextFontSize));
					UpdateCachedFontSizeIfEditTargetIsText();
				}
				else
				{
					screenLayerCustomProfileCardEditor.ExecuteControlCommand(new ScaleAndRotationCommand(editTarget3));
				}
				break;
			}
			case EditCommandType.Scale:
			{
				ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor = owner;
				screenLayerCustomProfileCardEditor.ExecuteControlCommand(new RotationCommand(screenLayerCustomProfileCardEditor.EditTarget));
				break;
			}
			case EditCommandType.Move:
			{
				ContentType type = owner.EditTarget.Type;
				ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor = owner;
				ProfileContentViewBase editTarget = screenLayerCustomProfileCardEditor.EditTarget;
				if (type == ContentType.Text)
				{
					screenLayerCustomProfileCardEditor.ExecuteControlCommand(new TextScaleCommand((editTarget is not null) ? (editTarget as TextContentView) : null, CachedTextFontSize));
				}
				else
				{
					screenLayerCustomProfileCardEditor.ExecuteControlCommand(new ScaleCommand(editTarget));
				}
				break;
			}
			default:
				{
					ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor = owner;
					screenLayerCustomProfileCardEditor.ExecuteControlCommand(new MoveCommand(screenLayerCustomProfileCardEditor.EditTarget));
					break;
				}
				IL_07c1:
				if ((uint)(command + -5) >= 4u && command != EditCommandType.Destroy)
				{
					break;
				}
				goto IL_080a;
				IL_076f:
				newLayer = num + 1;
				goto IL_0786;
				IL_0680:
				newLayer = num2 + -1;
				goto IL_0786;
				IL_080a:
				owner.UpdateHierarchy();
				break;
				IL_0786:
				screenLayerCustomProfileCardEditor4 = owner;
				screenLayerCustomProfileCardEditor4.ExecuteControlCommand(new ChangeLayerCommand(screenLayerCustomProfileCardEditor4.EditTarget, newLayer));
				goto IL_07c1;
				IL_05b1:
				screenLayerCustomProfileCardEditor5.ExecuteControlCommand(new ChangeLayerCommand(editTarget4, sortedAllValidContents[index].Layer));
				goto IL_080a;
			}
		}

		public void UpdateSelectStatus()
		{
			owner.UpdateSelectContentStatus();
		}

		public void UpdateCachedFontSizeIfEditTargetIsText()
		{
			if (!(owner.EditTarget == null) && owner.EditTarget.Type == ContentType.Text)
			{
				CachedTextFontSize = (owner.EditTarget as TextContentView).FontSize;
			}
		}

		public void OnEnter()
		{
			IgnoreOpenParameterEditControl = false;
			rotationOffset = 0f;
			snappedMoveValue = global::UnityEngine.Vector3.zero;
			rotationSampling = new global::System.Collections.Generic.List<float>(4);
			moveSampling = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>(4);
			owner.EditButtonGroup.gameObject.SetActive(value: true);
			owner.FrameViewController.gameObject.SetActive(value: true);
			if (owner.EditTarget != null)
			{
				UpdateFrameViewLayout(owner.EditTarget);
			}
			ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor2;
			if (owner.EditTarget.IsSelectable)
			{
				ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor = owner;
				screenLayerCustomProfileCardEditor.FrameViewController.SetForceButtonScale(scale: global::UnityEngine.Vector3.one, editTarget: screenLayerCustomProfileCardEditor.EditTarget);
				screenLayerCustomProfileCardEditor2 = owner;
			}
			else
			{
				ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor3 = owner;
				screenLayerCustomProfileCardEditor3.FrameViewController.SetForceButtonScale(scale: global::UnityEngine.Vector3.zero, editTarget: screenLayerCustomProfileCardEditor3.EditTarget);
				screenLayerCustomProfileCardEditor2 = owner;
			}
			ProfileContentViewBase editTarget = screenLayerCustomProfileCardEditor2.EditTarget;
			screenLayerCustomProfileCardEditor2.EditButtonGroup.SetForceShowStatus(editTarget.IsSelectable);
			inputStateMachine = new global::Sekai.FSM.StateMachine<global::Sekai.CustomProfile.EditContentState.InputState>(3);
			inputStateMachine.Add(InputState.None, new NoInputState(this));
			inputStateMachine.Add(InputState.Single, new SingleInputState(this));
			inputStateMachine.Add(InputState.Multi, new MultiInputState(this));
			Touches = new global::UnityEngine.Touch[SUPPORT_MAX_INPUT_COUNT];
			PrevTouches = new global::UnityEngine.Touch[SUPPORT_MAX_INPUT_COUNT];
			ValidateFingers = new global::System.Collections.Generic.List<int>(SUPPORT_MAX_INPUT_COUNT);
			int sUPPORT_MAX_INPUT_COUNT = SUPPORT_MAX_INPUT_COUNT;
			int num = global::Sekai.NativeInput.Touches.Length;
			TouchCount = ((sUPPORT_MAX_INPUT_COUNT >= num) ? num : sUPPORT_MAX_INPUT_COUNT);
			if (((sUPPORT_MAX_INPUT_COUNT >= num) ? num : sUPPORT_MAX_INPUT_COUNT) >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					global::UnityEngine.Touch[] array = Touches;
					global::UnityEngine.Touch[] touches = global::Sekai.NativeInput.Touches;
					if ((uint)num2 >= (uint)touches.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Touch touch = touches[(nint)num2];
					if ((uint)num2 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)num2] = touch;
					if (num2 + 1L >= TouchCount)
					{
						break;
					}
					num2++;
				}
			}
			UpdateValidateFingers();
			global::Sekai.FSM.StateMachine<global::Sekai.CustomProfile.EditContentState.InputState> stateMachine;
			InputState to;
			if (ValidateFingers.Count >= 1)
			{
				UpdatePrevInputInfo();
				global::System.Collections.Generic.List<int> list = ValidateFingers;
				stateMachine = inputStateMachine;
				to = ((list.Count < 2) ? InputState.Single : InputState.Multi);
			}
			else
			{
				stateMachine = inputStateMachine;
				to = InputState.None;
			}
			stateMachine.ChangeTo(to);
			owner.EditButtonGroup.OnSelectedLayerUp.AddListener(() =>
			{
				ExecuteEditCommandBy(EditCommandType.LayerUp);
			});
			owner.EditButtonGroup.OnSelectedLayerDown.AddListener(() =>
			{
				ExecuteEditCommandBy(EditCommandType.LayerDown);
			});
			owner.EditButtonGroup.OnSelectedLayerFront.AddListener(() =>
			{
				ExecuteEditCommandBy(EditCommandType.LayerFront);
			});
			owner.EditButtonGroup.OnSelectedLayerBack.AddListener(() =>
			{
				ExecuteEditCommandBy(EditCommandType.LayerBack);
			});
			owner.FrameViewController.OnClick = () =>
			{
				if (!IgnoreOpenParameterEditControl)
				{
					ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor4 = owner;
					screenLayerCustomProfileCardEditor4.SafeOpenEditParamScreen(screenLayerCustomProfileCardEditor4.EditTarget);
				}
			};
			UpdateSubEditUIPosition();
		}

		public void OnExit()
		{
			ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor = owner;
			FrameViewController frameViewController = screenLayerCustomProfileCardEditor.FrameViewController;
			screenLayerCustomProfileCardEditor.IsSelectFromHierarchy = false;
			frameViewController.OnClick = null;
			owner.EditButtonGroup.OnSelectedLayerBack.RemoveAllListeners();
			owner.EditButtonGroup.OnSelectedLayerFront.RemoveAllListeners();
			owner.EditButtonGroup.OnSelectedLayerDown.RemoveAllListeners();
			owner.EditButtonGroup.OnSelectedLayerUp.RemoveAllListeners();
			owner.FrameViewController.gameObject.SetActive(value: false);
			owner.EditButtonGroup.gameObject.SetActive(value: false);
			inputStateMachine.Exit();
			inputStateMachine = null;
			global::UnityEngine.Touch[] array = PrevTouches;
			for (long num = 0L; num < array.Length; num++)
			{
				array[(nint)num] = default;
				array = PrevTouches;
			}
			owner.WorkSpaceView.SetActiveHorizontalLine(active: false);
			owner.WorkSpaceView.SetActiveVerticalLine(active: false);
			owner.WorkSpaceView.DisableRotationLine();
			global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
			snappedMoveValue = new global::UnityEngine.Vector3
			{
				x = zero.x,
				y = zero.y
			};
			editTarget4EdgeOffsets = null;
			moveSampling.Clear();
			moveSampling = null;
			rotationSampling.Clear();
			rotationSampling = null;
			global::UnityEngine.Vector3 zero2 = global::UnityEngine.Vector3.zero;
			rotationOffset = 0f;
			snappedMoveValue = zero2;
		}

		public void OnUpdate()
		{
			UpdatePrevInputInfo();
			int sUPPORT_MAX_INPUT_COUNT = SUPPORT_MAX_INPUT_COUNT;
			int num = global::Sekai.NativeInput.Touches.Length;
			TouchCount = ((sUPPORT_MAX_INPUT_COUNT >= num) ? num : sUPPORT_MAX_INPUT_COUNT);
			if (((sUPPORT_MAX_INPUT_COUNT >= num) ? num : sUPPORT_MAX_INPUT_COUNT) >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					global::UnityEngine.Touch[] array = Touches;
					global::UnityEngine.Touch[] touches = global::Sekai.NativeInput.Touches;
					if ((uint)num2 >= (uint)touches.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Touch touch = touches[(nint)num2];
					if ((uint)num2 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)num2] = touch;
					if (num2 + 1L >= TouchCount)
					{
						break;
					}
					num2++;
				}
			}
			UpdateValidateFingers();
			global::System.Collections.Generic.List<int> list = ValidateFingers;
			int count = list.Count;
			global::Sekai.FSM.StateMachine<global::Sekai.CustomProfile.EditContentState.InputState> stateMachine;
			if (count == 1)
			{
				if (inputStateMachine.CurrentKey != InputState.Single)
				{
					global::UnityEngine.TouchPhase phase = GetTouch(fingerId: list[0], touches: Touches).phase;
					stateMachine = inputStateMachine;
					if (phase != global::UnityEngine.TouchPhase.Began)
					{
						if (stateMachine.CurrentKey != InputState.None)
						{
							stateMachine.ChangeTo(InputState.None);
						}
					}
					else
					{
						stateMachine.ChangeTo(InputState.Single);
					}
				}
			}
			else
			{
				stateMachine = inputStateMachine;
				if (count < 2)
				{
					goto IL_0421;
				}
				if (stateMachine.CurrentKey != InputState.Multi)
				{
					bool flag2;
					if (count >= 1)
					{
						int num3 = 0;
						bool flag = false;
						global::UnityEngine.TouchPhase phase2;
						while (true)
						{
							phase2 = GetTouch(fingerId: list[num3], touches: Touches).phase;
							list = ValidateFingers;
							if (num3 + 1 >= list.Count)
							{
								break;
							}
							int num4 = num3 + 1;
							flag = flag || phase2 == global::UnityEngine.TouchPhase.Began;
							num3 = num4;
						}
						flag2 = flag || phase2 == global::UnityEngine.TouchPhase.Began;
					}
					else
					{
						flag2 = false;
					}
					stateMachine = inputStateMachine;
					if (!flag2)
					{
						goto IL_0421;
					}
					stateMachine.ChangeTo(InputState.Multi);
				}
			}
			IL_04a7:
			if (owner.EditTarget != null)
			{
				inputStateMachine.Update();
			}
			UpdateSubEditUIPosition();
			return;
			IL_0421:
			if (stateMachine.CurrentKey != InputState.None)
			{
				stateMachine.ChangeTo(InputState.None);
			}
			goto IL_04a7;
		}

		public void UpdateScreenEditParametersIfActive()
		{
			if (global::Sekai.ScreenManager.Instance.TryGetActiveDialog<CustomProfileEditParameterSubWindow>(out var dialog))
			{
				dialog.UpdateParameters();
			}
		}

		public void UpdateMoveWithSnap(global::UnityEngine.Vector3 currentPosition, global::UnityEngine.Vector3 prevPosition)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = moveSampling;
			if (list.Count >= 5)
			{
				list.RemoveAt(0);
				list = moveSampling;
			}
			list.Add(new global::UnityEngine.Vector3
			{
				x = currentPosition.x - prevPosition.x,
				y = currentPosition.y - prevPosition.y,
				z = currentPosition.z - prevPosition.z
			});
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list2 = moveSampling;
			float num = global::UnityEngine.Vector3.zero.y;
			float num2 = global::UnityEngine.Vector3.zero.z;
			float num3 = global::UnityEngine.Vector3.zero.x;
			int num4 = 0;
			int count;
			while (true)
			{
				count = list2.Count;
				if (num4 >= count)
				{
					break;
				}
				global::UnityEngine.Vector3 vector = list2[num4];
				list2 = moveSampling;
				if (list2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num5 = num4 + 1;
				float num6 = num3 + vector.x;
				float num7 = num + vector.y;
				num2 += vector.z;
				num = num7;
				num3 = num6;
				num4 = num5;
			}
			if (!owner.UseSnaoControl || !CanSnapMove(new global::UnityEngine.Vector3
			{
				x = num3 / (float)count,
				y = num / (float)count,
				z = num2 / (float)count
			}))
			{
				goto IL_16f0;
			}
			global::UnityEngine.Vector3 editTargetPosition = owner.EditTarget.RectTransform.localPosition;
			ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor = owner;
			int num8 = 0;
			bool isSnap = false;
			global::UnityEngine.Vector3 snapMinPosition = editTargetPosition;
			global::UnityEngine.Vector3 snapMaxPosition = editTargetPosition;
			bool isSnap2 = false;
			global::UnityEngine.Vector3 snapMinPosition2 = editTargetPosition;
			global::UnityEngine.Vector3 snapMaxPosition2 = editTargetPosition;
			while (screenLayerCustomProfileCardEditor.PlacedContentCount >= 2 && num8 < owner.PlacedContentCount)
			{
				ProfileContentViewBase placedContentOf = owner.GetPlacedContentOf(num8);
				if (!(placedContentOf == null) && placedContentOf.IsValid && placedContentOf.Visible)
				{
					global::UnityEngine.RectTransform rectTransform = placedContentOf.RectTransform;
					if (!(rectTransform == null) && !(owner.EditTarget.RectTransform == rectTransform))
					{
						global::UnityEngine.Vector3 localPosition = rectTransform.localPosition;
						CalcVericalSnapMoveTarget(ref editTargetPosition, global::UnityEngine.Vector3.zero, localPosition, ref isSnap, ref snapMinPosition, ref snapMaxPosition);
						CalcHorizontalSnapMoveTarget(ref editTargetPosition, global::UnityEngine.Vector3.zero, localPosition, ref isSnap2, ref snapMinPosition2, ref snapMaxPosition2);
					}
				}
				screenLayerCustomProfileCardEditor = owner;
				num8++;
			}
			int num9;
			int num10;
			if (isSnap && isSnap2)
			{
				if (isSnap2)
				{
					num9 = 1;
					num10 = (isSnap2 ? 1 : 0);
					goto IL_0623;
				}
				num9 = 1;
				num10 = (isSnap2 ? 1 : 0);
			}
			else
			{
				if (!isSnap)
				{
					global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
					CalcVericalSnapMoveTarget(ref editTargetPosition, zero, zero, ref isSnap, ref snapMinPosition, ref snapMaxPosition);
				}
				if (isSnap2)
				{
					num10 = (isSnap2 ? 1 : 0);
				}
				else
				{
					global::UnityEngine.Vector3 zero2 = global::UnityEngine.Vector3.zero;
					CalcHorizontalSnapMoveTarget(ref editTargetPosition, zero2, zero2, ref isSnap2, ref snapMinPosition2, ref snapMaxPosition2);
					num10 = (isSnap2 ? 1 : 0);
				}
				if (num10 != 0)
				{
					num9 = (isSnap ? 1 : 0);
					goto IL_0623;
				}
				num9 = (isSnap ? 1 : 0);
			}
			goto IL_0642;
			IL_155e:
			owner.WorkSpaceView.UpdateVericalLine(new global::UnityEngine.Vector3
			{
				x = (snapMinPosition.x + snapMaxPosition.x) * 0.5f,
				z = (snapMinPosition.z + snapMaxPosition.z) * 0.5f
			});
			goto IL_15da;
			IL_0a27:
			bool isActiveSnapHorizontalLine = owner.WorkSpaceView.IsActiveSnapHorizontalLine;
			if (isSnap2 == isActiveSnapHorizontalLine)
			{
				bool isActiveSnapVerticalLine = owner.WorkSpaceView.IsActiveSnapVerticalLine;
				if (isSnap == isActiveSnapVerticalLine)
				{
					if (!owner.WorkSpaceView.IsActiveSnapHorizontalLine && !owner.WorkSpaceView.IsActiveSnapVerticalLine)
					{
						goto IL_16f0;
					}
					float x = snappedMoveValue.x;
					float y = snappedMoveValue.y;
					float z = snappedMoveValue.z;
					ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor2 = owner;
					snappedMoveValue = new global::UnityEngine.Vector3
					{
						x = currentPosition.x - prevPosition.x + x,
						y = currentPosition.y - prevPosition.y + y,
						z = currentPosition.z - prevPosition.z + z
					};
					if (screenLayerCustomProfileCardEditor2.WorkSpaceView.IsActiveSnapVerticalLine)
					{
						float x2 = snappedMoveValue.x;
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
						float unsnappedMoveThreshold = CustomProfileUtility.UnsnappedMoveThreshold;
						float num11 = unsnappedMoveThreshold;
						ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor3 = owner;
						if (x2 * x2 > unsnappedMoveThreshold * num11)
						{
							global::UnityEngine.RectTransform rectTransform2 = screenLayerCustomProfileCardEditor3.EditTarget.RectTransform;
							global::UnityEngine.Vector3 localPosition2 = rectTransform2.localPosition;
							float x3 = snappedMoveValue.x;
							float x4 = global::UnityEngine.Vector3.right.x;
							float y2 = global::UnityEngine.Vector3.right.y;
							float z2 = global::UnityEngine.Vector3.right.z;
							rectTransform2.localPosition = new global::UnityEngine.Vector3
							{
								x = localPosition2.x + x4 * x3,
								y = localPosition2.y + y2 * x3,
								z = localPosition2.z + z2 * x3
							};
							ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor4 = owner;
							snappedMoveValue.x = 0f;
							screenLayerCustomProfileCardEditor4.WorkSpaceView.SetActiveVerticalLine(active: false);
						}
						else if (!screenLayerCustomProfileCardEditor3.WorkSpaceView.IsActiveSnapHorizontalLine)
						{
							global::UnityEngine.RectTransform rectTransform3 = owner.EditTarget.RectTransform;
							global::UnityEngine.Vector3 localPosition3 = rectTransform3.localPosition;
							float x5 = global::UnityEngine.Vector3.up.x;
							float y3 = global::UnityEngine.Vector3.up.y;
							float z3 = global::UnityEngine.Vector3.up.z;
							rectTransform3.localPosition = new global::UnityEngine.Vector3
							{
								x = localPosition3.x + (currentPosition.y - prevPosition.y) * x5,
								y = localPosition3.y + (currentPosition.y - prevPosition.y) * y3,
								z = localPosition3.z + (currentPosition.y - prevPosition.y) * z3
							};
						}
						owner.WorkSpaceView.UpdateVericalLine(new global::UnityEngine.Vector3
						{
							x = (snapMinPosition.x + snapMaxPosition.x) * 0.5f,
							z = (snapMinPosition.z + snapMaxPosition.z) * 0.5f
						});
					}
					else
					{
						snappedMoveValue.x = 0f;
					}
					if (owner.WorkSpaceView.IsActiveSnapHorizontalLine)
					{
						float y4 = snappedMoveValue.y;
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
						float unsnappedMoveThreshold2 = CustomProfileUtility.UnsnappedMoveThreshold;
						float num12 = unsnappedMoveThreshold2;
						ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor5 = owner;
						if (y4 * y4 > unsnappedMoveThreshold2 * num12)
						{
							global::UnityEngine.RectTransform rectTransform4 = screenLayerCustomProfileCardEditor5.EditTarget.RectTransform;
							global::UnityEngine.Vector3 localPosition4 = rectTransform4.localPosition;
							float y5 = snappedMoveValue.y;
							float x6 = global::UnityEngine.Vector3.up.x;
							float y6 = global::UnityEngine.Vector3.up.y;
							float z4 = global::UnityEngine.Vector3.up.z;
							rectTransform4.localPosition = new global::UnityEngine.Vector3
							{
								x = localPosition4.x + x6 * y5,
								y = localPosition4.y + y6 * y5,
								z = localPosition4.z + z4 * y5
							};
							ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor6 = owner;
							snappedMoveValue.y = 0f;
							screenLayerCustomProfileCardEditor6.WorkSpaceView.SetActiveHorizontalLine(active: false);
							owner.WorkSpaceView.UpdateHorizontalLine(new global::UnityEngine.Vector3
							{
								y = (snapMinPosition2.y + snapMaxPosition2.y) * 0.5f,
								z = (snapMinPosition2.z + snapMaxPosition2.z) * 0.5f
							});
						}
						else if (screenLayerCustomProfileCardEditor5.WorkSpaceView.IsActiveSnapVerticalLine)
						{
							owner.WorkSpaceView.UpdateHorizontalLine(new global::UnityEngine.Vector3
							{
								y = (snapMinPosition2.y + snapMaxPosition2.y) * 0.5f,
								z = (snapMinPosition2.z + snapMaxPosition2.z) * 0.5f
							});
						}
						else
						{
							global::UnityEngine.RectTransform rectTransform5 = owner.EditTarget.RectTransform;
							global::UnityEngine.Vector3 localPosition5 = rectTransform5.localPosition;
							float x7 = global::UnityEngine.Vector3.right.x;
							float y7 = global::UnityEngine.Vector3.right.y;
							float z5 = global::UnityEngine.Vector3.right.z;
							rectTransform5.localPosition = new global::UnityEngine.Vector3
							{
								x = localPosition5.x + (currentPosition.x - prevPosition.x) * x7,
								y = localPosition5.y + (currentPosition.x - prevPosition.x) * y7,
								z = localPosition5.z + (currentPosition.x - prevPosition.x) * z5
							};
							owner.WorkSpaceView.UpdateHorizontalLine(new global::UnityEngine.Vector3
							{
								y = (snapMinPosition2.y + snapMaxPosition2.y) * 0.5f,
								z = (snapMinPosition2.z + snapMaxPosition2.z) * 0.5f
							});
						}
					}
					else
					{
						snappedMoveValue.y = 0f;
					}
					return;
				}
			}
			owner.WorkSpaceView.SetActiveHorizontalLine(isSnap2);
			owner.WorkSpaceView.SetActiveVerticalLine(isSnap);
			if (!owner.WorkSpaceView.IsActiveSnapHorizontalLine && !owner.WorkSpaceView.IsActiveSnapVerticalLine)
			{
				global::UnityEngine.Vector2 zero3 = global::UnityEngine.Vector2.zero;
				snappedMoveValue = new global::UnityEngine.Vector3
				{
					x = zero3.x,
					y = zero3.y
				};
				if (isSnap)
				{
					goto IL_155e;
				}
			}
			else
			{
				bool isActiveSnapHorizontalLine2 = owner.WorkSpaceView.IsActiveSnapHorizontalLine;
				if (isSnap2 != isActiveSnapHorizontalLine2)
				{
					snappedMoveValue.y = 0f;
				}
				bool isActiveSnapVerticalLine2 = owner.WorkSpaceView.IsActiveSnapVerticalLine;
				if (isSnap != isActiveSnapVerticalLine2)
				{
					snappedMoveValue.x = 0f;
				}
				owner.EditTarget.RectTransform.localPosition = editTargetPosition;
				if (isSnap)
				{
					goto IL_155e;
				}
			}
			goto IL_15da;
			IL_16f0:
			global::UnityEngine.RectTransform rectTransform6 = owner.EditTarget.RectTransform;
			global::UnityEngine.Vector3 localPosition6 = rectTransform6.localPosition;
			rectTransform6.localPosition = new global::UnityEngine.Vector3
			{
				x = currentPosition.x - prevPosition.x + localPosition6.x,
				y = currentPosition.y - prevPosition.y + localPosition6.y,
				z = currentPosition.z - prevPosition.z + localPosition6.z
			};
			owner.WorkSpaceView.SetActiveVerticalLine(active: false);
			owner.WorkSpaceView.SetActiveHorizontalLine(active: false);
			return;
			IL_15da:
			if (isSnap2)
			{
				owner.WorkSpaceView.UpdateHorizontalLine(new global::UnityEngine.Vector3
				{
					y = (snapMinPosition2.y + snapMaxPosition2.y) * 0.5f,
					z = (snapMinPosition2.z + snapMaxPosition2.z) * 0.5f
				});
			}
			return;
			IL_0642:
			global::UnityEngine.Vector2 sizeDelta = owner.EditTarget.RectTransform.sizeDelta;
			global::UnityEngine.Vector3 ignoreInverseScale = owner.EditTarget.IgnoreInverseScale;
			global::UnityEngine.Rect profileCardRect = owner.ProfileCardRect;
			global::UnityEngine.Rect profileCardRect2 = owner.ProfileCardRect;
			if (num9 == 0)
			{
				CalcVericalSnapMoveTarget(ref editTargetPosition, new global::UnityEngine.Vector3
				{
					x = -(sizeDelta.x * (ignoreInverseScale.x * 0.5f)),
					y = -(sizeDelta.y * (ignoreInverseScale.x * 0.5f)),
					z = -0f
				}, new global::UnityEngine.Vector3
				{
					x = profileCardRect.x,
					y = profileCardRect.y
				}, ref isSnap, ref snapMinPosition, ref snapMaxPosition);
				num9 = (isSnap ? 1 : 0);
			}
			if (num9 == 0)
			{
				CalcVericalSnapMoveTarget(ref editTargetPosition, new global::UnityEngine.Vector3
				{
					x = sizeDelta.x * (ignoreInverseScale.x * 0.5f),
					y = sizeDelta.y * (ignoreInverseScale.x * 0.5f)
				}, new global::UnityEngine.Vector3
				{
					x = profileCardRect2.width + profileCardRect2.x,
					y = profileCardRect2.height + profileCardRect2.y
				}, ref isSnap, ref snapMinPosition, ref snapMaxPosition);
			}
			if (num10 == 0)
			{
				CalcHorizontalSnapMoveTarget(ref editTargetPosition, new global::UnityEngine.Vector3
				{
					x = -(sizeDelta.x * (ignoreInverseScale.x * 0.5f)),
					y = -(sizeDelta.y * (ignoreInverseScale.x * 0.5f)),
					z = -0f
				}, new global::UnityEngine.Vector3
				{
					x = profileCardRect.x,
					y = profileCardRect.y
				}, ref isSnap2, ref snapMinPosition2, ref snapMaxPosition2);
				if (!isSnap2)
				{
					CalcHorizontalSnapMoveTarget(ref editTargetPosition, new global::UnityEngine.Vector3
					{
						x = sizeDelta.x * (ignoreInverseScale.x * 0.5f),
						y = sizeDelta.y * (ignoreInverseScale.x * 0.5f)
					}, new global::UnityEngine.Vector3
					{
						x = profileCardRect2.width + profileCardRect2.x,
						y = profileCardRect2.height + profileCardRect2.y
					}, ref isSnap2, ref snapMinPosition2, ref snapMaxPosition2);
				}
			}
			goto IL_0a27;
			IL_0623:
			if (num9 == 0)
			{
				goto IL_0642;
			}
			goto IL_0a27;
		}

		public void UpdateScale(ProfileContentViewBase target, global::UnityEngine.Vector3 currentVector, global::UnityEngine.Vector3 prevVector, bool isGesture)
		{
			ContentType type = target.Type;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			float y;
			float num;
			float num2;
			if (type != ContentType.Shape || isGesture)
			{
				global::UnityEngine.Vector3 vector = CustomProfileUtility.CalcDeltaScaleValueFrom(new global::UnityEngine.Vector2
				{
					x = currentVector.x,
					y = currentVector.y
				}, new global::UnityEngine.Vector2
				{
					x = prevVector.x,
					y = prevVector.y
				});
				float x = vector.x;
				float z = vector.z;
				y = vector.y;
				num = z;
				num2 = x;
			}
			else
			{
				global::UnityEngine.Vector3 vector2 = CustomProfileUtility.CalcDeltaConvertibleScaleValueFrom(new global::UnityEngine.Vector2
				{
					x = currentVector.x,
					y = currentVector.y
				}, new global::UnityEngine.Vector2
				{
					x = prevVector.x,
					y = prevVector.y
				});
				float x2 = vector2.x;
				float z2 = vector2.z;
				y = vector2.y;
				num = z2;
				num2 = x2;
			}
			global::UnityEngine.Rect rect = target.RectTransform.rect;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			float scaleBaseSize = CustomProfileUtility.ScaleBaseSize;
			if (target.Type == ContentType.Text)
			{
				TextContentView textContentView = target as TextContentView;
				float fontSize = textContentView.FontSize;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				float minTextFontSize = CustomProfileUtility.MinTextFontSize;
				float maxTextFontSize = CustomProfileUtility.MaxTextFontSize;
				float scaleBaseSize2 = CustomProfileUtility.ScaleBaseSize;
				float num3 = maxTextFontSize;
				float minTextFontSize2 = CustomProfileUtility.MinTextFontSize;
				float maxTextFontSize2 = CustomProfileUtility.MaxTextFontSize;
				float num9;
				if (!((fontSize - minTextFontSize) / (maxTextFontSize - minTextFontSize) + ((!(num2 * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width)) >= 0f)) ? (-(float)global::System.Math.Sqrt(num * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width)) * (num * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width))) + (num2 * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width)) * (num2 * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width))) + y * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width)) * (y * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width)))))) : ((float)global::System.Math.Sqrt(num * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width)) * (num * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width))) + (num2 * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width)) * (num2 * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width))) + y * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width)) * (y * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width))))))) * (num3 / scaleBaseSize2) < 0f))
				{
					float num4 = (fontSize - minTextFontSize) / (maxTextFontSize - minTextFontSize) + ((!(num2 * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width)) >= 0f)) ? (-(float)global::System.Math.Sqrt(num * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width)) * (num * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width))) + (num2 * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width)) * (num2 * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width))) + y * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width)) * (y * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width)))))) : ((float)global::System.Math.Sqrt(num * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width)) * (num * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width))) + (num2 * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width)) * (num2 * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width))) + y * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width)) * (y * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width))))))) * (num3 / scaleBaseSize2);
					float num5 = 1f;
					float num6 = num4;
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					num9 = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 < num5)) ? num5 : num6))))));
				}
				else
				{
					num9 = 0f;
				}
				float num10 = 0f;
				float num11 = num9;
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				textContentView.FontSize = minTextFontSize2 + ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 & num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 > num10)) ? num10 : num11)))))) * (maxTextFontSize2 - minTextFontSize2);
			}
			else
			{
				ContentType type2 = target.Type;
				global::UnityEngine.RectTransform rectTransform = target.RectTransform;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				rectTransform.localScale = ((type2 != ContentType.Shape) ? CustomProfileUtility.ClampScale(target, new global::UnityEngine.Vector3
				{
					x = num2 * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width)),
					y = y * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width)),
					z = num * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width))
				}) : CustomProfileUtility.ClampShapeScale(target, new global::UnityEngine.Vector3
				{
					x = num2 * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width)),
					y = y * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width)),
					z = num * global::System.Math.Abs(scaleBaseSize / ((!(rect.width < rect.height)) ? rect.height : rect.width))
				}));
			}
			UpdateScreenEditParametersIfActive();
		}

		public void UpdateRotationWithSnap(ProfileContentViewBase target, global::UnityEngine.Vector3 currentVector, global::UnityEngine.Vector3 prevVector)
		{
			float num = CustomProfileUtility.CalcDeltaRotationValueFrom(new global::UnityEngine.Vector2
			{
				x = currentVector.x,
				y = currentVector.y
			}, new global::UnityEngine.Vector2
			{
				x = prevVector.x,
				y = prevVector.y
			});
			global::System.Collections.Generic.List<float> list = rotationSampling;
			if (list.Count >= 5)
			{
				list.RemoveAt(0);
				list = rotationSampling;
			}
			list.Add(num);
			global::System.Collections.Generic.List<float> list2 = rotationSampling;
			int num2 = 0;
			float num3 = 0f;
			int count;
			while (true)
			{
				count = list2.Count;
				if (num2 >= count)
				{
					break;
				}
				float num4 = list2[num2];
				float num5 = rotationSampling[num2];
				list2 = rotationSampling;
				num2++;
				num3 += num4 * num5;
			}
			if (owner.UseSnaoControl && CanSnapRotation(num3 / (float)count))
			{
				global::UnityEngine.Vector3 vector = target.RectTransform.rotation.eulerAngles;
				bool flag = IsSnappingRotation(vector, rotationOffset);
				bool isActiveSnapRotationLine = owner.WorkSpaceView.IsActiveSnapRotationLine;
				if (flag)
				{
					if (!isActiveSnapRotationLine)
					{
						rotationOffset = 0f;
						target.RectTransform.rotation = SnapedRotation(target.RectTransform.rotation);
					}
					float num6 = rotationOffset;
					ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor = owner;
					rotationOffset = num + num6;
					screenLayerCustomProfileCardEditor.WorkSpaceView.EnableRotationLine(target.RectTransform.localPosition, target.RectTransform.rotation);
				}
				else if (isActiveSnapRotationLine)
				{
					rotationOffset = num + rotationOffset;
				}
				else
				{
					ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor2 = owner;
					rotationOffset = 0f;
					screenLayerCustomProfileCardEditor2.WorkSpaceView.DisableRotationLine();
					target.RectTransform.Rotate(0f, 0f, num);
				}
				if (owner.WorkSpaceView.IsActiveSnapRotationLine)
				{
					float value = rotationOffset;
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
					float unsnappedRotationThresHoldDeg = CustomProfileUtility.UnsnappedRotationThresHoldDeg;
					if (!(global::System.Math.Abs(value) > unsnappedRotationThresHoldDeg))
					{
						UpdateScreenEditParametersIfActive();
						return;
					}
					ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor3 = owner;
					rotationOffset = 0f;
					screenLayerCustomProfileCardEditor3.WorkSpaceView.DisableRotationLine();
					target.RectTransform.Rotate(0f, 0f, rotationOffset);
				}
			}
			else
			{
				ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor4 = owner;
				rotationOffset = 0f;
				screenLayerCustomProfileCardEditor4.WorkSpaceView.DisableRotationLine();
				target.RectTransform.Rotate(0f, 0f, num);
			}
			UpdateScreenEditParametersIfActive();
		}

		public void ScreenPointToLocalPointInContent(global::UnityEngine.Vector2 inputScreenPoint, out global::UnityEngine.Vector2 localPoint)
		{
			global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(cam: global::Sekai.ScreenManager.Instance.RenderCamera, rect: owner.ProfileCardRectTransform, screenPoint: inputScreenPoint, localPoint: out localPoint);
		}

		public global::UnityEngine.Touch GetTouch(global::UnityEngine.Touch[] touches, int fingerId)
		{
			int num = touches.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				int num4 = 0;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (touches[(nint)num2].fingerId == fingerId)
					{
						break;
					}
					int num5 = touches.Length;
					if (num2 + 1L < num5)
					{
						num2++;
						num3 = (uint)num5;
						num4++;
						continue;
					}
					return default;
				}
				if ((uint)num4 >= (uint)touches.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return touches[(nint)num2];
			}
			return default;
		}

		private bool CanSnapMove(global::UnityEngine.Vector3 delta)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			float canSnapDeltaMoveValue = CustomProfileUtility.CanSnapDeltaMoveValue;
			return delta.z * delta.z + (delta.x * delta.x + delta.y * delta.y) < canSnapDeltaMoveValue * canSnapDeltaMoveValue;
		}

		private bool IsSnapMoveCandidate(float delta)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			if (CustomProfileUtility.DeltaMoveValuePerSnap > delta)
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				return -CustomProfileUtility.DeltaMoveValuePerSnap < delta;
			}
			return false;
		}

		private void CalcVericalSnapMoveTarget(ref global::UnityEngine.Vector3 editTargetPosition, global::UnityEngine.Vector3 eidtTargetOffset, global::UnityEngine.Vector3 targetPosition, ref bool isSnap, ref global::UnityEngine.Vector3 snapMinPosition, ref global::UnityEngine.Vector3 snapMaxPosition)
		{
			float x = editTargetPosition.x;
			if (!isSnap && IsSnapMoveCandidate(targetPosition.x - (eidtTargetOffset.x + x)))
			{
				editTargetPosition.x = targetPosition.x - eidtTargetOffset.x;
				isSnap = true;
			}
			if (IsSnapMoveCandidate(targetPosition.x - (eidtTargetOffset.x + x)))
			{
				float x2 = snapMaxPosition.x;
				float y = snapMaxPosition.y;
				float z = snapMaxPosition.z;
				snapMaxPosition = new global::UnityEngine.Vector3
				{
					x = ((!(x2 > eidtTargetOffset.x + targetPosition.x)) ? (eidtTargetOffset.x + targetPosition.x) : x2),
					y = ((!(y > eidtTargetOffset.y + targetPosition.y)) ? (eidtTargetOffset.y + targetPosition.y) : y),
					z = ((!(z > eidtTargetOffset.z + targetPosition.z)) ? (eidtTargetOffset.z + targetPosition.z) : z)
				};
				float x3 = snapMinPosition.x;
				float y2 = snapMinPosition.y;
				float z2 = snapMinPosition.z;
				snapMinPosition = new global::UnityEngine.Vector3
				{
					x = ((!(x3 < eidtTargetOffset.x + targetPosition.x)) ? (eidtTargetOffset.x + targetPosition.x) : x3),
					y = ((!(y2 < eidtTargetOffset.y + targetPosition.y)) ? (eidtTargetOffset.y + targetPosition.y) : y2),
					z = ((!(z2 < eidtTargetOffset.z + targetPosition.z)) ? (eidtTargetOffset.z + targetPosition.z) : z2)
				};
			}
		}

		private void CalcHorizontalSnapMoveTarget(ref global::UnityEngine.Vector3 editTargetPosition, global::UnityEngine.Vector3 eidtTargetOffset, global::UnityEngine.Vector3 targetPosition, ref bool isSnap, ref global::UnityEngine.Vector3 snapMinPosition, ref global::UnityEngine.Vector3 snapMaxPosition)
		{
			float y = editTargetPosition.y;
			if (!isSnap && IsSnapMoveCandidate(targetPosition.y - (eidtTargetOffset.y + y)))
			{
				editTargetPosition.y = targetPosition.y - eidtTargetOffset.y;
				isSnap = true;
			}
			if (IsSnapMoveCandidate(targetPosition.y - (eidtTargetOffset.y + y)))
			{
				float x = snapMaxPosition.x;
				float y2 = snapMaxPosition.y;
				float z = snapMaxPosition.z;
				snapMaxPosition = new global::UnityEngine.Vector3
				{
					x = ((!(x > eidtTargetOffset.x + targetPosition.x)) ? (eidtTargetOffset.x + targetPosition.x) : x),
					y = ((!(y2 > eidtTargetOffset.y + targetPosition.y)) ? (eidtTargetOffset.y + targetPosition.y) : y2),
					z = ((!(z > eidtTargetOffset.z + targetPosition.z)) ? (eidtTargetOffset.z + targetPosition.z) : z)
				};
				float x2 = snapMinPosition.x;
				float y3 = snapMinPosition.y;
				float z2 = snapMinPosition.z;
				snapMinPosition = new global::UnityEngine.Vector3
				{
					x = ((!(x2 < eidtTargetOffset.x + targetPosition.x)) ? (eidtTargetOffset.x + targetPosition.x) : x2),
					y = ((!(y3 < eidtTargetOffset.y + targetPosition.y)) ? (eidtTargetOffset.y + targetPosition.y) : y3),
					z = ((!(z2 < eidtTargetOffset.z + targetPosition.z)) ? (eidtTargetOffset.z + targetPosition.z) : z2)
				};
			}
		}

		private bool CanSnapRotation(float sqrDeltaAngle)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			float canSnapDeltaRotationDeg = CustomProfileUtility.CanSnapDeltaRotationDeg;
			return canSnapDeltaRotationDeg * canSnapDeltaRotationDeg > sqrDeltaAngle;
		}

		private bool IsSnappingRotation(global::UnityEngine.Vector3 eulerAngles, float offset)
		{
			float value;
			if (!(eulerAngles.z + offset > 360f))
			{
				value = eulerAngles.z + offset;
			}
			else
			{
				float num = eulerAngles.z + offset;
				while (num + -360f > 360f)
				{
					num += -360f;
				}
				value = num + -360f;
			}
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			float num2 = global::ReSekai.Decompiler.NativeImports.fmodf(value, CustomProfileUtility.RotationPerSnapDeg);
			float unsnappedRotationThresHoldDeg = CustomProfileUtility.UnsnappedRotationThresHoldDeg;
			float num3;
			if ((float)global::System.Math.Floor(num2) == float.PositiveInfinity)
			{
				num3 = -2.1474836E+09f;
			}
			else
			{
				float num4 = (float)global::System.Math.Floor(num2);
				num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			return unsnappedRotationThresHoldDeg > num3;
		}

		private global::UnityEngine.Quaternion SnapedRotation(global::UnityEngine.Quaternion rotation)
		{
			global::UnityEngine.Vector3 vector = rotation.eulerAngles;
			global::UnityEngine.Vector3 vector2 = vector;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			float rotationPerSnapDeg = CustomProfileUtility.RotationPerSnapDeg;
			float num = rotationPerSnapDeg;
			global::UnityEngine.Vector3 euler = default;
			float num2;
			if ((float)global::System.Math.Floor(vector2.z / rotationPerSnapDeg) == float.PositiveInfinity)
			{
				num2 = -2.1474836E+09f;
			}
			else
			{
				float num3 = (float)global::System.Math.Floor(vector2.z / rotationPerSnapDeg);
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			euler.z = num2 * num * ((float)3.141592653589793 / 180f);
			return global::UnityEngine.Quaternion.Euler(euler * 57.29578f);
		}

		private global::UnityEngine.Vector3 ClampPositionInProfileCard(global::UnityEngine.Vector3 position, global::UnityEngine.RectTransform target, global::UnityEngine.Vector2 offset)
		{
			global::UnityEngine.Rect rect = target.rect;
			global::UnityEngine.Rect profileCardRect = owner.ProfileCardRect;
			global::UnityEngine.Vector3 localScale = owner.ProfileCardRectTransform.localScale;
			global::UnityEngine.Rect rect2 = target.rect;
			global::UnityEngine.Vector2 pivot = target.pivot;
			return new global::UnityEngine.Vector3
			{
				x = (((profileCardRect.width + profileCardRect.x) * localScale.x < offset.x + (rect.width + rect.x + ((!(profileCardRect.x * localScale.x > position.x + rect.x - offset.x - rect2.width * ((1f - pivot.x) * 0.5f))) ? position.x : (position.x + (profileCardRect.x * localScale.x - (position.x + rect.x - rect2.width * ((1f - pivot.x) * 0.5f)))))) - rect2.width * ((1f - pivot.x) * 0.5f)) ? (((!(profileCardRect.x * localScale.x > position.x + rect.x - offset.x - rect2.width * ((1f - pivot.x) * 0.5f))) ? position.x : (position.x + (profileCardRect.x * localScale.x - (position.x + rect.x - rect2.width * ((1f - pivot.x) * 0.5f))))) + ((profileCardRect.width + profileCardRect.x) * localScale.x - (offset.x + (rect.width + rect.x + ((!(profileCardRect.x * localScale.x > position.x + rect.x - offset.x - rect2.width * ((1f - pivot.x) * 0.5f))) ? position.x : (position.x + (profileCardRect.x * localScale.x - (position.x + rect.x - rect2.width * ((1f - pivot.x) * 0.5f)))))) - rect2.width * ((1f - pivot.x) * 0.5f)))) : ((!(profileCardRect.x * localScale.x > position.x + rect.x - offset.x - rect2.width * ((1f - pivot.x) * 0.5f))) ? position.x : (position.x + (profileCardRect.x * localScale.x - (position.x + rect.x - rect2.width * ((1f - pivot.x) * 0.5f)))))),
				y = (((profileCardRect.height + profileCardRect.y) * localScale.y < offset.y + (rect.height + rect.y + ((!(profileCardRect.y * localScale.y > position.y + rect.y - offset.y)) ? position.y : (position.y + (profileCardRect.y * localScale.y - (position.y + rect.y - offset.y)))))) ? (((!(profileCardRect.y * localScale.y > position.y + rect.y - offset.y)) ? position.y : (position.y + (profileCardRect.y * localScale.y - (position.y + rect.y - offset.y)))) + ((profileCardRect.height + profileCardRect.y) * localScale.y - (offset.y + (rect.height + rect.y + ((!(profileCardRect.y * localScale.y > position.y + rect.y - offset.y)) ? position.y : (position.y + (profileCardRect.y * localScale.y - (position.y + rect.y - offset.y)))))))) : ((!(profileCardRect.y * localScale.y > position.y + rect.y - offset.y)) ? position.y : (position.y + (profileCardRect.y * localScale.y - (position.y + rect.y - offset.y))))),
				z = position.z
			};
		}

		private void UpdateFrameViewLayout(ProfileContentViewBase editTarget)
		{
			global::UnityEngine.Vector3 localScale = owner.ProfileCardRectTransform.localScale;
			global::UnityEngine.Vector3 ignoreInverseScale = editTarget.IgnoreInverseScale;
			global::UnityEngine.Vector3 localPosition = owner.EditTarget.RectTransform.localPosition;
			global::UnityEngine.Vector3 localScale2 = owner.ProfileCardRectTransform.localScale;
			global::UnityEngine.Vector3 localPosition2 = owner.ProfileCardRectTransform.localPosition;
			global::UnityEngine.Vector2 sizeDelta = editTarget.RectTransform.sizeDelta;
			global::UnityEngine.Quaternion localRotation = owner.EditTarget.RectTransform.localRotation;
			owner.FrameViewController.RectTransform.localPosition = new global::UnityEngine.Vector3
			{
				x = localPosition.x * localScale2.x + localPosition2.x,
				y = localPosition.y * localScale2.y + localPosition2.y,
				z = localPosition.z * localScale2.z + localPosition2.z
			};
			owner.FrameViewController.RectTransform.localRotation = localRotation;
			FrameViewController frameViewController = owner.FrameViewController;
			global::UnityEngine.RectTransform rectTransform = frameViewController.RectTransform;
			float x = frameViewController.SpaceSize.x;
			float y = frameViewController.SpaceSize.y;
			rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = localScale.x * ignoreInverseScale.x * sizeDelta.x + x * 0.5f,
				y = localScale.y * ignoreInverseScale.y * sizeDelta.y + y * 0.5f
			};
			global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Inverse(localRotation);
			owner.FrameViewController.SetOptionButtonRotation(new global::UnityEngine.Quaternion
			{
				x = localRotation.z * quaternion.y + (localRotation.x * quaternion.w + localRotation.w * quaternion.x) - localRotation.y * quaternion.z,
				y = localRotation.x * quaternion.z + (localRotation.y * quaternion.w + localRotation.w * quaternion.y) - localRotation.z * quaternion.x,
				z = localRotation.y * quaternion.x + (localRotation.z * quaternion.w + localRotation.w * quaternion.z) - localRotation.x * quaternion.y,
				w = localRotation.w * quaternion.w - localRotation.x * quaternion.x - localRotation.y * quaternion.y - localRotation.z * quaternion.z
			});
		}

		private void UpdateValidateFingers()
		{
			global::System.Collections.Generic.HashSet<int> pressMenuTagFingerSet = GetPressMenuTagFingerSet();
			ValidateFingers.Clear();
			if (TouchCount < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				global::UnityEngine.Touch[] array = Touches;
				if ((uint)num >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (!pressMenuTagFingerSet.Contains(array[(nint)num].fingerId))
				{
					global::UnityEngine.Touch[] array2 = Touches;
					if ((uint)num >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					ValidateFingers.Add(array2[(nint)num].fingerId);
				}
				if (num + 1L >= TouchCount)
				{
					break;
				}
				num++;
			}
		}

		private void UpdateSubEditUIPosition()
		{
			if (owner.EditTarget == null)
			{
				return;
			}
			UpdateFrameViewLayout(owner.EditTarget);
			global::UnityEngine.Vector3 localPosition = owner.EditButtonGroup.transform.localPosition;
			global::UnityEngine.Vector2 sizeDelta = owner.FrameViewController.RectTransform.sizeDelta;
			global::UnityEngine.Vector2 sizeDelta2 = owner.FrameViewController.RectTransform.sizeDelta;
			global::UnityEngine.Rect rect = owner.FrameViewController.ScaleButtonRectTransform.rect;
			bool flag = owner.EditTarget != null;
			ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor = owner;
			EditTargetUtilityButtonGroup editButtonGroup;
			global::UnityEngine.RectTransform rectTransform;
			float z2;
			float y2;
			float x2;
			if (flag)
			{
				global::UnityEngine.Vector2 anchoredPosition = screenLayerCustomProfileCardEditor.EditTarget.RectTransform.anchoredPosition;
				int width = global::UnityEngine.Screen.width;
				global::UnityEngine.Vector2 anchorMin = owner.EditTarget.RectTransform.anchorMin;
				int width2 = global::UnityEngine.Screen.width;
				editButtonGroup = owner.EditButtonGroup;
				if (anchoredPosition.x + anchorMin.x * (float)width >= (float)width2 * 0.5f)
				{
					editButtonGroup.ChangePlaceType(EditTargetUtilityButtonGroup.PlacedType.Left);
					global::UnityEngine.Vector3 localPosition2 = owner.FrameViewController.RectTransform.localPosition;
					EditTargetUtilityButtonGroup editButtonGroup2 = owner.EditButtonGroup;
					float y = global::UnityEngine.Vector3.left.y;
					float x = global::UnityEngine.Vector3.left.x;
					float z = global::UnityEngine.Vector3.left.z;
					rectTransform = editButtonGroup2.RectTransform;
					float num = localPosition2.x + ((!(sizeDelta.x > sizeDelta2.y)) ? sizeDelta2.y : sizeDelta.x) * 0.5f * x + (rect.width * 0.5f + 56f) * x;
					float num2 = localPosition2.y + ((!(sizeDelta.x > sizeDelta2.y)) ? sizeDelta2.y : sizeDelta.x) * 0.5f * y + (rect.width * 0.5f + 56f) * y;
					z2 = localPosition2.z + ((!(sizeDelta.x > sizeDelta2.y)) ? sizeDelta2.y : sizeDelta.x) * 0.5f * z + (rect.width * 0.5f + 56f) * z;
					y2 = num2;
					x2 = num;
					goto IL_05ef;
				}
			}
			else
			{
				editButtonGroup = screenLayerCustomProfileCardEditor.EditButtonGroup;
			}
			editButtonGroup.ChangePlaceType(EditTargetUtilityButtonGroup.PlacedType.Right);
			global::UnityEngine.Vector3 localPosition3 = owner.FrameViewController.RectTransform.localPosition;
			EditTargetUtilityButtonGroup editButtonGroup3 = owner.EditButtonGroup;
			float y3 = global::UnityEngine.Vector3.right.y;
			float x3 = global::UnityEngine.Vector3.right.x;
			float z3 = global::UnityEngine.Vector3.right.z;
			rectTransform = editButtonGroup3.RectTransform;
			float num3 = localPosition3.x + ((!(sizeDelta.x > sizeDelta2.y)) ? sizeDelta2.y : sizeDelta.x) * 0.5f * x3 + (rect.width * 0.5f + 56f) * x3;
			float num4 = localPosition3.y + ((!(sizeDelta.x > sizeDelta2.y)) ? sizeDelta2.y : sizeDelta.x) * 0.5f * y3 + (rect.width * 0.5f + 56f) * y3;
			z2 = localPosition3.z + ((!(sizeDelta.x > sizeDelta2.y)) ? sizeDelta2.y : sizeDelta.x) * 0.5f * z3 + (rect.width * 0.5f + 56f) * z3;
			y2 = num4;
			x2 = num3;
			IL_05ef:
			rectTransform.localPosition = ClampPositionInProfileCard(offset: global::UnityEngine.Vector2.zero, position: new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z2
			}, target: rectTransform);
		}

		private bool ShouldUpdateHierarchy(EditCommandType command)
		{
			return (command == EditCommandType.Destroy) | ((uint)(command + -5) < 4u);
		}
	}
}
