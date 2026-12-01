using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class EditShapeParameterViewController : global::UnityEngine.MonoBehaviour, IEditParameterViewController
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomSlider shapeAlphaSlider;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomSlider borderAlphaSlider;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomSlider borderSizeSlider;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton shapeColorButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton borderColorButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage shapeColorView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage borderColorView;

		private IColorShapeContent colorTarget;

		private ColorShapeContentViewBase shapeTarget;

		private IconShapeContentView iconTarget;

		private ScreenLayerCustomProfileCardEditor editor;

		private CustomProfileEditParameterSubWindow parentDialog;

		private GenerateShapeData shapeDataOnSetup;

		private GenerateIconShapeData iconDataOnSetup;

		private string cachedText = string.Empty;

		void IEditParameterViewController.Setup(ScreenLayerCustomProfileCardEditor editor, CustomProfileEditParameterSubWindow parent)
		{
			this.editor = editor;
			parentDialog = parent;
			gameObject.SetActive(value: true);
			ProfileContentViewBase editTarget = editor.EditTarget;
			colorTarget = editTarget as IColorShapeContent;
			IColorShapeContent colorShapeContent = editTarget as IColorShapeContent;
			ProfileContentViewBase editTarget2 = editor.EditTarget;
			if (editTarget2 is not null)
			{
				shapeTarget = editTarget2 as ColorShapeContentViewBase;
				if (editTarget2 is ColorShapeContentViewBase)
				{
					ColorShapeContentViewBase colorShapeContentViewBase = editTarget2 as ColorShapeContentViewBase;
				}
			}
			else
			{
				shapeTarget = null;
			}
			ProfileContentViewBase editTarget3 = editor.EditTarget;
			if (editTarget3 is not null)
			{
				iconTarget = editTarget3 as IconShapeContentView;
				if (editTarget3 is IconShapeContentView)
				{
					IconShapeContentView iconShapeContentView = editTarget3 as IconShapeContentView;
				}
			}
			else
			{
				iconTarget = null;
			}
			if (shapeTarget != null)
			{
				shapeDataOnSetup = new GenerateShapeData(shapeTarget);
			}
			else if (iconTarget != null)
			{
				iconDataOnSetup = new GenerateIconShapeData(iconTarget);
			}
			bool flag = shapeTarget == null;
			borderAlphaSlider.gameObject.SetActive(!flag);
			borderSizeSlider.gameObject.SetActive(!flag);
			borderColorButton.gameObject.SetActive(!flag);
			borderColorView.gameObject.SetActive(!flag);
			shapeAlphaSlider.minValue = 0f;
			shapeAlphaSlider.maxValue = 100f;
			IColorShapeContent colorShapeContent2 = colorTarget;
			shapeAlphaSlider.value = colorShapeContent2.MainAlpha * 100f;
			shapeAlphaSlider.onValueChanged.AddListener((float value) =>
			{
				colorTarget.MainAlpha = value * 0.01f;
			});
			if (!flag)
			{
				borderAlphaSlider.minValue = 0f;
				borderAlphaSlider.maxValue = 100f;
				ColorShapeContentViewBase colorShapeContentViewBase2 = shapeTarget;
				borderAlphaSlider.value = colorShapeContentViewBase2.OutlineAlpha * 100f;
				borderAlphaSlider.onValueChanged.AddListener((float value) =>
				{
					shapeTarget.OutlineAlpha = value * 0.01f;
				});
				borderSizeSlider.minValue = 0f;
				borderSizeSlider.maxValue = 100f;
				ColorShapeContentViewBase colorShapeContentViewBase3 = shapeTarget;
				borderSizeSlider.value = colorShapeContentViewBase3.OutlineSize * 100f;
				borderSizeSlider.onValueChanged.AddListener((float value) =>
				{
					shapeTarget.OutlineSize = value * 0.01f;
				});
				ColorShapeContentViewBase colorShapeContentViewBase4 = shapeTarget;
				borderColorView.color = CustomProfileUtility.GetColorFromColorId(colorShapeContentViewBase4.OutlineColorId);
				borderColorButton.onClick.AddListener(() =>
				{
					global::Sekai.CustomProfileColorPickerSubWindow pickerSubWindow = null;
					pickerSubWindow = CustomProfileUtility.OpenColorPicker(OnDecideBorderColor, "WORD_SHAPE_OUTLINE_COLOR_SELECT", shapeTarget.OutlineColorId);
					parent.SetOnClickCloseEvent(() =>
					{
						pickerSubWindow.Close();
						parent.ResetOnClickCloseEvent();
					});
					parent.Hide();
				});
			}
			IColorShapeContent colorShapeContent3 = colorTarget;
			shapeColorView.color = CustomProfileUtility.GetColorFromColorId(colorShapeContent3.MainColorId);
			shapeColorButton.onClick.AddListener(() =>
			{
				global::Sekai.CustomProfileColorPickerSubWindow pickerSubWindow = null;
				pickerSubWindow = CustomProfileUtility.OpenColorPicker(OnDecideShapeColor, "WORD_SHAPE_MAIN_COLOR_SELECT", colorTarget.MainColorId);
				parent.SetOnClickCloseEvent(() =>
				{
					pickerSubWindow.Close();
					parent.ResetOnClickCloseEvent();
				});
				parent.Hide();
			});
		}

		private void OnDecideShapeColor(global::UnityEngine.Color color)
		{
			MasterTextColor masterColorFromColorCode = CustomProfileUtility.GetMasterColorFromColorCode(global::Sekai.ColorUtility.ToColorCode(color));
			shapeColorView.color = color;
			colorTarget.MainColorId = masterColorFromColorCode.id;
			DecideSelectContent();
		}

		private void OnDecideBorderColor(global::UnityEngine.Color color)
		{
			MasterTextColor masterColorFromColorCode = CustomProfileUtility.GetMasterColorFromColorCode(global::Sekai.ColorUtility.ToColorCode(color));
			borderColorView.color = color;
			shapeTarget.OutlineColorId = masterColorFromColorCode.id;
			DecideSelectContent();
		}

		private void DecideSelectContent()
		{
			parentDialog.Show();
			parentDialog.ResetOnClickCloseEvent();
		}

		void IEditParameterViewController.UpdateParameter(ProfileContentViewBase content)
		{
		}

		void IEditParameterViewController.Release()
		{
			if (shapeTarget != null)
			{
				GenerateShapeData generateShapeData = new GenerateShapeData(shapeTarget);
				if (!generateShapeData.Equals(shapeDataOnSetup))
				{
					editor.ExecuteControlCommand(new ShapeCommand(shapeTarget, shapeDataOnSetup, generateShapeData));
				}
			}
			else if (iconTarget != null)
			{
				GenerateIconShapeData generateIconShapeData = new GenerateIconShapeData(iconTarget);
				if (!generateIconShapeData.Equals(iconDataOnSetup))
				{
					IconShapeContentView content = iconTarget;
					editor.ExecuteControlCommand(new IconShapeCommand(content, iconDataOnSetup, generateIconShapeData));
				}
			}
			shapeAlphaSlider.onValueChanged.RemoveAllListeners();
			borderAlphaSlider.onValueChanged.RemoveAllListeners();
			borderSizeSlider.onValueChanged.RemoveAllListeners();
			shapeColorButton.onClick.RemoveAllListeners();
			borderColorButton.onClick.RemoveAllListeners();
			gameObject.SetActive(value: false);
		}
	}
}
