using System;
using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.CustomProfile
{
	public class ContentHierarchySizeHandle : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IDragHandler
	{
		private global::UnityEngine.Vector2 prevInputPosition = global::UnityEngine.Vector2.zero;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		public global::System.Action<global::UnityEngine.Vector2, global::UnityEngine.EventSystems.PointerEventData> onUpdate;

		public global::UnityEngine.UI.Button.ButtonClickedEvent OnChangeSize => button.onClick;

		void global::UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData data)
		{
			prevInputPosition = data.position;
		}

		void global::UnityEngine.EventSystems.IDragHandler.OnDrag(global::UnityEngine.EventSystems.PointerEventData data)
		{
			global::CP.SystemUtility.SafeCallback(onUpdate, prevInputPosition, data);
			prevInputPosition = data.position;
		}
	}
}
