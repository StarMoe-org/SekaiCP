using Sekai.FSM;

namespace Sekai.CustomProfile
{
	public class NoInputState : global::Sekai.FSM.IState
	{
		private readonly EditContentState parent;

		public NoInputState(EditContentState parent)
		{
			this.parent = parent;
		}

		public void OnEnter()
		{
			EditContentState editContentState = parent;
			ScreenLayerCustomProfileCardEditor owner = editContentState.owner;
			editContentState.IgnoreOpenParameterEditControl = false;
			owner.FrameViewController.Refresh();
			parent.owner.EditButtonGroup.Refresh();
			parent.UpdateSelectStatus();
			parent.UpdateCachedFontSizeIfEditTargetIsText();
		}

		public void OnExit()
		{
		}

		public void OnUpdate()
		{
		}
	}
}
