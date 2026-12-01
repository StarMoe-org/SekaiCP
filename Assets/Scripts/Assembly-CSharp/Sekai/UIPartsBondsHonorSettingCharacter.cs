using System;
using System.Collections;
using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class UIPartsBondsHonorSettingCharacter : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform contentRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage leftBgImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage rightBgImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage leftCharaIconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage rightCharaIconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage patternImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage frameImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 mainLeftBgImageSize;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 subLeftBgImageSize;

		[global::UnityEngine.SerializeField]
		private float subSlotCharaScaleFactor = 0.77f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Mask[] subSlotMasks;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 mainSlotCharacterIconAnchoredPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 subSlotCharacterIconAnchoredPosition;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject currentObject;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton button;

		private global::System.Collections.IEnumerator loadHandle;

		public HonorViewType honorViewType { get; private set; }

		public int CharacterId1 { get; private set; }

		public int CharacterId2 { get; private set; }

		public bool IsSelected
		{
			get
			{
				return currentObject.activeSelf;
			}
			set
			{
				currentObject.SetActive(value);
			}
		}

		public global::System.Action<global::Sekai.UIPartsBondsHonorSettingCharacter> OnClick { get; set; }

		public void Setup(int characterId1, int characterId2, HonorViewType viewType, HonorSlot honorSlot)
		{
			CharacterId1 = characterId1;
			CharacterId2 = characterId2;
			gameObject.SetActive(value: false);
			honorViewType = viewType;
			SetSlot(honorSlot);
			SetScale(UIPartsHonorImage.Size.L);
			KillIfLoading();
			loadHandle = LoadAsync(characterId1, characterId2, viewType);
			global::UnityEngine.Coroutine coroutine = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(loadHandle);
			button.onClick.RemoveAllListeners();
			button.onClick.AddListener(OnClickCell);
			button.EnableLongPress = false;
			currentObject.SetActive(value: false);
		}

		private void OnClickCell()
		{
			OnClick?.Invoke(this);
		}

		public void KillIfLoading()
		{
			if (loadHandle != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StopCoroutine(loadHandle);
			}
			loadHandle = null;
		}

		public void SetSlot(HonorSlot slotType)
		{
			global::UnityEngine.Vector2 slotSize = HonorUtility.GetSlotSize(slotType);
			contentRect.sizeDelta = slotSize;
			leftBgImage.rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = slotSize.x * 0.5f + 3f,
				y = slotSize.y
			};
			if (slotType == HonorSlot.main)
			{
				patternImage.SpriteName = "degree_bgTexture_main";
				leftCharaIconImage.rectTransform.localScale = global::UnityEngine.Vector3.one;
				rightCharaIconImage.rectTransform.localScale = global::UnityEngine.Vector3.one;
				leftCharaIconImage.rectTransform.anchoredPosition = mainSlotCharacterIconAnchoredPosition;
				global::UnityEngine.RectTransform rectTransform = rightCharaIconImage.rectTransform;
				global::UnityEngine.Vector2 vector = mainSlotCharacterIconAnchoredPosition;
				global::UnityEngine.Vector2 down = global::UnityEngine.Vector2.down;
				float num = down.x * vector.x;
				float y = down.y * vector.y;
				float x = num;
				rectTransform.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				};
			}
			else
			{
				global::Sekai.UI.CustomImage customImage = patternImage;
				if ((uint)slotType >> 1 << 1 == 2)
				{
					customImage.SpriteName = "degree_bgTexture_sub";
					global::UnityEngine.RectTransform rectTransform2 = leftCharaIconImage.rectTransform;
					float num2 = subSlotCharaScaleFactor;
					float y2 = global::UnityEngine.Vector3.one.y;
					float z = global::UnityEngine.Vector3.one.z;
					float x2 = global::UnityEngine.Vector3.one.x;
					rectTransform2.localScale = new global::UnityEngine.Vector3
					{
						x = num2 * x2,
						y = num2 * y2,
						z = num2 * z
					};
					global::UnityEngine.RectTransform rectTransform3 = rightCharaIconImage.rectTransform;
					float num3 = subSlotCharaScaleFactor;
					float y3 = global::UnityEngine.Vector3.one.y;
					float z2 = global::UnityEngine.Vector3.one.z;
					float x3 = global::UnityEngine.Vector3.one.x;
					rectTransform3.localScale = new global::UnityEngine.Vector3
					{
						x = num3 * x3,
						y = num3 * y3,
						z = num3 * z2
					};
					leftCharaIconImage.rectTransform.anchoredPosition = subSlotCharacterIconAnchoredPosition;
					global::UnityEngine.RectTransform rectTransform = rightCharaIconImage.rectTransform;
					float x = subSlotCharacterIconAnchoredPosition.x;
					float y = subSlotCharacterIconAnchoredPosition.y;
					rectTransform.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = x,
						y = y
					};
				}
				else
				{
					customImage.SpriteName = string.Empty;
				}
			}
			global::UnityEngine.UI.Mask[] array = subSlotMasks;
			int num4 = 4;
			long num5 = 4L;
			while (true)
			{
				int num6 = array.Length;
				if (num4 + -4 >= num6)
				{
					break;
				}
				if ((uint)(num4 + -4) >= (uint)num6)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)(num5 + -4L)].enabled = slotType != HonorSlot.main;
				global::UnityEngine.UI.Mask[] array2 = subSlotMasks;
				if ((uint)(num4 + -4) >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[(nint)(num5 + -4L)].graphic.enabled = slotType != HonorSlot.main;
				array = subSlotMasks;
				num4++;
				num5++;
			}
			frameImage.SpriteName = HonorUtility.GetFrameSpriteName(HonorRarity.low, slotType);
		}

		public void SetScale(UIPartsHonorImage.Size sizeType)
		{
			global::UnityEngine.RectTransform rectTransform = contentRect;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			float scaleFactorValue = HonorUtility.GetScaleFactorValue(sizeType);
			rectTransform.localScale = new global::UnityEngine.Vector3
			{
				x = x * scaleFactorValue,
				y = y * scaleFactorValue,
				z = z * scaleFactorValue
			};
		}

		public void Release()
		{
			KillIfLoading();
			UnityEngine.Object.Destroy(gameObject);
		}

		private global::System.Collections.IEnumerator LoadAsync(int characterId1, int characterId2, HonorViewType viewType)
		{
			int num;
			int num2;
			if (viewType != HonorViewType.reverse && viewType != HonorViewType.reverse_unit_virtual_singer)
			{
				num = characterId1;
				num2 = characterId2;
			}
			else
			{
				num = characterId2;
				num2 = characterId1;
			}
			leftBgImage.color = CharacterUtility.GetCharacterUnitColor(num);
			rightBgImage.color = CharacterUtility.GetCharacterUnitColor(num2);
			if ((uint)(viewType + -1) <= 1u)
			{
				UnitType characterUnitType = CharacterUtility.GetCharacterUnitType(num);
				UnitType characterUnitType2 = CharacterUtility.GetCharacterUnitType(num2);
				num = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(num, (((characterUnitType >= UnitType.theme_park) ? characterUnitType : characterUnitType2) < UnitType.theme_park) ? characterUnitType : ((characterUnitType >= UnitType.theme_park) ? characterUnitType : characterUnitType2)).id;
				num2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(num2, (characterUnitType >= UnitType.theme_park) ? characterUnitType : characterUnitType2).id;
			}
			int loadCount = 1;
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(BondsUtility.GetCharacterIconAssetBundleName(num), (AssetBundleLoader _loader) =>
			{
				if (_loader != null)
				{
					AssetBundleResource assetBundleResource = _loader.AssetBundleResource;
					if (assetBundleResource == null)
					{
						loadCount += -1;
						return;
					}
					string[] allAssetNames = assetBundleResource.Bundle.GetAllAssetNames();
					UIPartsBondsHonorSettingCharacter uIPartsBondsHonorSettingCharacter = this;
					if (uIPartsBondsHonorSettingCharacter is null)
					{
						throw new global::System.NullReferenceException();
					}
					AssetBundleResource assetBundleResource2 = _loader.AssetBundleResource;
					if (assetBundleResource2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (allAssetNames.Length == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.AssetBundle bundle = assetBundleResource2.Bundle;
					if (bundle is null)
					{
						throw new global::System.NullReferenceException();
					}
					uIPartsBondsHonorSettingCharacter.leftCharaIconImage.texture = bundle.LoadAsset<global::UnityEngine.Texture>(allAssetNames[0]);
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(_loader);
				}
				loadCount += -1;
			});
			loadCount++;
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(BondsUtility.GetCharacterIconAssetBundleName(num2), (AssetBundleLoader _loader) =>
			{
				if (_loader != null)
				{
					AssetBundleResource assetBundleResource = _loader.AssetBundleResource;
					if (assetBundleResource == null)
					{
						loadCount += -1;
						return;
					}
					string[] allAssetNames = assetBundleResource.Bundle.GetAllAssetNames();
					UIPartsBondsHonorSettingCharacter uIPartsBondsHonorSettingCharacter = this;
					if (uIPartsBondsHonorSettingCharacter is null)
					{
						throw new global::System.NullReferenceException();
					}
					AssetBundleResource assetBundleResource2 = _loader.AssetBundleResource;
					if (assetBundleResource2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (allAssetNames.Length == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.AssetBundle bundle = assetBundleResource2.Bundle;
					if (bundle is null)
					{
						throw new global::System.NullReferenceException();
					}
					uIPartsBondsHonorSettingCharacter.rightCharaIconImage.texture = bundle.LoadAsset<global::UnityEngine.Texture>(allAssetNames[0]);
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(_loader);
				}
				loadCount += -1;
			});
			while (loadCount > 0)
			{
				yield return null;
			}
			gameObject.SetActive(value: true);
			loadHandle = null;
		}

		public UIPartsBondsHonorSettingCharacter()
		{
			mainLeftBgImageSize.x = 202f;
			mainLeftBgImageSize.y = 80f;
			subLeftBgImageSize.x = 101f;
			subLeftBgImageSize.y = 80f;
			mainSlotCharacterIconAnchoredPosition.x = 0f;
			mainSlotCharacterIconAnchoredPosition.y = -12f;
			subSlotCharacterIconAnchoredPosition.x = 5f;
			subSlotCharacterIconAnchoredPosition.y = 0f;
		}
	}
}
