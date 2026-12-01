using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class ScreenLayerCustomProfileSelectBase : global::Sekai.ScreenLayer, IProfileContentSelectable
	{
		public class BootArg : global::Sekai.ScreenLayer.BootArgBase
		{
			public global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.ResourceType, global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource>> UserResourcesTable { get; }

			public int ProfileId { get; }

			public int CardId { get; }

			public global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> Contents { get; }

			public bool ResetScroll { get; }

			public BootArg(global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.ResourceType, global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource>> userResourcesTable, int profileId, int cardId, global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> contents, bool resetScroll)
			{
				UserResourcesTable = ((userResourcesTable == null) ? new global::System.Collections.Generic.Dictionary<global::Sekai.CustomProfile.ResourceType, global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileResource>>() : userResourcesTable);
				Contents = contents;
				ProfileId = profileId;
				CardId = cardId;
				ResetScroll = resetScroll;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform listViewRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton bgCoverButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform closePosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform openPosition;

		private global::DG.Tweening.Tweener tween;

		public global::System.Action<global::Sekai.CustomProfile.SelectContentInfo> OnSelected { get; set; }

		private void OnCompleteOpenTween()
		{
			tween = null;
		}

		private void OnCompleteCloseTween()
		{
			tween = null;
			global::Sekai.ScreenManager.Instance.RemoveScreen(screenData.ScreenType);
		}

		protected void OpenWindow()
		{
			listViewRoot.transform.position = closePosition.position;
			global::DG.Tweening.Tweener tweener = tween;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill(complete: true);
			}
			tween = global::DG.Tweening.ShortcutExtensions.DOMove(listViewRoot, openPosition.position, 0.15f).SetEase(global::DG.Tweening.Ease.OutBack).OnComplete(OnCompleteOpenTween);
			bgCoverButton.gameObject.SetActive(value: true);
		}

		protected void CloseWindow()
		{
			listViewRoot.transform.position = openPosition.position;
			global::DG.Tweening.Tweener tweener = tween;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill(complete: true);
			}
			tween = global::DG.Tweening.ShortcutExtensions.DOMove(listViewRoot, closePosition.position, 0.15f).SetEase(global::DG.Tweening.Ease.OutBack).OnComplete(OnCompleteCloseTween);
			bgCoverButton.gameObject.SetActive(value: false);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Close()
		{
			CloseWindow();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickBG()
		{
			global::CP.SystemUtility.SafeCallback(OnSelected, default);
		}
	}
}
