using System;
using CP;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class SingleInputState : global::Sekai.FSM.IState
	{
		private readonly EditContentState parent;

		private bool isProcessedBegan;

		private EditCommandType controlType;

		private int monitorFingerId;

		public SingleInputState(EditContentState parent)
		{
			this.parent = parent;
		}

		public void OnEnter()
		{
			parent.UpdatePrevInputInfo();
			int fingerId = parent.ValidateFingers[0];
			EditContentState editContentState = parent;
			monitorFingerId = fingerId;
			global::UnityEngine.Touch touch = editContentState.GetTouch(editContentState.Touches, fingerId);
			parent.UpdateLatestRaycastHitContent(touch.position);
			global::UnityEngine.Touch touch2 = default;
			UpdateControlType(ref touch2);
			EditContentState editContentState2 = parent;
			isProcessedBegan = false;
			editContentState2.UpdateCachedFontSizeIfEditTargetIsText();
		}

		public void OnExit()
		{
			EditCommandType editCommandType = controlType;
			controlType = EditCommandType.None;
			if (editCommandType != EditCommandType.None && editCommandType != EditCommandType.Destroy)
			{
				ExecuteCommandByCurrentControlType(editCommandType);
			}
			EditContentState editContentState = parent;
			isProcessedBegan = false;
			editContentState.ClearLatestContent();
			editContentState.owner.WorkSpaceView.SetActiveHorizontalLine(active: false);
			parent.owner.WorkSpaceView.SetActiveVerticalLine(active: false);
			parent.owner.WorkSpaceView.DisableRotationLine();
			parent.owner.FrameViewController.Refresh();
			parent.owner.EditButtonGroup.Refresh();
		}

		public void OnUpdate()
		{
			EditContentState editContentState = parent;
			global::UnityEngine.Touch touch = editContentState.GetTouch(editContentState.Touches, monitorFingerId);
			global::UnityEngine.TouchPhase phase = touch.phase;
			if ((uint)(phase + -1) >= 2u)
			{
				EditContentState editContentState5;
				switch (phase)
				{
				case global::UnityEngine.TouchPhase.Ended:
				{
					EditCommandType editCommandType = controlType;
					if (editCommandType == EditCommandType.None)
					{
						if (parent.LatestInputHitContent == null && isProcessedBegan)
						{
							EditContentState editContentState2 = parent;
							if (editContentState2.IsLatestInputOnlyHitEmptySpace)
							{
								if (editContentState2.GetPressMenuTagFingerSet().Count <= 0)
								{
									parent.DeselectEditTarget();
									parent.BackTopState();
								}
								goto IL_0393;
							}
						}
						editCommandType = controlType;
						if (editCommandType != EditCommandType.None)
						{
							controlType = EditCommandType.None;
							ExecuteCommandByCurrentControlType(editCommandType);
						}
						else
						{
							if (parent.LatestInputHitContent != null)
							{
								EditContentState editContentState3 = parent;
								if (editContentState3.owner.EditTarget != editContentState3.LatestInputHitContent && isProcessedBegan)
								{
									if (parent.GetPressMenuTagFingerSet().Count <= 0)
									{
										EditContentState editContentState4 = parent;
										editContentState4.ChangeEditTargetTo(editContentState4.LatestInputHitContent);
									}
									goto IL_0393;
								}
							}
							editCommandType = controlType;
							if (editCommandType != EditCommandType.None)
							{
								controlType = EditCommandType.None;
								ExecuteCommandByCurrentControlType(editCommandType);
							}
						}
					}
					else
					{
						controlType = EditCommandType.None;
						ExecuteCommandByCurrentControlType(editCommandType);
					}
					goto IL_0393;
				}
				case global::UnityEngine.TouchPhase.Began:
					{
						parent.UpdateLatestRaycastHitContent(touch.position);
						isProcessedBegan = true;
						global::UnityEngine.Touch touch2 = default;
						UpdateControlType(ref touch2);
						break;
					}
					IL_0393:
					editContentState5 = parent;
					isProcessedBegan = false;
					editContentState5.owner.FrameViewController.EnableClickEvent = true;
					break;
				}
			}
			else
			{
				EditContentState editContentState6 = parent;
				ScreenLayerCustomProfileCardEditor owner = editContentState6.owner;
				if (editContentState6.LatestInputHitContent == owner.EditTarget && parent.owner.EditTarget.IsSelectable && controlType == EditCommandType.None)
				{
					EditContentState editContentState7 = parent;
					global::UnityEngine.Touch touch3 = editContentState7.GetTouch(editContentState7.PrevTouches, monitorFingerId);
					global::UnityEngine.Vector2 position = touch.position;
					global::UnityEngine.Vector2 position2 = touch3.position;
					if ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y) > 1f)
					{
						EditContentState editContentState8 = parent;
						controlType = EditCommandType.Move;
						editContentState8.owner.FrameViewController.SetActiveDestroyHandler(active: false);
						parent.owner.FrameViewController.SetActiveRotationHandler(active: false);
						parent.owner.FrameViewController.SetActiveScaleHandler(active: false);
						parent.owner.FrameViewController.SetActiveDuplicateHandler(active: false);
						parent.owner.EditButtonGroup.Hide();
					}
				}
				else if (parent.LatestInputHitContent != null)
				{
					EditContentState editContentState9 = parent;
					if (editContentState9.owner.EditTarget != editContentState9.LatestInputHitContent && controlType == EditCommandType.None && parent.GetPressMenuTagFingerSet().Count <= 0)
					{
						EditContentState editContentState10 = parent;
						editContentState10.owner.FrameViewController.EnableClickEvent = false;
						editContentState10.ChangeEditTargetTo(editContentState10.LatestInputHitContent);
					}
				}
			}
			if (parent.owner.EditTarget != null && parent.owner.EditTarget.IsSelectable)
			{
				OnUpdateByControlUI(ref touch);
			}
		}

		private void UpdateControlType(ref global::UnityEngine.Touch touch)
		{
			if (parent.owner.FrameViewController.IsSelectedAnythingIgnoreLock && parent.owner.EditTarget.IsSelectable)
			{
				if ((uint)(controlType = parent.owner.FrameViewController.SelectedType) >> 1 << 1 != 10)
				{
					parent.owner.FrameViewController.SetActiveDestroyHandler(active: false);
					parent.owner.FrameViewController.SetActiveDuplicateHandler(active: false);
					parent.owner.FrameViewController.SetActiveRotationHandler(controlType == EditCommandType.Rotation);
					parent.owner.FrameViewController.SetActiveScaleHandler(controlType == EditCommandType.Scale);
					parent.owner.EditButtonGroup.Hide();
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
				}
			}
			else
			{
				EditCommandType selectedType = parent.owner.EditButtonGroup.SelectedType;
				if (selectedType != EditCommandType.None)
				{
					controlType = selectedType;
				}
				else
				{
					controlType = EditCommandType.None;
				}
			}
			parent.IgnoreOpenParameterEditControl = controlType != EditCommandType.None;
		}

		private void OnUpdateByControlUI(ref global::UnityEngine.Touch touch)
		{
			EditCommandType editCommandType = controlType;
			if ((uint)(editCommandType + -1) > 10u)
			{
				return;
			}
			switch (editCommandType + -1)
			{
			case EditCommandType.Rotation:
				return;
			case EditCommandType.ScaleAndRotation:
				return;
			case EditCommandType.LayerUp:
				return;
			case EditCommandType.LayerDown:
				return;
			case EditCommandType.LayerFront:
				return;
			case EditCommandType.LayerBack:
				return;
			case EditCommandType.Destroy:
				if (!parent.owner.FrameViewController.IsDownDuplicate())
				{
					goto IL_014c;
				}
				return;
			case EditCommandType.Inverse:
				if (parent.owner.FrameViewController.IsDownDestory())
				{
					return;
				}
				goto IL_014c;
			case EditCommandType.Scale:
				UpdateRotation(ref touch);
				return;
			case EditCommandType.Move:
				{
					UpdateScale(ref touch);
					return;
				}
				IL_014c:
				controlType = EditCommandType.None;
				return;
			}
			UpdateMove(ref touch);
			parent.UpdateScreenEditParametersIfActive();
		}

		private void UpdateMove(ref global::UnityEngine.Touch touch)
		{
			parent.ScreenPointToLocalPointInContent(touch.position, out var localPoint);
			EditContentState editContentState = parent;
			global::UnityEngine.Touch touch2 = editContentState.GetTouch(editContentState.PrevTouches, monitorFingerId);
			parent.ScreenPointToLocalPointInContent(touch2.position, out var localPoint2);
			parent.UpdateMoveWithSnap(new global::UnityEngine.Vector3
			{
				x = localPoint.x,
				y = localPoint.y
			}, new global::UnityEngine.Vector3
			{
				x = localPoint2.x,
				y = localPoint2.y
			});
		}

		private void UpdateScale(ref global::UnityEngine.Touch touch)
		{
			global::UnityEngine.Rect rect = parent.owner.EditTarget.RectTransform.rect;
			global::UnityEngine.Quaternion rotation = parent.owner.EditTarget.RectTransform.rotation;
			global::UnityEngine.Vector3 localPosition = parent.owner.EditTarget.RectTransform.localPosition;
			parent.ScreenPointToLocalPointInContent(touch.position, out var localPoint);
			global::UnityEngine.Vector3 vector = rotation * new global::UnityEngine.Vector3
			{
				x = rect.width + rect.x + localPosition.x,
				y = rect.height + rect.y + localPosition.y,
				z = localPosition.z + 0f
			};
			EditContentState editContentState = parent;
			global::UnityEngine.Touch touch2 = editContentState.GetTouch(editContentState.PrevTouches, monitorFingerId);
			parent.ScreenPointToLocalPointInContent(touch2.position, out var localPoint2);
			global::UnityEngine.Vector3 vector2 = rotation * new global::UnityEngine.Vector3
			{
				x = rect.width + rect.x + localPosition.x,
				y = rect.height + rect.y + localPosition.y,
				z = localPosition.z + 0f
			};
			global::UnityEngine.Vector3 currentVector = global::UnityEngine.Quaternion.Inverse(rotation) * new global::UnityEngine.Vector3
			{
				x = vector.x - localPoint.x,
				y = vector.y - localPoint.y,
				z = vector.z
			};
			global::UnityEngine.Vector3 prevVector = global::UnityEngine.Quaternion.Inverse(rotation) * new global::UnityEngine.Vector3
			{
				x = vector2.x - localPoint2.x,
				y = vector2.y - localPoint2.y,
				z = vector2.z
			};
			EditContentState editContentState2 = parent;
			editContentState2.UpdateScale(editContentState2.owner.EditTarget, currentVector, prevVector, isGesture: false);
		}

		private void UpdateRotation(ref global::UnityEngine.Touch touch)
		{
			global::UnityEngine.Vector3 localPosition = parent.owner.EditTarget.RectTransform.localPosition;
			parent.ScreenPointToLocalPointInContent(touch.position, out var localPoint);
			EditContentState editContentState = parent;
			global::UnityEngine.Touch touch2 = editContentState.GetTouch(editContentState.PrevTouches, monitorFingerId);
			parent.ScreenPointToLocalPointInContent(touch2.position, out var localPoint2);
			EditContentState editContentState2 = parent;
			editContentState2.UpdateRotationWithSnap(editContentState2.owner.EditTarget, new global::UnityEngine.Vector3
			{
				x = localPosition.x - localPoint.x,
				y = localPosition.y - localPoint.y,
				z = localPosition.z
			}, new global::UnityEngine.Vector3
			{
				x = localPosition.x - localPoint2.x,
				y = localPosition.y - localPoint2.y,
				z = localPosition.z
			});
		}

		private void ExecuteCommandByCurrentControlType(EditCommandType commandType)
		{
			if ((uint)(commandType + -1) <= 10u)
			{
				EditContentState editContentState;
				EditCommandType command;
				switch (commandType + -1)
				{
				case EditCommandType.Rotation:
					return;
				case EditCommandType.ScaleAndRotation:
					return;
				case EditCommandType.LayerUp:
					return;
				case EditCommandType.LayerDown:
					return;
				case EditCommandType.LayerFront:
					return;
				case EditCommandType.LayerBack:
					return;
				case EditCommandType.Destroy:
					editContentState = parent;
					command = EditCommandType.Duplicate;
					break;
				case EditCommandType.Inverse:
					parent.ExecuteEditCommandBy(EditCommandType.Destroy);
					parent.BackTopState();
					return;
				case EditCommandType.Scale:
					editContentState = parent;
					command = EditCommandType.Rotation;
					break;
				case EditCommandType.Move:
					editContentState = parent;
					command = EditCommandType.Scale;
					break;
				default:
					editContentState = parent;
					command = EditCommandType.Move;
					break;
				}
				editContentState.ExecuteEditCommandBy(command);
			}
		}
	}
}
