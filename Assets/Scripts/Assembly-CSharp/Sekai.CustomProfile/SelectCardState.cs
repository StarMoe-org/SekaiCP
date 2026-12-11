using System.Collections.Generic;
using CP;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class SelectCardState : global::Sekai.FSM.IState
	{
		private CustomProfileSelectMemberSubWindow owner;

		private global::Sekai.FixedSizeReuseScroller scrollView;

		private global::System.Collections.Generic.List<(global::Sekai.UserCard card, int seq, bool afterSpecialTraining)> targetCards;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MemberCardButton> instanceTable;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardMemberContentViewBase> placedCards;

		public SelectCardState(CustomProfileSelectMemberSubWindow owner, global::Sekai.FixedSizeReuseScroller scrollView)
		{
			this.owner = owner;
			this.scrollView = scrollView;
		}

		public void OnEnter()
		{
			scrollView.gameObject.SetActive(value: true);
			targetCards = CustomProfileUtility.GetSelectableUserCards(owner.RarityFilter, owner.CharacterIdFilter, owner.SortType, owner.SortOrderBy).FindAll(x => global::Sekai.CPEditor.CPServer.Has("cards", x.card.cardId));
			instanceTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MemberCardButton>(targetCards.Count);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> list = owner.PlacedContents.FindAll((ProfileContentViewBase x) => x.Type == ContentType.CardMember && x.IsValid);
			placedCards = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardMemberContentViewBase>(list.Count);
			if (list.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					ProfileContentViewBase profileContentViewBase = list[num];
					CardMemberContentViewBase cardMemberContentViewBase = ((profileContentViewBase is null || !(profileContentViewBase is CardMemberContentViewBase)) ? null : (profileContentViewBase as CardMemberContentViewBase));
					if (cardMemberContentViewBase != null)
					{
						placedCards.Add(cardMemberContentViewBase);
					}
					if (num + 1 >= list.Count)
					{
						break;
					}
					num++;
				}
			}
			scrollView.onUpdateItem.AddListener(OnUpdateItem);
			global::System.Collections.Generic.List<(global::Sekai.UserCard, int, bool)> list2 = targetCards;
			scrollView.Refresh(list2.Count, resetContentPosition: false);
			global::System.Collections.Generic.List<(global::Sekai.UserCard, int, bool)> list3 = targetCards;
			owner.ActiveEmpty = list3.Count < 1;
			owner.onUpdateSortOption = () =>
			{
				targetCards = CustomProfileUtility.GetSelectableUserCards(owner.RarityFilter, owner.CharacterIdFilter, owner.SortType, owner.SortOrderBy).FindAll(x => global::Sekai.CPEditor.CPServer.Has("cards", x.card.cardId));
				global::System.Collections.Generic.List<(global::Sekai.UserCard, int, bool)> list4 = targetCards;
				scrollView.Refresh(list4.Count, resetContentPosition: false);
			};
			owner.SetActiveSortOptions(active: true);
		}

		public void OnExit()
		{
			owner.SetActiveSortOptions(active: false);
			owner.onUpdateSortOption = null;
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.CustomProfile.MemberCardButton> item in instanceTable)
			{
				item.Value.onSelected = null;
			}
			scrollView.onUpdateItem.RemoveAllListeners();
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardMemberContentViewBase> list = placedCards;
			int count = list.Count;
			list.Clear();
			placedCards = null;
			scrollView.gameObject.SetActive(value: false);
		}

		public void OnUpdate()
		{
		}

		private void OnUpdateItem(int dataIndex, int itemIndex, global::UnityEngine.GameObject instance)
		{
			MemberCardButton memberCardButton;
			if (instanceTable.TryGetValue(itemIndex, out var value))
			{
				memberCardButton = value;
			}
			else
			{
				instanceTable.Add(itemIndex, instance.GetComponent<MemberCardButton>());
				instanceTable[itemIndex].onSelected = OnSelectedCard;
				memberCardButton = instanceTable[itemIndex];
			}
			int num = placedCards.FindIndex((CardMemberContentViewBase x) =>
			{
				global::System.Collections.Generic.List<(global::Sekai.UserCard, int, bool)> list = targetCards;
				int index = dataIndex;
				if (x.CardId == list[index].Item1.cardId)
				{
					global::System.Collections.Generic.List<(global::Sekai.UserCard, int, bool)> list2 = targetCards;
					return x.UseAfterSpecialTraining ^ ((ulong)(byte)((list2[dataIndex].Item3 ? 1 : 0) & 1) << 32 == 0L);
				}
				return false;
			});
			(global::Sekai.UserCard, int, bool) tuple = targetCards[dataIndex];
			(global::Sekai.UserCard, int, bool) tuple2 = targetCards[dataIndex];
			memberCardButton.Refresh(tuple.Item1, tuple2.Item3, (uint)num >> 31 != 0);
		}

		private void OnSelectedCard(global::Sekai.UserCard selectedCard, bool afterSpecialTraining)
		{
			global::Sekai.UserCard userCard = selectedCard;
			bool afterSpecialTraining2 = afterSpecialTraining;
			CustomProfileUtility.OpenSelectMemberCardTypeDialog(userCard.cardId, afterSpecialTraining, (CardMemberType _type, bool _showDetail) =>
			{
				if (_type != CardMemberType.Invalid)
				{
					SelectCardState selectCardState = this;
					CustomProfileSelectMemberSubWindow customProfileSelectMemberSubWindow = selectCardState.owner;
					bool specialTraining = afterSpecialTraining2;
					global::Sekai.UserCard card = selectedCard;
					customProfileSelectMemberSubWindow.OnSelected(selectCardState.BuildData(card, _type, specialTraining, _showDetail));
				}
			});
		}

		private SelectContentInfo BuildData(global::Sekai.UserCard card, CardMemberType type, bool specialTraining, bool showDetail)
		{
			byte[] data = global::CP.BinarySerializer.Serialize(new GenerateCardMemberData(card, type, specialTraining, showDetail));
			SelectContentInfo selectContentInfo = default;
			return new SelectContentInfo(ContentType.CardMember, data);
		}
	}
}
