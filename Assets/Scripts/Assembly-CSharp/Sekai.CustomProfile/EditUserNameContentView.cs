using System;
using System.Text.RegularExpressions;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using TMPro;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class EditUserNameContentView : GeneralContentViewBase, IStringValueChangable
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh nameInputField;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject editMark;

		private string userName = string.Empty;

		public global::System.Action<string> onValueChanged;

		public string Value
		{
			get
			{
				return nameInputField.text;
			}
			set
			{
				nameInputField.text = value;
			}
		}

		public override void Setup(global::Sekai.GetUserProfileResponse source)
		{
			SetupUserName(source.user?.userGamedata?.name);
			nameInputField.enabled = true;
			editMark.SetActive(value: true);
			string input = userName;
			nameInputField.text = RemoveInvisibleAndSpecialCharacters(input);
		}

		public override void Setup(global::Sekai.GetAnotherProfileResponse source)
		{
			SetupUserName(source.user?.name);
			nameInputField.enabled = false;
			editMark.SetActive(value: false);
			nameInputField.text = userName;
		}

		private string RemoveInvisibleAndSpecialCharacters(string input)
		{
			return global::System.Text.RegularExpressions.Regex.Replace(input, "[\\p{C}\\p{S}]", string.Empty);
		}

		private void SetupUserName(string word)
		{
			if (word.IsNullOrEmpty())
			{
				userName = string.Empty;
			}
			userName = word;
		}

		public override void Release()
		{
		}

		private void Awake()
		{
			nameInputField.onEndEdit.AddListener(OnEndEditNameAsync);
			nameInputField.contentType = global::TMPro.TMP_InputField.ContentType.Custom;
			nameInputField.lineType = global::TMPro.TMP_InputField.LineType.SingleLine;
			nameInputField.inputType = global::TMPro.TMP_InputField.InputType.Standard;
			nameInputField.keyboardType = global::UnityEngine.TouchScreenKeyboardType.NamePhonePad;
			nameInputField.characterValidation = global::TMPro.TMP_InputField.CharacterValidation.None;
		}

		private async void OnEndEditNameAsync(string newName)
		{
			if (string.IsNullOrEmpty(newName))
			{
				string messageBody = global::Sekai.WordingManager.Get("MSG_ERROR_NAME_INPUT_MIN");
				global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(messageBody);
				nameInputField.text = userName;
				return;
			}
			if (global::Sekai.NGWordChecker.CheckNGWords(newName))
			{
				global::Sekai.NGWordChecker.ShowNGWordSubWindow();
				nameInputField.text = userName;
				return;
			}
			global::Sekai.ScreenManager.Instance.DisableTapScreen(this);
			bool saved = global::Sekai.CPEditor.CPStore.ChangeUserName(newName);
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			global::Sekai.ScreenManager.Instance.EnableTapScreen(this);
			if (saved)
			{
				string text = (userName = newName);
				nameInputField.text = text;
				global::CP.SystemUtility.SafeCallback(onValueChanged, newName);
				global::Sekai.ScreenLayerHeader layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerHeader>(global::Sekai.MenuScreenType.Header);
				if (layerComponent != null)
				{
					layerComponent.SetScreenSubNameText(newName);
				}
			}
			else
			{
				nameInputField.text = userName;
			}
		}
	}
}
