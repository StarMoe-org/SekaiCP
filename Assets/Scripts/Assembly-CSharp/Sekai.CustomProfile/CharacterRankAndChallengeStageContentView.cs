using System;
using System.Collections;
using System.Linq;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.CustomProfile
{
	public class CharacterRankAndChallengeStageContentView : GeneralContentViewBase, IScrollableContent
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsTabGroup tabGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject rankAndStageIconRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup childCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.ScrollRect scrollRect;

		private global::Sekai.GetUserProfileResponse userProfileResponse;

		private global::Sekai.GetAnotherProfileResponse anotherProfileResponse;

		public override bool Interactable
		{
			get
			{
				return childCanvasGroup.blocksRaycasts;
			}
			set
			{
				childCanvasGroup.blocksRaycasts = value;
			}
		}

		public override bool Rotatable => false;

		public override void Setup(global::Sekai.GetUserProfileResponse source)
		{
			tabGroup.OnSelectCell = OnChangeTab;
			SetEnableVerticalScroll(vertical: true);
			userProfileResponse = source;
			SetUpCharacterRank();
			tabGroup.Setup(0);
			if (scrollRect != null)
			{
				scrollRect.verticalNormalizedPosition = 1f;
			}
		}

		public override void Setup(global::Sekai.GetAnotherProfileResponse source)
		{
			tabGroup.OnSelectCell = OnChangeTab;
			SetEnableVerticalScroll(vertical: true);
			anotherProfileResponse = source;
			SetUpCharacterRank();
			tabGroup.Setup(0);
			if (scrollRect != null)
			{
				scrollRect.verticalNormalizedPosition = 1f;
			}
		}

		public override void Release()
		{
		}

		public void SetEnableVerticalScroll(bool vertical)
		{
			if (scrollRect != null)
			{
				scrollRect.vertical = vertical;
			}
		}

		private void SetUpCharacterRank()
		{
			foreach (object item in rankAndStageIconRoot.transform)
			{
				global::Sekai.ProfileRankAndStage component = ((global::UnityEngine.Transform)item).gameObject.GetComponent<global::Sekai.ProfileRankAndStage>();
				int characterId = component.CharacterId;
				global::Sekai.GetUserProfileResponse getUserProfileResponse = userProfileResponse;
				if (getUserProfileResponse != null)
				{
					global::Sekai.UserCharacter userCharacter = getUserProfileResponse.userCharacters.FirstOrDefault((global::Sekai.UserCharacter x) => x.characterId == characterId);
					if (userCharacter != null)
					{
						component.Setup(userCharacter.characterRank, global::Sekai.ProfileRankAndStage.Mode.CharacterRank);
					}
					continue;
				}
				global::Sekai.GetAnotherProfileResponse getAnotherProfileResponse = anotherProfileResponse;
				if (getAnotherProfileResponse != null)
				{
					global::Sekai.AnotherUserCharacter anotherUserCharacter = getAnotherProfileResponse.userCharacters.FirstOrDefault((global::Sekai.AnotherUserCharacter x) => x.characterId == characterId);
					if (anotherUserCharacter != null)
					{
						component.Setup(anotherUserCharacter.characterRank, global::Sekai.ProfileRankAndStage.Mode.CharacterRank);
					}
				}
			}
		}

		private void SetUpChallengeStage()
		{
			global::System.Collections.IEnumerator enumerator = rankAndStageIconRoot.transform.GetEnumerator();
			try
			{
				global::Sekai.ProfileRankAndStage component;
				int value;
				for (; enumerator.MoveNext(); component.Setup(value, global::Sekai.ProfileRankAndStage.Mode.CharracgeStage))
				{
					object current = enumerator.Current;
					component = ((global::UnityEngine.Transform)current).gameObject.GetComponent<global::Sekai.ProfileRankAndStage>();
					int id = component.CharacterId;
					global::Sekai.GetUserProfileResponse getUserProfileResponse = userProfileResponse;
					int? num;
					if (getUserProfileResponse != null)
					{
						global::Sekai.UserChallengeLiveSoloStage[] userChallengeLiveSoloStages = getUserProfileResponse.userChallengeLiveSoloStages;
						if (userChallengeLiveSoloStages == null)
						{
							value = 1;
							continue;
						}
						global::Sekai.UserChallengeLiveSoloStage userChallengeLiveSoloStage = (from x in userChallengeLiveSoloStages
							where x.characterId == id
							orderby x.rank descending
							select x).FirstOrDefault();
						if (userChallengeLiveSoloStage == null)
						{
							value = 1;
							continue;
						}
						int rank = userChallengeLiveSoloStage.rank;
						num = null;
						num = rank;
					}
					else
					{
						global::Sekai.AnotherUserChallengeLiveSoloStage[] userChallengeLiveSoloStages2 = anotherProfileResponse.userChallengeLiveSoloStages;
						if (userChallengeLiveSoloStages2 == null)
						{
							value = 1;
							continue;
						}
						global::Sekai.AnotherUserChallengeLiveSoloStage anotherUserChallengeLiveSoloStage = (from x in userChallengeLiveSoloStages2
							where x.characterId == id
							orderby x.rank descending
							select x).FirstOrDefault();
						if (anotherUserChallengeLiveSoloStage == null)
						{
							value = 1;
							continue;
						}
						int rank2 = anotherUserChallengeLiveSoloStage.rank;
						num = null;
						num = rank2;
					}
					value = ((!num.HasValue) ? 1 : num.GetValueOrDefault());
				}
			}
			finally
			{
				global::System.IDisposable disposable = enumerator as global::System.IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
		}

		private void OnChangeTab(int tabIndex)
		{
			if (tabIndex != 0)
			{
				SetUpChallengeStage();
			}
			else
			{
				SetUpCharacterRank();
			}
		}
	}
}
