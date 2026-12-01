using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.StoryFavorite;
using UnityEngine;

namespace Sekai
{
	public class StoryFavoriteCommentListDialog : Common1ButtonDialog
	{
		public sealed class ViewData
		{
			public global::System.Collections.Generic.IReadOnlyList<global::Sekai.StoryFavorite.StoryFavoriteCommentModel> CommentModels { get; set; }
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.StoryFavorite.StoryFavoriteCommentListDialogCell listCellPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform listCellParent;

		public static StoryFavoriteCommentListDialog Create()
		{
			return ScreenManager.Instance.Show1ButtonDialog<StoryFavoriteCommentListDialog>(DialogType.StoryFavoriteCommentListDialog, "WORD_FAVORITE_COMMENT", null, "WORD_CLOSE", null);
		}

		public void Setup(ViewData viewData)
		{
			listCellPrefab.Hide();
			global::Sekai.StoryFavorite.StoryFavoriteCommentListDialogCellViewModel[] array = (from x in viewData.CommentModels.Select((global::Sekai.StoryFavorite.StoryFavoriteCommentModel x) =>
				{
					global::Sekai.StoryFavorite.StoryFavoriteCommentListDialogCellViewModel storyFavoriteCommentListDialogCellViewModel = new global::Sekai.StoryFavorite.StoryFavoriteCommentListDialogCellViewModel
					{
						UserName = x.UserName,
						UserId = x.UserId
					};
					StoryType storyType = x.StoryType;
					int storyId = x.StoryId;
					storyFavoriteCommentListDialogCellViewModel.StoryType = storyType;
					storyFavoriteCommentListDialogCellViewModel.StoryId = storyId;
					storyFavoriteCommentListDialogCellViewModel.Comment = x.Comment;
					storyFavoriteCommentListDialogCellViewModel.IsOpen = false;
					storyFavoriteCommentListDialogCellViewModel.IsSpoiler = x.IsSpoiler;
					return storyFavoriteCommentListDialogCellViewModel;
				})
				where !x.IsBlocked()
				select x).ToArray();
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				global::Sekai.StoryFavorite.StoryFavoriteCommentListDialogCellViewModel viewModel = array[(nint)num];
				global::Sekai.StoryFavorite.StoryFavoriteCommentListDialogCell cellView = global::CP.GameObjectUtility.Instantiate<global::Sekai.StoryFavorite.StoryFavoriteCommentListDialogCell>(listCellPrefab.gameObject, listCellParent);
				global::System.Action action2 = default;
				global::System.Action action4 = default;
				cellView.OnChangeToggleButton = (bool isOpen) =>
				{
					cellView.SetActiveCommunityReportButton(isOpen);
					global::Sekai.StoryFavorite.StoryFavoriteCommentListDialogCellViewModel storyFavoriteCommentListDialogCellViewModel = viewModel;
					cellView.SetCommunityReportButtonText(storyFavoriteCommentListDialogCellViewModel.GetCommunityReportButtonText());
					global::Sekai.StoryFavorite.StoryFavoriteCommentListDialogCellViewModel storyFavoriteCommentListDialogCellViewModel2 = viewModel;
					cellView.SetEnableCommunityReportButton(storyFavoriteCommentListDialogCellViewModel2.CanReportUserCell());
					global::System.Action action = action2;
					global::Sekai.StoryFavorite.StoryFavoriteCommentListDialogCell storyFavoriteCommentListDialogCell = cellView;
					if (action == null)
					{
						action = (action2 = () =>
						{
							global::System.Action action3 = action4;
							StoryFavoriteCommentListDialog storyFavoriteCommentListDialog = this;
							global::Sekai.StoryFavorite.StoryFavoriteCommentListDialogCellViewModel viewModel2 = viewModel;
							if (action3 == null)
							{
								action3 = (action4 = () =>
								{
									cellView.SetCommunityReportButtonText("WORD_ALREADY_COMMUNITY_REPORT");
									cellView.SetEnableCommunityReportButton(enable: false);
								});
							}
							storyFavoriteCommentListDialog.OnCommunityReportButton(viewModel2, action3);
						});
					}
					storyFavoriteCommentListDialogCell.SetOnClickCommunityReportButton(action);
					cellView.SetActiveCautionExistsSpoilerText(!isOpen && viewModel.IsSpoiler);
					global::Sekai.StoryFavorite.StoryFavoriteCommentListDialogCellViewModel storyFavoriteCommentListDialogCellViewModel3 = viewModel;
					if (storyFavoriteCommentListDialogCellViewModel3 == null)
					{
						throw new global::System.NullReferenceException();
					}
					string text = storyFavoriteCommentListDialogCellViewModel3.GetCommentByHorizontalWrapMode((global::UnityEngine.HorizontalWrapMode)(((!isOpen) ? 1 : 0) & 1));
					global::Sekai.StoryFavorite.StoryFavoriteCommentListDialogCell storyFavoriteCommentListDialogCell2 = cellView;
					if (!isOpen)
					{
						text = (viewModel.IsSpoiler ? null : text);
					}
					storyFavoriteCommentListDialogCell2.SetBodyText(text);
					global::Sekai.StoryFavorite.StoryFavoriteCommentListDialogCellViewModel storyFavoriteCommentListDialogCellViewModel4 = viewModel;
					cellView.SetUserNameText(isOpen ? storyFavoriteCommentListDialogCellViewModel4.UserName : (storyFavoriteCommentListDialogCellViewModel4.IsSpoiler ? null : storyFavoriteCommentListDialogCellViewModel4.UserName));
					cellView.SetBodyTextHorizontalOverflow((global::UnityEngine.HorizontalWrapMode)(((!isOpen) ? 1 : 0) & 1));
				};
				cellView.Setup(viewModel);
				cellView.Show();
				if (num + 1L >= array.Length)
				{
					break;
				}
				num++;
			}
		}

		private void OnCommunityReportButton(global::Sekai.StoryFavorite.StoryFavoriteCommentListDialogCellViewModel viewModel, global::System.Action onReported)
		{
			CommunityReportDialog dialog = CommunityReportUtility.ShowCommunityReportDialog();
			global::System.Action onClose = null;
			onClose = () =>
			{
				CommunityReportUtility.ShowCommunityReportCompleteDialog();
				if (dialog != null)
				{
					dialog.OnClose -= onClose;
				}
			};
			dialog.OnClick = async (CommunityReportUtility.CommunityReportCategory isProfile, global::System.Collections.Generic.List<global::Sekai.CommunityReportUtility.CommunityReportType> selectCommunityReportTypeList) =>
			{
				global::Sekai.StoryFavorite.StoryFavoriteService storyFavoriteService = new global::Sekai.StoryFavorite.StoryFavoriteService();
				global::Sekai.StoryFavorite.StoryFavoriteCommentListDialogCellViewModel storyFavoriteCommentListDialogCellViewModel = viewModel;
				await storyFavoriteService.PostStoryFavoriteCommunityReportAsync(storyFavoriteCommentListDialogCellViewModel.UserId, $"{storyFavoriteCommentListDialogCellViewModel.StoryType}", viewModel.StoryId, selectCommunityReportTypeList.ToArray());
				onReported?.Invoke();
			};
			dialog.OnClose += onClose;
		}
	}
}
