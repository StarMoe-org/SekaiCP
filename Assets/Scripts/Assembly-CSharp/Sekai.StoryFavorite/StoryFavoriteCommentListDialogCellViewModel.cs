using System;
using System.Linq;
using CP;
using CP.Extensions;
using UnityEngine;

namespace Sekai.StoryFavorite
{
	public sealed class StoryFavoriteCommentListDialogCellViewModel
	{
		public long UserId { get; set; }

		public string UserName { get; set; }

		public global::Sekai.StoryType StoryType { get; set; }

		public int StoryId { get; set; }

		public string Comment { get; set; }

		public bool IsOpen { get; set; }

		public bool IsSpoiler { get; set; }

		public string GetCommentByHorizontalWrapMode(global::UnityEngine.HorizontalWrapMode horizontalWrapMode)
		{
			return horizontalWrapMode switch
			{
				global::UnityEngine.HorizontalWrapMode.Wrap => Comment, 
				global::UnityEngine.HorizontalWrapMode.Overflow => Comment.RemoveNewlineCharacter(), 
				_ => throw new global::System.ArgumentOutOfRangeException("horizontalWrapMode", horizontalWrapMode, null), 
			};
		}

		public bool IsBlocked()
		{
			return (from x in global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserBlockList
				where x.BlockStatus == global::Sekai.BlockStatus.standard_block
				select x.opponentUserId).Contains(UserId);
		}

		public bool CanReportUserCell()
		{
			return global::Sekai.CommunityReportUtility.CanReportUserId(UserId);
		}

		public string GetCommunityReportButtonText()
		{
			return (!CanReportUserCell()) ? "WORD_ALREADY_COMMUNITY_REPORT" : "MSG_TAP_TO_COMMUNITY_REPORT";
		}
	}
}
