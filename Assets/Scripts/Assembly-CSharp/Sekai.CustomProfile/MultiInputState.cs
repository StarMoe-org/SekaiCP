using Sekai.FSM;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class MultiInputState : global::Sekai.FSM.IState
	{
		private readonly EditContentState parent;

		private global::UnityEngine.Quaternion prevRotation = global::UnityEngine.Quaternion.identity;

		private global::UnityEngine.Vector3 prevScale = global::UnityEngine.Vector3.zero;

		private global::UnityEngine.Vector3 prevVector = global::UnityEngine.Vector3.zero;

		public MultiInputState(EditContentState parent)
		{
			this.parent = parent;
		}

		public void OnEnter()
		{
			EditContentState editContentState = parent;
			ScreenLayerCustomProfileCardEditor owner = editContentState.owner;
			editContentState.IgnoreOpenParameterEditControl = true;
			owner.FrameViewController.CanUseClickEvent = false;
			editContentState.UpdatePrevInputInfo();
			global::UnityEngine.Quaternion localRotation = parent.owner.EditTarget.transform.localRotation;
			EditContentState editContentState2 = parent;
			prevRotation = localRotation;
			global::UnityEngine.Vector3 localScale = editContentState2.owner.EditTarget.transform.localScale;
			EditContentState editContentState3 = parent;
			prevScale = localScale;
			if (editContentState3.owner.EditTarget.IsSelectable)
			{
				parent.owner.FrameViewController.SetActiveDestroyHandler(active: false);
				parent.owner.FrameViewController.SetActiveRotationHandler(active: false);
				parent.owner.FrameViewController.SetActiveScaleHandler(active: false);
				parent.owner.FrameViewController.SetActiveDuplicateHandler(active: false);
				parent.owner.EditButtonGroup.Hide();
			}
			parent.UpdateCachedFontSizeIfEditTargetIsText();
			int fingerId = parent.ValidateFingers[0];
			int fingerId2 = parent.ValidateFingers[1];
			EditContentState editContentState4 = parent;
			global::UnityEngine.Vector2 position = editContentState4.GetTouch(editContentState4.Touches, fingerId).position;
			EditContentState editContentState5 = parent;
			global::UnityEngine.Vector2 position2 = editContentState5.GetTouch(editContentState5.Touches, fingerId2).position;
			prevVector = new global::UnityEngine.Vector3
			{
				x = position.x - position2.x,
				y = position.y - position2.y
			};
		}

		public void OnExit()
		{
			global::UnityEngine.Vector3 localScale = parent.owner.EditTarget.transform.localScale;
			ProfileContentViewBase editTarget = parent.owner.EditTarget;
			float x = prevScale.x;
			float y = prevScale.y;
			float z = prevScale.z;
			global::UnityEngine.Vector3 vector = editTarget.transform.localRotation.eulerAngles;
			global::UnityEngine.Vector3 vector2 = vector;
			global::UnityEngine.Vector3 vector3 = prevRotation.eulerAngles;
			global::UnityEngine.Vector3 vector4 = vector3;
			if ((localScale.x - x) * (localScale.x - x) + (localScale.y - y) * (localScale.y - y) + (localScale.z - z) * (localScale.z - z) > 0.01f || (vector2.z - vector4.z) * (vector2.z - vector4.z) + ((vector2.x - vector4.x) * (vector2.x - vector4.x) + (vector2.y - vector4.y) * (vector2.y - vector4.y)) > 0.01f)
			{
				parent.ExecuteEditCommandBy(EditCommandType.ScaleAndRotation);
			}
			parent.owner.WorkSpaceView.DisableRotationLine();
		}

		public void OnUpdate()
		{
			if (parent.owner.EditTarget.IsSelectable)
			{
				int fingerId = parent.ValidateFingers[0];
				int fingerId2 = parent.ValidateFingers[1];
				EditContentState editContentState = parent;
				global::UnityEngine.Vector2 position = editContentState.GetTouch(editContentState.Touches, fingerId).position;
				EditContentState editContentState2 = parent;
				global::UnityEngine.Vector2 position2 = editContentState2.GetTouch(editContentState2.Touches, fingerId2).position;
				if (parent.owner.EditTarget.Rotatable)
				{
					EditContentState editContentState3 = parent;
					editContentState3.UpdateRotationWithSnap(editContentState3.owner.EditTarget, prevVector: prevVector, currentVector: new global::UnityEngine.Vector3
					{
						x = position.x - position2.x,
						y = position.y - position2.y
					});
				}
				if (parent.owner.EditTarget.Scalable)
				{
					EditContentState editContentState4 = parent;
					ProfileContentViewBase editTarget = editContentState4.owner.EditTarget;
					editContentState4.UpdateScale(editTarget, editTarget.RectTransform.rotation * new global::UnityEngine.Vector3
					{
						x = position.x - position2.x,
						y = position.y - position2.y
					}, parent.owner.EditTarget.RectTransform.rotation * prevVector, isGesture: true);
				}
				prevVector = new global::UnityEngine.Vector3
				{
					x = position.x - position2.x,
					y = position.y - position2.y
				};
			}
		}
	}
}
