using System;
using Beebyte.Obfuscator;
using CP;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.CustomProfile
{
	public class FrameViewController : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerClickHandler, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IDragHandler
	{
		[global::UnityEngine.SerializeField]
		private PointerHandle[] pointerUnitInfo;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 spaceSize;

		private global::UnityEngine.RectTransform rectTransform;

		private int selectedIndex;

		private int pointerIdOnDown;

		public EditCommandType SelectedType => pointerUnitInfo[selectedIndex].Type;

		public bool IsSelectedAnythingIgnoreLock => (uint)selectedIndex >> 31 == 0;

		public global::UnityEngine.RectTransform RectTransform => rectTransform;

		public global::UnityEngine.RectTransform DestroyButtonRectTransform { get; private set; }

		public global::UnityEngine.RectTransform DuplicateButtonRectTransform { get; private set; }

		public global::UnityEngine.RectTransform RotationButtonRectTransform { get; private set; }

		public global::UnityEngine.RectTransform ScaleButtonRectTransform { get; private set; }

		public global::System.Action<global::Sekai.CustomProfile.EditCommandType> OnStartControl { get; set; }

		public global::UnityEngine.Vector2 SpaceSize => spaceSize;

		public bool CanUseClickEvent { get; set; }

		public global::System.Action OnClick { get; set; }

		public bool EnableClickEvent { get; set; }

		public bool IsDownDestory()
		{
			PointerHandle[] array = pointerUnitInfo;
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				PointerHandle pointerHandle;
				while (true)
				{
					pointerHandle = array[(nint)num2];
					if (pointerHandle.Type == EditCommandType.Destroy)
					{
						break;
					}
					if (num3 + 1 < num)
					{
						num2 = (uint)(num3 + 1);
						num3++;
						continue;
					}
					return false;
				}
				return pointerHandle.IsDown;
			}
			return false;
		}

		public bool IsDownDuplicate()
		{
			PointerHandle[] array = pointerUnitInfo;
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				PointerHandle pointerHandle;
				while (true)
				{
					pointerHandle = array[(nint)num2];
					if (pointerHandle.Type == EditCommandType.Duplicate)
					{
						break;
					}
					if (num3 + 1 < num)
					{
						num2 = (uint)(num3 + 1);
						num3++;
						continue;
					}
					return false;
				}
				return pointerHandle.IsDown;
			}
			return false;
		}

		public void SetActiveScaleHandler(bool active)
		{
			PointerHandle[] array = pointerUnitInfo;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				PointerHandle pointerHandle = array[(nint)num2];
				if (pointerHandle.Type == EditCommandType.Scale)
				{
					ChangeActiveOf(pointerHandle.transform, active);
					array = pointerUnitInfo;
				}
				num++;
				num2++;
			}
		}

		public void SetActiveRotationHandler(bool active)
		{
			PointerHandle[] array = pointerUnitInfo;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				PointerHandle pointerHandle = array[(nint)num2];
				if (pointerHandle.Type == EditCommandType.Rotation)
				{
					ChangeActiveOf(pointerHandle.transform, active);
					array = pointerUnitInfo;
				}
				num++;
				num2++;
			}
		}

		public void SetActiveDestroyHandler(bool active)
		{
			PointerHandle[] array = pointerUnitInfo;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				PointerHandle pointerHandle = array[(nint)num2];
				if (pointerHandle.Type == EditCommandType.Destroy)
				{
					ChangeActiveOf(pointerHandle.transform, active);
					array = pointerUnitInfo;
				}
				num++;
				num2++;
			}
		}

		public void SetActiveDuplicateHandler(bool active)
		{
			PointerHandle[] array = pointerUnitInfo;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				PointerHandle pointerHandle = array[(nint)num];
				if (pointerHandle.Type == EditCommandType.Duplicate)
				{
					ChangeActiveOf(pointerHandle.transform, active);
				}
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void SetForceButtonScale(ProfileContentViewBase editTarget, global::UnityEngine.Vector3 scale)
		{
			DestroyButtonRectTransform.localScale = scale;
			global::UnityEngine.RectTransform rectTransform;
			float z;
			float y2;
			float x2;
			if (editTarget != null && editTarget.Scalable)
			{
				rectTransform = ScaleButtonRectTransform;
				float x = scale.x;
				float y = scale.y;
				z = scale.z;
				y2 = y;
				x2 = x;
			}
			else
			{
				rectTransform = ScaleButtonRectTransform;
				y2 = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
				x2 = global::UnityEngine.Vector3.zero.x;
			}
			rectTransform.localScale = new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
			global::UnityEngine.RectTransform rectTransform2;
			float z2;
			float y4;
			float x4;
			if (editTarget != null && editTarget.Rotatable)
			{
				rectTransform2 = RotationButtonRectTransform;
				float x3 = scale.x;
				float y3 = scale.y;
				z2 = scale.z;
				y4 = y3;
				x4 = x3;
			}
			else
			{
				rectTransform2 = RotationButtonRectTransform;
				y4 = global::UnityEngine.Vector3.zero.y;
				z2 = global::UnityEngine.Vector3.zero.z;
				x4 = global::UnityEngine.Vector3.zero.x;
			}
			rectTransform2.localScale = new global::UnityEngine.Vector3
			{
				x = x4,
				y = y4,
				z = z2
			};
			global::UnityEngine.RectTransform rectTransform3;
			float z3;
			float y6;
			float x6;
			if (editTarget != null && editTarget.Duplicatable)
			{
				rectTransform3 = DuplicateButtonRectTransform;
				float x5 = scale.x;
				float y5 = scale.y;
				z3 = scale.z;
				y6 = y5;
				x6 = x5;
			}
			else
			{
				rectTransform3 = DuplicateButtonRectTransform;
				y6 = global::UnityEngine.Vector3.zero.y;
				z3 = global::UnityEngine.Vector3.zero.z;
				x6 = global::UnityEngine.Vector3.zero.x;
			}
			rectTransform3.localScale = new global::UnityEngine.Vector3
			{
				x = x6,
				y = y6,
				z = z3
			};
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh()
		{
			selectedIndex = -1;
			CanUseClickEvent = true;
		}

		public void SetOptionButtonRotation(global::UnityEngine.Quaternion rotation)
		{
			PointerHandle[] array = pointerUnitInfo;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				array[(nint)num2].transform.rotation = rotation;
				array = pointerUnitInfo;
				num++;
				num2++;
			}
		}

		public void ChangeEnableStatus(ProfileContentViewBase content)
		{
			SetActiveDestroyHandler(!content.Lock && content.IsValid);
			bool flag = !content.Lock && content.IsValid;
			bool rotatable = content.Rotatable;
			SetActiveRotationHandler(flag && rotatable);
			bool flag2 = !content.Lock && content.IsValid;
			bool scalable = content.Scalable;
			SetActiveScaleHandler(flag2 && scalable);
			bool flag3 = !content.Lock && content.IsValid;
			bool duplicatable = content.Duplicatable;
			SetActiveDuplicateHandler(flag3 && duplicatable);
		}

		private void Awake()
		{
			global::UnityEngine.Transform transform = base.transform;
			if (transform is not null)
			{
				this.rectTransform = transform as global::UnityEngine.RectTransform;
				global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
			}
			else
			{
				this.rectTransform = null;
			}
			PointerHandle[] array = pointerUnitInfo;
			int num = 4;
			long num2 = 4L;
			while (true)
			{
				if (num + -4 >= array.Length)
				{
					return;
				}
				int captureIndex = num + -4;
				PointerHandle[] array2 = pointerUnitInfo;
				if ((uint)(num + -4) >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				PointerHandle pointerHandle = array2[(nint)(num2 + -4L)];
				global::System.Delegate obj = global::System.Delegate.Combine(pointerHandle.OnDown, (global::System.Action<global::UnityEngine.EventSystems.PointerEventData, global::Sekai.CustomProfile.EditCommandType>)((global::UnityEngine.EventSystems.PointerEventData _eventData, EditCommandType param) =>
				{
					FrameViewController frameViewController = this;
					int num3 = captureIndex;
					global::System.Action<global::Sekai.CustomProfile.EditCommandType> action2 = frameViewController.OnStartControl;
					frameViewController.selectedIndex = num3;
					global::CP.SystemUtility.SafeCallback(action2, param);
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
				PointerHandle[] array3 = pointerUnitInfo;
				if ((uint)(num + -4) >= (uint)array3.Length)
				{
					break;
				}
				PointerHandle pointerHandle2 = array3[(nint)(num2 + -4L)];
				EditCommandType type = pointerHandle2.Type;
				if ((uint)(type + -2) <= 9u)
				{
					switch (type + -2)
					{
					case EditCommandType.Inverse:
						DuplicateButtonRectTransform = pointerHandle2.RectTransform;
						break;
					case EditCommandType.LayerBack:
						DestroyButtonRectTransform = pointerHandle2.RectTransform;
						break;
					case EditCommandType.Move:
						RotationButtonRectTransform = pointerHandle2.RectTransform;
						break;
					default:
						ScaleButtonRectTransform = pointerHandle2.RectTransform;
						break;
					case EditCommandType.Scale:
					case EditCommandType.Rotation:
					case EditCommandType.ScaleAndRotation:
					case EditCommandType.LayerUp:
					case EditCommandType.LayerDown:
					case EditCommandType.LayerFront:
						break;
					}
				}
				array = pointerUnitInfo;
				num++;
				num2++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private void ChangeActiveOf(global::UnityEngine.Transform target, bool enable)
		{
			float x;
			float y;
			float z;
			if (enable)
			{
				if (!(target.localScale.x < 1f))
				{
					return;
				}
				x = global::UnityEngine.Vector3.one.x;
				y = global::UnityEngine.Vector3.one.y;
				z = global::UnityEngine.Vector3.one.z;
			}
			else
			{
				if (!(target.localScale.x > 0f))
				{
					return;
				}
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			target.DOScale(new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			}, 0.1f);
		}

		void global::UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			CanUseClickEvent = (uint)((pointerIdOnDown = eventData.pointerId) + 1) < 2u;
		}

		void global::UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			CanUseClickEvent = false;
		}

		void global::UnityEngine.EventSystems.IDragHandler.OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			CanUseClickEvent = false;
		}

		void global::UnityEngine.EventSystems.IPointerClickHandler.OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (eventData.pointerId == pointerIdOnDown && CanUseClickEvent && EnableClickEvent)
			{
				global::CP.SystemUtility.SafeCallback(OnClick);
			}
		}

		public FrameViewController()
		{
			global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
			selectedIndex = -1;
			CanUseClickEvent = true;
			spaceSize = zero;
		}
	}
}
