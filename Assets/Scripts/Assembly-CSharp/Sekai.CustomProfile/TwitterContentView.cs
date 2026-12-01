using System;
using CP;
using CP.Extensions;
using Sekai.UI;
using TMPro;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class TwitterContentView : GeneralContentViewBase, IStringValueChangable
	{
		private const string URL_FORMAT = "https://twitter.com/{0}";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh idInputField;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton openTwitterButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject editMark;

		public global::System.Action<string> onValueChanged;

		public string Value
		{
			get
			{
				return idInputField.text;
			}
			set
			{
				idInputField.text = value;
			}
		}

		public override void Setup(global::Sekai.GetUserProfileResponse source)
		{
			SetupTwitterID(source?.userProfile?.twitterId);
			string text = idInputField.text;
			openTwitterButton.enabled = !string.IsNullOrEmpty(text);
			idInputField.enabled = true;
			editMark.SetActive(value: true);
		}

		public override void Setup(global::Sekai.GetAnotherProfileResponse source)
		{
			SetupTwitterID(source?.userProfile?.twitterId);
			string text = idInputField.text;
			openTwitterButton.enabled = !string.IsNullOrEmpty(text);
			idInputField.enabled = false;
			editMark.SetActive(value: false);
		}

		private void SetupTwitterID(string twitterId)
		{
			idInputField.text = (twitterId.IsNullOrEmpty() ? string.Empty : twitterId);
		}

		public override void Release()
		{
		}

		private void Awake()
		{
			openTwitterButton.onClick.AddListener(() =>
			{
				if (!string.IsNullOrEmpty(idInputField.text))
				{
					global::UnityEngine.Application.OpenURL($"https://twitter.com/{idInputField.text}");
				}
			});
			idInputField.onEndEdit.AddListener((string _text) =>
			{
				string text = idInputField.text;
				global::Sekai.UI.CustomButton customButton = openTwitterButton;
				bool flag = string.IsNullOrEmpty(text);
				if (customButton is null)
				{
					throw new global::System.NullReferenceException();
				}
				customButton.enabled = !flag;
				global::CP.SystemUtility.SafeCallback(onValueChanged, _text);
			});
			idInputField.contentType = global::TMPro.TMP_InputField.ContentType.Custom;
			idInputField.lineType = global::TMPro.TMP_InputField.LineType.SingleLine;
			idInputField.inputType = global::TMPro.TMP_InputField.InputType.Standard;
			idInputField.keyboardType = global::UnityEngine.TouchScreenKeyboardType.ASCIICapable;
			idInputField.characterValidation = global::TMPro.TMP_InputField.CharacterValidation.None;
		}
	}
}
