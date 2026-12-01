using System;
using System.Runtime.CompilerServices;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class EditTextParameterViewController : global::UnityEngine.MonoBehaviour, IEditParameterViewController
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh inputField;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomSlider textSizeSlider;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton fontSelectButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup alignToggleGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomSlider borderSizeSlider;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton textColorButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton borderColorButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage textColorView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage borderColorView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh fontView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomSlider lineSpaceSlider;

		private GenerateTextData sendContentData;

		private TextContentView editTarget;

		private ScreenLayerCustomProfileCardEditor editor;

		private CustomProfileEditParameterSubWindow parentDialog;

		private GenerateTextData textDataOnSetup;

		private string cachedText = string.Empty;

		/// <summary>The input's characterLimit from the prefab, before CPLimits replaces it.</summary>
		private int gameCharacterLimit = -1;

		void IEditParameterViewController.Setup(ScreenLayerCustomProfileCardEditor editor, CustomProfileEditParameterSubWindow parent)
		{
			this.editor = editor;
			parentDialog = parent;
			gameObject.SetActive(value: true);
			ProfileContentViewBase profileContentViewBase = editor.EditTarget;
			if (profileContentViewBase is not null)
			{
				editTarget = profileContentViewBase as TextContentView;
				if (profileContentViewBase is TextContentView)
				{
					TextContentView textContentView = profileContentViewBase as TextContentView;
				}
			}
			else
			{
				editTarget = null;
			}
			textDataOnSetup = new GenerateTextData(editTarget);
			editTarget.OnFontSizeValueChanged = (float _val) =>
			{
				textSizeSlider.value = _val;
			};
			InitializeData(out sendContentData);
			editTarget.Refresh(sendContentData);
			cachedText = sendContentData.text;
			GenerateTextData generateTextData = sendContentData;
			// Before the text goes in: the input cuts anything longer than its limit.
			if (gameCharacterLimit < 0)
			{
				gameCharacterLimit = inputField.characterLimit;
			}
			inputField.characterLimit = global::Sekai.CPEditor.CPLimits.TextLength(gameCharacterLimit);
			inputField.text = generateTextData.text;
			inputField.onValueChanged.AddListener((string text) =>
			{
				sendContentData.text = text;
				EditTextParameterViewController editTextParameterViewController = this;
				editTextParameterViewController.editTarget.Refresh(editTextParameterViewController.sendContentData);
			});
			inputField.onEndEdit.AddListener((string text) =>
			{
				if (global::Sekai.NGWordChecker.CheckNGWords(text))
				{
					global::Sekai.NGWordChecker.ShowNGWordSubWindow(() =>
					{
						EditTextParameterViewController editTextParameterViewController = this;
						editTextParameterViewController.inputField.text = editTextParameterViewController.cachedText;
					});
				}
				else
				{
					cachedText = text;
				}
			});
			global::Sekai.UI.CustomSlider customSlider = textSizeSlider;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			if (customSlider is null)
			{
				throw new global::System.NullReferenceException();
			}
			customSlider.minValue = CustomProfileUtility.MinTextFontSize;
			global::Sekai.UI.CustomSlider customSlider2 = textSizeSlider;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			if (customSlider2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			customSlider2.maxValue = CustomProfileUtility.MaxTextFontSize;
			GenerateTextData generateTextData2 = sendContentData;
			textSizeSlider.value = generateTextData2.fontSize;
			textSizeSlider.onValueChanged.AddListener((float value) =>
			{
				EditTextParameterViewController editTextParameterViewController = this;
				GenerateTextData generateTextData6 = editTextParameterViewController.sendContentData;
				generateTextData6.fontSize = value;
				editTextParameterViewController.editTarget.Refresh(generateTextData6);
			});
			borderSizeSlider.minValue = 0f;
			borderSizeSlider.maxValue = 100f;
			GenerateTextData generateTextData3 = sendContentData;
			borderSizeSlider.value = generateTextData3.outlineSize * 100f;
			borderSizeSlider.onValueChanged.AddListener((float value) =>
			{
				EditTextParameterViewController editTextParameterViewController = this;
				GenerateTextData generateTextData6 = editTextParameterViewController.sendContentData;
				generateTextData6.outlineSize = value * 0.01f;
				editTextParameterViewController.editTarget.Refresh(generateTextData6);
			});
			lineSpaceSlider.minValue = -100f;
			lineSpaceSlider.maxValue = 100f;
			GenerateTextData generateTextData4 = sendContentData;
			lineSpaceSlider.value = generateTextData4.lineSpacing;
			lineSpaceSlider.onValueChanged.AddListener((float value) =>
			{
				EditTextParameterViewController editTextParameterViewController = this;
				GenerateTextData generateTextData6 = editTextParameterViewController.sendContentData;
				generateTextData6.lineSpacing = value;
				editTextParameterViewController.editTarget.Refresh(generateTextData6);
			});
			GenerateTextData generateTextData5 = sendContentData;
			global::Sekai.UI.CustomIndexToggleGroup customIndexToggleGroup = alignToggleGroup;
			int align = generateTextData5.align;
			customIndexToggleGroup.SelectedIndex = ((align + -513 != 3) ? (((align + -513 == 1) ? 1 : 0) & 1) : 2);
			alignToggleGroup.OnSelectedIndexChanged = (int index) =>
			{
				EditTextParameterViewController editTextParameterViewController = this;
				GenerateTextData generateTextData6 = editTextParameterViewController.sendContentData;
				generateTextData6.align = index switch
				{
					2 => 516, 
					1 => 514, 
					_ => 513, 
				};
				editTextParameterViewController.editTarget.Refresh(generateTextData6);
			};
			fontSelectButton.onClick.AddListener(() =>
			{
				global::Sekai.CustomProfileFontSelectorSubWindow customProfileFontSelectorSubWindow = CustomProfileUtility.OpenFontSelector(OnDecideFont, sendContentData.fontId);
				CustomProfileEditParameterSubWindow customProfileEditParameterSubWindow = parent;
				customProfileEditParameterSubWindow.SetOnClickCloseEvent(customProfileEditParameterSubWindow.ResetOnClickCloseEvent);
				parent.Hide();
			});
			CustomProfileUtility.SetFont(fontView, editTarget.FontId);
			textColorButton.onClick.AddListener(() =>
			{
				global::Sekai.CustomProfileColorPickerSubWindow customProfileColorPickerSubWindow = CustomProfileUtility.OpenColorPicker(OnDecideTextColor, "WORD_FONT_COLOR_SELECT", sendContentData.fontColorId);
				CustomProfileEditParameterSubWindow customProfileEditParameterSubWindow = parent;
				customProfileEditParameterSubWindow.SetOnClickCloseEvent(customProfileEditParameterSubWindow.ResetOnClickCloseEvent);
				parent.Hide();
			});
			borderColorButton.onClick.AddListener(() =>
			{
				global::Sekai.CustomProfileColorPickerSubWindow customProfileColorPickerSubWindow = CustomProfileUtility.OpenColorPicker(OnDecideBorderColor, "WORD_FONT_OUTLINE_COLOR_SELECT", sendContentData.outlineColorId);
				CustomProfileEditParameterSubWindow customProfileEditParameterSubWindow = parent;
				customProfileEditParameterSubWindow.SetOnClickCloseEvent(customProfileEditParameterSubWindow.ResetOnClickCloseEvent);
				parent.Hide();
			});
		}

		private void OnDecideFont(MasterFont masterFont)
		{
			CustomProfileUtility.SetFont(fontView, masterFont.id);
			sendContentData.fontId = masterFont.id;
			DecideSelectContent();
		}

		private void OnDecideTextColor(global::UnityEngine.Color color)
		{
			MasterTextColor masterColorFromColorCode = CustomProfileUtility.GetMasterColorFromColorCode(global::Sekai.ColorUtility.ToColorCode(color));
			textColorView.color = color;
			sendContentData.fontColorId = masterColorFromColorCode.id;
			DecideSelectContent();
		}

		private void OnDecideBorderColor(global::UnityEngine.Color color)
		{
			MasterTextColor masterColorFromColorCode = CustomProfileUtility.GetMasterColorFromColorCode(global::Sekai.ColorUtility.ToColorCode(color));
			borderColorView.color = color;
			sendContentData.outlineColorId = masterColorFromColorCode.id;
			DecideSelectContent();
		}

		private void DecideSelectContent()
		{
			editTarget.Refresh(sendContentData);
			parentDialog.Show();
			parentDialog.ResetOnClickCloseEvent();
		}

		private void InitializeData(out GenerateTextData data)
		{
			GenerateTextData generateTextData = new GenerateTextData();
			generateTextData.text = editTarget.Value;
			generateTextData.align = (int)editTarget.Align;
			generateTextData.fontId = editTarget.FontId;
			generateTextData.fontSize = editTarget.FontSize;
			generateTextData.outlineSize = editTarget.OutlineSize;
			generateTextData.outlineColorId = editTarget.OutlineColorId;
			generateTextData.fontColorId = editTarget.FontColorId;
			generateTextData.lineSpacing = editTarget.LineSpacing;
			data = generateTextData;
			GenerateTextData generateTextData2 = data;
			textColorView.color = CustomProfileUtility.GetColorFromColorId(generateTextData2.fontColorId);
			int outlineColorId = data.outlineColorId;
			borderColorView.color = CustomProfileUtility.GetColorFromColorId(outlineColorId);
		}

		void IEditParameterViewController.UpdateParameter(ProfileContentViewBase content)
		{
		}

		void IEditParameterViewController.Release()
		{
			alignToggleGroup.OnSelectedIndexChanged = null;
			editTarget.OnFontSizeValueChanged = null;
			if (!new GenerateTextData(editTarget).Equals(textDataOnSetup))
			{
				TextContentView textContent = editTarget;
				editor.ExecuteControlCommand(new TextCommand(textContent, textDataOnSetup));
			}
			inputField.onEndEdit.RemoveAllListeners();
			textSizeSlider.onValueChanged.RemoveAllListeners();
			borderSizeSlider.onValueChanged.RemoveAllListeners();
			lineSpaceSlider.onValueChanged.RemoveAllListeners();
			fontSelectButton.onClick.RemoveAllListeners();
			textColorButton.onClick.RemoveAllListeners();
			borderColorButton.onClick.RemoveAllListeners();
			gameObject.SetActive(value: false);
		}
	}
}
