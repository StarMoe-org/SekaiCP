using System;
using System.Threading;
using Beebyte.Obfuscator;
using Coffee.UIExtensions;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public abstract class PracticeResultEffectBase : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator animator;

		[global::UnityEngine.SerializeField]
		private global::Coffee.UIExtensions.UIParticle uiParticle;

		public global::System.Action OnEffect;

		public global::System.Action OnCompleted;

		protected global::System.Threading.CancellationTokenSource cancellationTokenSource;

		protected abstract string PlayStateName { get; }

		public virtual void Setup(global::System.Action onEffect, global::System.Action onCompleted)
		{
			SetActiveParticle(active: false);
			OnEffect = onEffect;
			OnCompleted = onCompleted;
		}

		public virtual async global::Cysharp.Threading.Tasks.UniTask Play()
		{
			await PlayAnimator();
			OnCompleted?.Invoke();
		}

		protected async global::Cysharp.Threading.Tasks.UniTask PlayAnimator()
		{
			try
			{
				animator.Play(PlayStateName, 0, 0f);
				cancellationTokenSource?.Cancel();
				cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationTokenSource.Token);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					animator.Play(PlayStateName, 0, 1f);
					return;
				}
				throw ex;
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		protected virtual void OnEffectEvent()
		{
			SetActiveParticle(active: true);
			uiParticle.Play();
			OnEffect?.Invoke();
		}

		public virtual void Skip()
		{
			cancellationTokenSource?.Cancel();
		}

		private void OnDestroy()
		{
			cancellationTokenSource?.Dispose();
		}

		private void SetActiveParticle(bool active)
		{
			foreach (global::UnityEngine.ParticleSystem particle in uiParticle.particles)
			{
				particle.gameObject.SetActive(active);
			}
		}
	}
}
