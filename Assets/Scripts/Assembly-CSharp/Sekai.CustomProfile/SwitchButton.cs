using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.CustomProfile
{
	public class SwitchButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private PointerHandle handle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage enableImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage disableImage;

		public global::System.Action onSelected;

		public bool IsSelected => handle.IsDown;

		public global::UnityEngine.UI.Button.ButtonClickedEvent OnSelected => button.onClick;

		public bool IsShowEnableImage => enableImage.gameObject.activeSelf;

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(bool enable)
		{
			enableImage.gameObject.SetActive(enable);
			disableImage.gameObject.SetActive(!enable);
		}

		private void Awake()
		{
			if (!(handle != null))
			{
				return;
			}
			PointerHandle pointerHandle = handle;
			global::System.Delegate obj = global::System.Delegate.Combine(pointerHandle.OnUp, (global::System.Action<global::UnityEngine.EventSystems.PointerEventData, global::Sekai.CustomProfile.EditCommandType>)((global::UnityEngine.EventSystems.PointerEventData data, EditCommandType type) =>
			{
				global::CP.SystemUtility.SafeCallback(onSelected);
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
			pointerHandle.OnUp = action;
		}
	}
}
