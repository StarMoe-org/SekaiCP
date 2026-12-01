using System;
using Sekai.Honor;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Dialog
{
	public class ConfirmCustomRoomMusicScoreCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _playerIndexImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCardThumbnail _cardThumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _playerNameText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform[] _honorParents;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _prepareText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _waitingText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _officialRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _customRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _musicScoreNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _authorNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsMusicDifficultyPlayLevel _musicDifficultyPlayLevel;

		private global::Sekai.IUIPartsHonor[] _honorImages;

		public void Setup(ConfirmCustomRoomMusicScoreCellViewData viewData)
		{
			SetupPlayerInfo(viewData);
			SetupScoreInfo(viewData);
		}

		internal void SetupPlayerInfo(ConfirmCustomRoomMusicScoreCellViewData viewData)
		{
			_playerIndexImage.color = global::Sekai.ColorUtility.GetMultiLivePlayerColor(viewData.PlayerIndex);
			_playerNameText.text = viewData.PlayerName;
			global::Sekai.CardThumbnailViewDataBase leaderCardInfo = viewData.LeaderCardInfo;
			if (leaderCardInfo != null)
			{
				_cardThumbnail.Setup(leaderCardInfo, null);
			}
			if (_honorImages == null)
			{
				_honorImages = new global::Sekai.IUIPartsHonor[_honorParents.Length];
			}
			RemoveBeforeHonorImages();
			SetupHonors(viewData.HonorInfos);
		}

		public void SetupScoreInfo(ConfirmCustomRoomMusicScoreCellViewData viewData)
		{
			_prepareText.gameObject.SetActive(!viewData.IsReady);
			_waitingText.gameObject.SetActive(value: false);
			if (viewData.IsReady)
			{
				_musicDifficultyPlayLevel.Setup(viewData.Difficulty, viewData.PlayLevel);
				if (!viewData.IsOfficial)
				{
					_musicScoreNameText.SetText(viewData.MusicScoreName);
					_authorNameText.SetText(viewData.AuthorName);
				}
				_waitingText.gameObject.SetActive(viewData.IsScoreSelectMasterOnly && viewData.IsWaitingMasterClient);
				if (!viewData.IsScoreSelectMasterOnly || !viewData.IsWaitingMasterClient)
				{
					_officialRoot.SetActive(viewData.IsOfficial);
					_customRoot.SetActive(!viewData.IsOfficial);
					_musicDifficultyPlayLevel.Show();
					return;
				}
				_prepareText.gameObject.SetActive(value: false);
			}
			_officialRoot.SetActive(value: false);
			_customRoot.SetActive(value: false);
			_musicDifficultyPlayLevel.Hide();
		}

		private void SetupHonors(global::Sekai.Honor.HonorInfo[] infos)
		{
			global::Sekai.IUIPartsHonor[] honorImages2;
			long num3;
			int num4;
			if (infos.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.Honor.HonorInfo honorInfo = infos[(nint)num];
					if (honorInfo.IsValid)
					{
						global::Sekai.UserProfileHonor profileHonor = honorInfo.ProfileHonor;
						int seq = profileHonor.seq;
						if (seq + -1 >= 0)
						{
							global::Sekai.IUIPartsHonor[] honorImages = _honorImages;
							if (seq + -1 < honorImages.Length)
							{
								global::UnityEngine.RectTransform[] honorParents = _honorParents;
								if (seq + -1 < honorParents.Length)
								{
									global::Sekai.IUIPartsHonor iUIPartsHonor = global::Sekai.HonorUtility.Instantiate(profileHonor, honorInfo.userHonorMission?.progress ?? 0, (global::Sekai.HonorSlot)seq, honorParents[seq + -1], global::Sekai.UIPartsHonorImage.Size.M);
									if (iUIPartsHonor != null)
									{
										object obj = iUIPartsHonor;
										if (((!honorImages.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
										{
											throw new global::System.ArrayTypeMismatchException();
										}
									}
									honorImages[seq + -1] = iUIPartsHonor;
								}
							}
						}
					}
					if (num2 + 1 >= infos.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				honorImages2 = _honorImages;
				num3 = 0L;
				num4 = 0;
			}
			else
			{
				honorImages2 = _honorImages;
				num3 = 0L;
				num4 = 0;
			}
			while (true)
			{
				if (num3 >= honorImages2.Length)
				{
					return;
				}
				if (honorImages2[(nint)num3] != null)
				{
					num3++;
					num4++;
					continue;
				}
				global::Sekai.IUIPartsHonor iUIPartsHonor2 = global::Sekai.HonorUtility.InstantiateEmpty(isText: false, (global::Sekai.HonorSlot)(num4 + 1), _honorParents[(nint)num3], global::Sekai.UIPartsHonorImage.Size.M);
				if (iUIPartsHonor2 != null)
				{
					object obj2 = iUIPartsHonor2;
					if (((!honorImages2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						break;
					}
				}
				honorImages2[(nint)num3] = iUIPartsHonor2;
				honorImages2 = _honorImages;
				num3++;
				num4++;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		internal void RemoveBeforeHonorImages()
		{
			global::Sekai.IUIPartsHonor[] honorImages = _honorImages;
			if (honorImages == null)
			{
				return;
			}
			for (long num = 0L; num < honorImages.Length; num++)
			{
				global::Sekai.IUIPartsHonor iUIPartsHonor = honorImages[(nint)num];
				if (iUIPartsHonor != null)
				{
					iUIPartsHonor.KillIfLoading();
					_honorImages[(nint)num].Release();
					_honorImages[(nint)num] = null;
					honorImages = _honorImages;
				}
			}
		}

		public void Dispose()
		{
			RemoveBeforeHonorImages();
		}
	}
}
