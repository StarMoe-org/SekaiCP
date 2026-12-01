using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Beebyte.Obfuscator;
using CP;
using TMPro;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class TextContentView : ProfileContentViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::TMPro.TextMeshProUGUI textMesh;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		private global::System.Collections.Generic.Dictionary<int, global::TMPro.TextMeshProUGUI> textMeshes;

		private bool initialized;

		internal GenerateTextData cachedData;

		public override float Alpha
		{
			get
			{
				return canvasGroup.alpha;
			}
			set
			{
				canvasGroup.alpha = value;
			}
		}

		public override bool Editable
		{
			get
			{
				return canvasGroup.blocksRaycasts;
			}
			set
			{
				canvasGroup.blocksRaycasts = value;
			}
		}

		public override ContentType Type => ContentType.Text;

		public override bool Duplicatable => true;

		internal global::TMPro.TextMeshProUGUI ActivateTextMesh
		{
			get
			{
				global::System.Collections.Generic.Dictionary<int, global::TMPro.TextMeshProUGUI>.Enumerator enumerator = textMeshes.GetEnumerator();
				while (true)
				{
					bool activeSelf;
					try
					{
						if (enumerator.MoveNext())
						{
							activeSelf = enumerator.Current.Value.gameObject.activeSelf;
							goto IL_00a2;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00a2:
					if (!activeSelf)
					{
						continue;
					}
					((global::System.Collections.Generic.Dictionary<int, global::TMPro.TextMeshProUGUI>.Enumerator)enumerator).Dispose();
					return enumerator.Current.Value;
				}
				return textMesh;
			}
		}

		public string Value
		{
			get
			{
				return ActivateTextMesh.text;
			}
			set
			{
				ActivateTextMesh.text = value;
			}
		}

		public global::TMPro.TextAlignmentOptions Align
		{
			get
			{
				return ActivateTextMesh.alignment;
			}
			set
			{
				ActivateTextMesh.alignment = value;
			}
		}

		public int FontId
		{
			get
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterFont> customProfileFont = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileFont;
				global::System.Collections.Generic.Dictionary<int, global::TMPro.TextMeshProUGUI>.Enumerator enumerator = textMeshes.GetEnumerator();
				while (true)
				{
					bool flag;
					try
					{
						if (enumerator.MoveNext())
						{
							flag = customProfileFont[enumerator.Current.Key].fontName == ActivateTextMesh.font.name;
							goto IL_00f1;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00f1:
					if (!flag)
					{
						continue;
					}
					((global::System.Collections.Generic.Dictionary<int, global::TMPro.TextMeshProUGUI>.Enumerator)enumerator).Dispose();
					return enumerator.Current.Key;
				}
				global::CP.LogUtility.LogError("FontId: No matching font found for " + ActivateTextMesh.font.name + ". Returning first available font ID.");
				return customProfileFont.FirstOrDefault().Key;
			}
		}

		public global::System.Action<float> OnFontSizeValueChanged { get; set; }

		public float FontSize
		{
			get
			{
				return ActivateTextMesh.fontSize;
			}
			set
			{
				ActivateTextMesh.fontSize = value;
				global::CP.SystemUtility.SafeCallback(OnFontSizeValueChanged, value);
			}
		}

		public float OutlineSize
		{
			get
			{
				return cachedData.outlineSize;
			}
			set
			{
				SetOutlineDilate(ActivateTextMesh, value);
			}
		}

		public int OutlineColorId
		{
			get
			{
				return cachedData?.outlineColorId ?? 1;
			}
			set
			{
				SetOutlineColorBy(ActivateTextMesh, value);
			}
		}

		public int FontColorId
		{
			get
			{
				return cachedData?.fontColorId ?? 1;
			}
			set
			{
				ActivateTextMesh.color = global::Sekai.ColorUtility.Create(CustomProfileUtility.GetMasterColorFromColorId(value).colorCode);
			}
		}

		public float LineSpacing
		{
			get
			{
				float lineSpacing = ActivateTextMesh.lineSpacing;
				float scale = ActivateTextMesh.font.faceInfo.scale;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
				return lineSpacing / (scale * CustomProfileUtility.TextLineSpacingFactor);
			}
			set
			{
				ActivateTextMesh.lineSpacing = value;
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(GenerateTextData data)
		{
			if (!initialized)
			{
				Awake();
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterFont> customProfileFont = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileFont;
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::TMPro.TextMeshProUGUI> textMesh in textMeshes)
			{
				global::TMPro.TextMeshProUGUI mesh = textMesh.Value;
				UpdateTextMesh(ref mesh, data);
			}
			MasterFont masterFont = customProfileFont[ResolveValidFontId(data.fontId)];
			global::System.Collections.Generic.Dictionary<int, global::TMPro.TextMeshProUGUI> dictionary = textMeshes;
			string fontName = masterFont.fontName;
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::TMPro.TextMeshProUGUI> item in dictionary)
			{
				item.Value.gameObject.SetActive(value: false);
				bool flag = item.Value.font.name == fontName;
				if (flag != item.Value.gameObject.activeSelf)
				{
					item.Value.gameObject.SetActive(flag);
					int align = data.align;
					item.Value.alignment = (global::TMPro.TextAlignmentOptions)align;
				}
			}
			LateUpdate();
		}

		private void UpdateTextMesh(ref global::TMPro.TextMeshProUGUI mesh, GenerateTextData data)
		{
			mesh.fontSize = data.fontSize;
			mesh.color = global::Sekai.ColorUtility.Create(CustomProfileUtility.GetMasterColorFromColorId(data.fontColorId).colorCode);
			mesh.alignment = (global::TMPro.TextAlignmentOptions)data.align;
			global::TMPro.TextMeshProUGUI textMeshProUGUI = mesh;
			global::TMPro.TMP_FontAsset font = textMeshProUGUI.font;
			textMeshProUGUI.lineSpacing = data.lineSpacing * (font.faceInfo.scale * CustomProfileUtility.TextLineSpacingFactor);
			SetOutlineColorBy(mesh, data.outlineColorId);
			SetOutlineDilate(mesh, data.outlineSize);
			mesh.text = data.text;
			name = data.text.Replace("\r", " ").Replace("\n", " ");
			cachedData = data;
		}

		private void SetOutlineColorBy(global::TMPro.TextMeshProUGUI tmp, int colorId)
		{
			tmp.fontMaterial.SetColor(global::TMPro.ShaderUtilities.ID_UnderlayColor, global::Sekai.ColorUtility.Create(CustomProfileUtility.GetMasterColorFromColorId(colorId).colorCode));
		}

		private void SetOutlineDilate(global::TMPro.TextMeshProUGUI tmp, float size)
		{
			global::UnityEngine.Material fontMaterial = tmp.fontMaterial;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::TMPro.ShaderUtilities).TypeHandle);
			if (fontMaterial is null)
			{
				throw new global::System.NullReferenceException();
			}
			fontMaterial.SetFloat(global::TMPro.ShaderUtilities.ID_UnderlayDilate, size);
		}

		private int ResolveValidFontId(int fontId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterFont> customProfileFont = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileFont;
			if (customProfileFont.ContainsKey(fontId))
			{
				return fontId;
			}
			if (customProfileFont.Keys.Count >= 1)
			{
				global::CP.LogUtility.LogError($"ResolveValidFontId: Invalid fontId {fontId}, fallback to {customProfileFont.Keys.First()}");
				return customProfileFont.Keys.First();
			}
			global::CP.LogUtility.LogError($"ResolveValidFontId: Invalid fontId {fontId} and no valid font in master data.");
			return fontId;
		}

		private void Awake()
		{
			if (initialized)
			{
				return;
			}
			textMeshes = new global::System.Collections.Generic.Dictionary<int, global::TMPro.TextMeshProUGUI>();
			global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterFont> customProfileFont = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileFont;
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.CustomProfile.MasterFont> item in customProfileFont)
			{
				global::TMPro.TextMeshProUGUI textMeshProUGUI = textMesh;
				global::System.Collections.Generic.Dictionary<int, global::TMPro.TextMeshProUGUI> dictionary = textMeshes;
				global::TMPro.TextMeshProUGUI value = UnityEngine.Object.Instantiate(textMeshProUGUI, textMeshProUGUI.transform.parent);
				dictionary[item.Key] = value;
				textMeshes[item.Key].gameObject.name = customProfileFont[item.Key].name;
				textMeshes[item.Key].font = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::TMPro.TMP_FontAsset>("custom_profile/font", customProfileFont[item.Key].fontName);
				global::UnityEngine.Material fontMaterial = textMeshes[item.Key].fontMaterial;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::TMPro.ShaderUtilities).TypeHandle);
				if (fontMaterial is null)
				{
					throw new global::System.NullReferenceException();
				}
				fontMaterial.EnableKeyword(global::TMPro.ShaderUtilities.Keyword_Underlay);
				textMeshes[item.Key].gameObject.SetActive(value: false);
			}
			textMesh.gameObject.SetActive(value: false);
			initialized = true;
		}

		private void LateUpdate()
		{
			if (!(ActivateTextMesh == null) && !(ActivateTextMesh.mesh == null))
			{
				float preferredWidth = ActivateTextMesh.preferredWidth;
				float preferredHeight = ActivateTextMesh.preferredHeight;
				float x = global::UnityEngine.Vector2.one.x;
				float y = global::UnityEngine.Vector2.one.y;
				global::UnityEngine.RectTransform rectTransform = RectTransform;
				ActivateTextMesh.rectTransform.sizeDelta = new global::UnityEngine.Vector2
				{
					x = preferredWidth + x * 64f,
					y = preferredHeight + y * 64f
				};
				rectTransform.sizeDelta = new global::UnityEngine.Vector2
				{
					x = preferredWidth + x * 64f,
					y = preferredHeight + y * 64f
				};
			}
		}
	}
}
