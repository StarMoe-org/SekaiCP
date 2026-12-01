using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class ProfileSelectCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage profileImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject loadingObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject emptyRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject selectedObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _sortingObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _copySelectedObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _nonCopyableFilter;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _copyPreviewObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.TweenAlpha _copyPreviewEffect;

		public int CardId { get; private set; }

		public bool IsSelect => selectedObj.activeSelf;

		public global::UnityEngine.Texture Texture => profileImage.texture;

		public void SetSelect(bool isSelected, bool isSorting)
		{
			global::UnityEngine.GameObject gameObject = selectedObj;
			global::UnityEngine.GameObject sortingObj;
			bool active;
			if (isSorting)
			{
				gameObject.SetActive(value: false);
				sortingObj = _sortingObj;
				active = isSelected;
			}
			else
			{
				gameObject.SetActive(isSelected);
				sortingObj = _sortingObj;
				active = false;
			}
			sortingObj.SetActive(active);
		}

		public void Setup(int cardId, bool isEmpty, global::System.Action<int> clickEvent)
		{
			CardId = cardId;
			StopAllCoroutines();
			profileImage.gameObject.SetActive(value: false);
			emptyRoot.SetActive(isEmpty);
			button.RemoveAllAndAddListener(() =>
			{
				ProfileSelectCell profileSelectCell = this;
				clickEvent(profileSelectCell.CardId);
			});
			global::UnityEngine.Transform transform = base.transform;
			bool activeSelf = emptyRoot.activeSelf;
			global::UnityEngine.RectTransform rectTransform = ((transform is not null) ? (transform as global::UnityEngine.RectTransform) : null);
			global::UnityEngine.Vector2 pivot;
			if (activeSelf)
			{
				global::UnityEngine.Vector2 one = global::UnityEngine.Vector2.one;
				pivot = new global::UnityEngine.Vector2
				{
					x = one.x * 0.5f,
					y = one.y * 0.5f
				};
			}
			else
			{
				pivot = global::UnityEngine.Vector2.up;
			}
			rectTransform.pivot = pivot;
			SetNonCopy();
		}

		public void SetNonCopy()
		{
			button.interactable = true;
			SetSelect(isSelected: false, isSorting: false);
			_copySelectedObj.SetActive(value: false);
			_nonCopyableFilter.SetActive(value: false);
			profileImage.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
			_copyPreviewEffect.enabled = false;
			_copyPreviewObject.SetActive(value: false);
		}

		public void SetEmptyCopy(global::UnityEngine.Texture2D texture)
		{
			button.interactable = false;
			SetSelect(isSelected: false, isSorting: false);
			_copySelectedObj.SetActive(value: false);
			_nonCopyableFilter.SetActive(value: false);
			profileImage.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
			_copyPreviewEffect.enabled = true;
			_copyPreviewObject.SetActive(value: true);
			SetTexture(texture);
			loadingObject.SetActive(value: false);
		}

		public void SetCopy(bool isSelected)
		{
			button.interactable = false;
			SetSelect(isSelected, isSorting: false);
			_copySelectedObj.SetActive(isSelected);
			_nonCopyableFilter.SetActive(!isSelected);
			profileImage.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
			_copyPreviewEffect.enabled = false;
			_copyPreviewObject.SetActive(value: false);
		}

		private void SetCopySelect(bool isSelected)
		{
			_copySelectedObj.SetActive(isSelected);
		}

		private void SetNonCopyableFilter(bool isFilter)
		{
			_nonCopyableFilter.SetActive(isFilter);
		}

		public void ClearCache()
		{
			UnityEngine.Object.Destroy(profileImage.texture);
			profileImage.texture = null;
		}

		public void SetTexture(global::UnityEngine.Texture2D texture)
		{
			profileImage.texture = texture;
			profileImage.gameObject.SetActive(texture != null);
			emptyRoot.SetActive(texture == null);
		}

		public void SetActiveLoadIndicator(bool active)
		{
			loadingObject.SetActive(active);
		}
	}
}
