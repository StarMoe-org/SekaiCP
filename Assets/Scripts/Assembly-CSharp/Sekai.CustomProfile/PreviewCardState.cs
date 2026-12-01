using Cysharp.Threading.Tasks;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class PreviewCardState : global::Sekai.FSM.IState
	{
		private readonly ScreenLayerCustomProfileCardEditor owner;

		private ProfileCardView cloneCardView;

		public PreviewCardState(ScreenLayerCustomProfileCardEditor owner)
		{
			this.owner = owner;
		}

		public async void OnEnter()
		{
			ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor = owner;
			cloneCardView = screenLayerCustomProfileCardEditor.DuplicateProfileCardView(screenLayerCustomProfileCardEditor.PreviewScreen.ContentRoot);
			cloneCardView.RectTransform.anchoredPosition = owner.PreviewScreen.CardPosition;
			cloneCardView.RectTransform.localScale = global::UnityEngine.Vector3.one;
			cloneCardView.RebuildContentData();
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			ProfileCardView profileCardView = cloneCardView;
			for (int num = 0; num < profileCardView.ContentCount; num++)
			{
				ProfileContentViewBase contentOf = cloneCardView.GetContentOf(num);
				if (contentOf.IsValid)
				{
					contentOf.gameObject.SetActive(value: false);
					contentOf.gameObject.SetActive(value: true);
				}
				profileCardView = cloneCardView;
			}
			owner.PreviewScreen.Show();
			owner.PushBackButtonCallback((bool _isWaitExitAnimation) =>
			{
				owner.ChangeStateTo(CardEditorStateType.Top);
			});
		}

		public void OnExit()
		{
			owner.PreviewScreen.Hide();
			global::UnityEngine.Object.Destroy(cloneCardView.gameObject);
			cloneCardView = null;
		}

		public void OnUpdate()
		{
		}
	}
}
