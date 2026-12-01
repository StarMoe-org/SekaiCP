using System;
using CP;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.StoryFavorite
{
	public class StoryFavoriteListCell : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject cellEmptyObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader bannerLoader;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject commentObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject settingObject;

		[global::UnityEngine.SerializeField]
		internal global::UnityEngine.GameObject selectObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject addIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject emptyTextObject;

		private global::DG.Tweening.Sequence emphasizedSequence;

		private global::DG.Tweening.Sequence normalizeSequence;

		private string cachedBundleName;

		private const string eventStoryFileName = "banner_event_story";

		private const string unitStoryFileName = "banner_unit_story";

		private global::Sekai.AssetManager.BundleElement cachedBundleElement;

		public StoryFavoriteSelectListView.ViewData Data { get; private set; }

		public bool EnableButton
		{
			get
			{
				return button.interactable;
			}
			set
			{
				button.interactable = value;
			}
		}

		public void SetOnClickAction(global::System.Action<global::Sekai.StoryFavorite.StoryFavoriteListCell> action)
		{
			button.interactable = action != null;
			button.RemoveAllAndAddListener(() =>
			{
				action?.Invoke(this);
			});
		}

		public void Setup(StoryFavoriteSelectListView.ViewData viewData, bool isSelect = false)
		{
			button.interactable = false;
			Data = viewData;
			StoryFavoriteSelectListView.ViewData viewData2 = Data;
			if (viewData2 != null)
			{
				global::Sekai.MasterUnitStoryEpisodeGroup unitStoryEpisodeGroupMaster = viewData2.UnitStoryEpisodeGroupMaster;
				global::Sekai.MasterEventStory eventStoryMaster;
				if (unitStoryEpisodeGroupMaster != null)
				{
					eventStoryMaster = viewData2.EventStoryMaster;
					if (eventStoryMaster == null)
					{
						SetBannerLoader(global::Sekai.AssetBundleNames.GetUnitStoryScreenImageName(unitStoryEpisodeGroupMaster.assetbundleName), "banner_unit_story");
						goto IL_018d;
					}
				}
				else
				{
					eventStoryMaster = viewData2.EventStoryMaster;
					if (eventStoryMaster == null)
					{
						goto IL_0130;
					}
				}
				SetBannerLoader(global::Sekai.AssetBundleNames.GetEventStoryScreenImageName(eventStoryMaster.assetbundleName), "banner_event_story");
				goto IL_018d;
			}
			IL_0130:
			cellEmptyObject.SetActive(value: true);
			bannerLoader.ClearTexture();
			bannerLoader.gameObject.SetActive(value: false);
			cachedBundleName = null;
			IL_018d:
			selectObject.SetActive(isSelect);
			StoryFavoriteSelectListView.ViewData viewData3 = Data;
			bool active = viewData3 != null && viewData3.HasComment;
			commentObject.SetActive(active);
			StoryFavoriteSelectListView.ViewData viewData4 = Data;
			bool active2 = viewData4 != null && viewData4.IsSetting;
			settingObject.SetActive(active2);
			emptyTextObject.SetActive(value: false);
			addIcon.SetActive(value: false);
		}

		private void SetBannerLoader(string bundleName, string fileName)
		{
			cellEmptyObject.SetActive(value: true);
			bannerLoader.gameObject.SetActive(value: true);
			if (cachedBundleName == bundleName)
			{
				OnLoadSuccess(null);
				return;
			}
			cachedBundleName = bundleName;
			bannerLoader.ClearTexture();
			bannerLoader.Load(bundleName, fileName, OnLoadSuccess);
		}

		private void OnLoadSuccess(global::Sekai.AssetManager.BundleElement bundleElement)
		{
			if (global::CP.GameObjectUtility.IsNull(cellEmptyObject) || global::CP.GameObjectUtility.IsNull(bannerLoader))
			{
				return;
			}
			string text = cachedBundleName;
			global::UnityEngine.GameObject gameObject;
			bool active;
			if (text != null)
			{
				if (bundleElement != null)
				{
					if (!(bundleElement.BundleName != text))
					{
						cachedBundleElement = bundleElement;
					}
					else
					{
						bannerLoader.ClearTexture();
						global::Sekai.AssetManager.BundleElement bundleElement2 = cachedBundleElement;
						if (bundleElement2 != null && bundleElement2.BundleName == cachedBundleName && cachedBundleElement.LoadStatus == global::Sekai.AssetManager.BundleElementLoadStatus.Success)
						{
							global::UnityEngine.UI.RawImage rawImage = bannerLoader.RawImage;
							UnityEngine.Object loadedResource = cachedBundleElement.LoadedResource;
							rawImage.texture = ((loadedResource is null) ? null : (loadedResource as global::UnityEngine.Texture2D));
						}
					}
				}
				else
				{
					cachedBundleElement = bundleElement;
				}
				cellEmptyObject.SetActive(value: false);
				gameObject = bannerLoader.gameObject;
				active = true;
			}
			else
			{
				cellEmptyObject.SetActive(value: true);
				gameObject = bannerLoader.gameObject;
				active = false;
			}
			gameObject.SetActive(active);
		}

		public void HideOptions()
		{
			commentObject.SetActive(value: false);
			settingObject.SetActive(value: false);
		}

		private void SetComment(bool flag)
		{
			commentObject.SetActive(flag);
		}

		private void SetSetting(bool flag)
		{
			settingObject.SetActive(flag);
		}

		public void SetSelect(bool flag)
		{
			selectObject.SetActive(flag);
		}

		public void SetActiveEmptyText(bool flag)
		{
			emptyTextObject.SetActive(flag);
		}

		public void SetAddIcon(bool flag)
		{
			addIcon.SetActive(flag);
		}
	}
}
