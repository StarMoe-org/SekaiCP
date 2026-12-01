using System;
using CP;
using CP.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class CommentContentView : GeneralContentViewBase, IStringValueChangable
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh inputField;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject editMark;

		private string prevValue = string.Empty;

		public global::System.Action<string> onValueChanged;

		public string Value
		{
			get
			{
				return inputField.text;
			}
			set
			{
				inputField.text = value;
			}
		}

		public override void Setup(global::Sekai.GetUserProfileResponse source)
		{
			SetupComment(source.userProfile.word);
			inputField.enabled = true;
			editMark.SetActive(value: true);
		}

		public override void Setup(global::Sekai.GetAnotherProfileResponse source)
		{
			SetupComment(source.userProfile.word);
			inputField.enabled = false;
			editMark.SetActive(value: false);
		}

		private void SetupComment(string word)
		{
			inputField.text = (prevValue = (word.IsNullOrEmpty() ? string.Empty : word));
		}

		public override void Release()
		{
		}

		private void Awake()
		{
			inputField.onValueChanged.AddListener((string str) =>
			{
				inputField.text = str.ChangeNonBreakingSpace();
			});
			inputField.onEndEdit.AddListener(OnEndEdit);
		}

		private void OnEndEdit(string txt)
		{
			if (global::Sekai.NGWordChecker.CheckNGWords(inputField.text))
			{
				global::Sekai.NGWordChecker.ShowNGWordSubWindow();
				inputField.text = prevValue;
			}
			else
			{
				prevValue = inputField.text;
				global::CP.SystemUtility.SafeCallback(onValueChanged, inputField.text);
			}
		}
	}
}
