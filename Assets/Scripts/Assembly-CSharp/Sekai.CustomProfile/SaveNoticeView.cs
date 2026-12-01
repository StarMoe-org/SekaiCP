using CP;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class SaveNoticeView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage savePreviewImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.TweenBase showTweener;

		[global::UnityEngine.SerializeField]
		private global::Sekai.TweenBase hideTweener;

		public bool IsPlaying
		{
			get
			{
				if (showTweener.IsActive)
				{
					return true;
				}
				return hideTweener.IsActive;
			}
		}

		public void Play(ref global::UnityEngine.Texture2D previewTexture)
		{
			savePreviewImage.texture = previewTexture;
			gameObject.SetActive(value: true);
			global::Sekai.TweenBase tweenBase = showTweener;
			tweenBase.Play(tweenBase.Direction);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_REWARD_DIALOG_OPEN");
		}

		public void Stop()
		{
			int num = showTweener.DOKill(complete: true);
			hideTweener.DOKill(complete: true);
		}

		private void Awake()
		{
			gameObject.SetActive(value: false);
			showTweener.AddCallback((global::Sekai.TweenBase _tweenBane) =>
			{
				global::Sekai.TweenBase tweenBase = hideTweener;
				tweenBase.Play(tweenBase.Direction);
			});
			hideTweener.AddCallback((global::Sekai.TweenBase _tweenBase) =>
			{
				gameObject.SetActive(value: false);
				global::UnityEngine.Object.DestroyImmediate(savePreviewImage.texture);
				savePreviewImage.texture = null;
			});
		}

		private void OnDisable()
		{
			int num = showTweener.DOKill(complete: true);
			int num2 = hideTweener.DOKill(complete: true);
			if (gameObject.activeSelf)
			{
				gameObject.SetActive(value: false);
			}
		}
	}
}
