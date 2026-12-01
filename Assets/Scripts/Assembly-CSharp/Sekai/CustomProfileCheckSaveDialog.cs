using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CustomProfileCheckSaveDialog : Common1ButtonDialog
	{
		public enum SelectType
		{
			None,
			NotSave,
			Save
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton notSaveButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton saveButton;

		private SelectType selectedType;

		public global::System.Action<global::Sekai.CustomProfileCheckSaveDialog.SelectType> onClosed;

		protected override void OnClickOK()
		{
			selectedType = SelectType.None;
			base.OnClickOK();
		}

		protected override void OnFinishCloseAnimationCallback()
		{
			base.OnFinishCloseAnimationCallback();
			global::CP.SystemUtility.SafeCallback(onClosed, selectedType);
		}

		protected override void Awake()
		{
			AwakeProcess();
			saveButton.onClick.AddListener(() =>
			{
				selectedType = SelectType.Save;
				Close();
			});
			notSaveButton.onClick.AddListener(() =>
			{
				selectedType = SelectType.NotSave;
				Close();
			});
		}
	}
}
