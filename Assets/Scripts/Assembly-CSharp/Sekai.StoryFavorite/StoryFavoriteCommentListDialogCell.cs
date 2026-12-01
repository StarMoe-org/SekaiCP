using System;
using Sekai.Extensions;
using Sekai.UI;
using Sekai.UI.Dialog;
using UnityEngine;

namespace Sekai.StoryFavorite
{
	public sealed class StoryFavoriteCommentListDialogCell : global::Sekai.UI.Dialog.CommentListDialogCellBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh cautionExistsSpoilerText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton communityReportButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh communityReportButtonText;

		public void Setup(StoryFavoriteCommentListDialogCellViewModel viewModel)
		{
			bool? flag = null;
			SetupToggle(false);
			OnChangeToggleButton?.Invoke(obj: false);
		}

		public void SetActiveCautionExistsSpoilerText(bool active)
		{
			cautionExistsSpoilerText.gameObject.SetActive(active);
		}

		public void SetActiveCommunityReportButton(bool active)
		{
			communityReportButton.gameObject.SetActive(active);
		}

		public void SetOnClickCommunityReportButton(global::System.Action action)
		{
			communityReportButton.RemoveAllAndAddListener(action);
		}

		public void SetCommunityReportButtonText(string text)
		{
			communityReportButtonText.SetWordingText(text);
		}

		public void SetEnableCommunityReportButton(bool enable)
		{
			communityReportButton.enabled = enable;
		}
	}
}
