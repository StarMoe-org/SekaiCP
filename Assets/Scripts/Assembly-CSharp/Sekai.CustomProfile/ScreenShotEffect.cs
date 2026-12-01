using System;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class ScreenShotEffect : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject effectRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage screenShotTexture;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform startPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform endPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform outPosition;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage fill;

		private global::DG.Tweening.Sequence seq;

		public void Awake()
		{
			effectRoot.gameObject.SetActive(value: false);
			fill.gameObject.SetActive(value: false);
			fill.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f
			};
		}

		public void Play(global::UnityEngine.Texture tex, global::System.Action onComplete = null)
		{
			screenShotTexture.texture = tex;
			seq?.Kill(complete: true);
			fill.gameObject.SetActive(value: true);
			fill.transform.localScale = global::UnityEngine.Vector3.one;
			fill.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
			effectRoot.gameObject.SetActive(value: true);
			global::UnityEngine.Transform transform = effectRoot.transform;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			float x = global::UnityEngine.Vector3.one.x;
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = x * 0.75f,
				y = y * 0.75f,
				z = z * 0.75f
			};
			effectRoot.transform.position = startPosition.position;
			seq = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.TweenSettingsExtensions.Append(seq, fill.DOFade(0f, 0.5f));
			global::DG.Tweening.Sequence sequence2 = seq.AppendInterval(0.25f);
			global::DG.Tweening.Sequence sequence3 = global::DG.Tweening.TweenSettingsExtensions.Append(seq, effectRoot.transform.DOMoveX(endPosition.position.x, 0.25f).SetEase(global::DG.Tweening.Ease.OutCirc));
			global::DG.Tweening.Sequence sequence4 = global::DG.Tweening.TweenSettingsExtensions.Join(seq, effectRoot.transform.DOMoveY(endPosition.position.y, 0.25f).SetEase(global::DG.Tweening.Ease.OutCirc));
			global::DG.Tweening.Sequence sequence5 = global::DG.Tweening.TweenSettingsExtensions.Join(seq, effectRoot.transform.DOScale(0.2f, 0.22f).SetEase(global::DG.Tweening.Ease.OutCirc));
			global::DG.Tweening.Sequence sequence6 = seq.AppendInterval(0.2f);
			global::DG.Tweening.Sequence sequence7 = global::DG.Tweening.TweenSettingsExtensions.Append(seq, effectRoot.transform.DOMove(outPosition.position, 0.35f).SetEase(global::DG.Tweening.Ease.InBack));
			global::DG.Tweening.Sequence sequence8 = seq.OnComplete(() =>
			{
				onComplete?.Invoke();
			});
			seq.Play();
		}
	}
}
