using System;
using CP;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.CustomProfile
{
	public class PointerHandle : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IPointerUpHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IPointerExitHandler
	{
		[global::UnityEngine.SerializeField]
		private EditCommandType type = EditCommandType.Scale;

		private int pointerId;

		public global::System.Action<global::UnityEngine.EventSystems.PointerEventData, global::Sekai.CustomProfile.EditCommandType> OnUp { get; set; }

		public global::System.Action<global::UnityEngine.EventSystems.PointerEventData, global::Sekai.CustomProfile.EditCommandType> OnDown { get; set; }

		public global::UnityEngine.RectTransform RectTransform
		{
			get
			{
				global::UnityEngine.Transform transform = base.transform;
				if (transform is null)
				{
					return null;
				}
				return transform as global::UnityEngine.RectTransform;
			}
		}

		public EditCommandType Type => type;

		public bool IsDown { get; private set; }

		public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			int num = eventData.pointerId;
			if ((uint)(num + 1) <= 1u && pointerId == num)
			{
				if (IsDown)
				{
					global::CP.SystemUtility.SafeCallback(OnUp, eventData, type);
				}
				IsDown = false;
			}
		}

		public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			int num = eventData.pointerId;
			if ((uint)(num + 1) <= 1u)
			{
				pointerId = num;
				IsDown = true;
				global::CP.SystemUtility.SafeCallback(OnDown, eventData, type);
			}
		}

		public void OnPointerExit(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			int num = eventData.pointerId;
			if ((uint)(num + 1) <= 1u && pointerId == num)
			{
				IsDown = false;
			}
		}

		private void OnDisable()
		{
			IsDown = false;
		}
	}
}
