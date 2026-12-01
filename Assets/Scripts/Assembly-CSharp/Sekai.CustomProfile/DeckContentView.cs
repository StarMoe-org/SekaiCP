using System;
using CP;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class DeckContentView : GeneralContentViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.DeckCardView[] cardViews;

		public override bool LongPressableOnViewer
		{
			get
			{
				global::Sekai.DeckCardView[] array = cardViews;
				int num = array.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					bool flag = true;
					bool enableLongPress;
					while (true)
					{
						enableLongPress = array[(nint)num2].Button.EnableLongPress;
						if (num3 + 1 >= num)
						{
							break;
						}
						ulong num4 = (uint)(num3 + 1);
						int num5 = num3 + 1;
						flag = flag && enableLongPress;
						num3 = num5;
						num2 = (long)num4;
					}
					return flag && enableLongPress;
				}
				return true;
			}
			set
			{
				global::Sekai.DeckCardView[] array = cardViews;
				int num = array.Length;
				if (num < 1)
				{
					return;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					array[(nint)num2].Button.EnableLongPress = value;
					if (num3 + 1 >= num)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
		}

		public override void Setup(global::Sekai.GetUserProfileResponse source)
		{
			bool flag = CustomProfileUtility.TryTakeOutDeckDataFrom(source, out var result);
			global::Sekai.DeckCardView[] array = cardViews;
			if (flag)
			{
				int num = 4;
				long num2 = 4L;
				while (true)
				{
					if (num + -4 >= array.Length)
					{
						return;
					}
					global::Sekai.DeckView.DeckData deckData = new global::Sekai.DeckView.DeckData(deckIndex: result.deckId, userCards: source.userCards, userDeck: result);
					global::Sekai.DeckCardView[] array2 = cardViews;
					if ((uint)(num + -4) >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::Sekai.CardDeckCutOutViewDataBase[] memberDatas = deckData.MemberDatas;
					if ((uint)(num + -4) >= (uint)memberDatas.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[(nint)(num2 + -4L)].Setup(memberDatas[(nint)(num2 + -4L)]);
					global::Sekai.DeckCardView[] array3 = cardViews;
					if ((uint)(num + -4) >= (uint)array3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array3[(nint)(num2 + -4L)].UpdateLeaderDisplay();
					global::Sekai.DeckCardView[] array4 = cardViews;
					if ((uint)(num + -4) >= (uint)array4.Length)
					{
						break;
					}
					array4[(nint)(num2 + -4L)].EnableToutch = true;
					array = cardViews;
					num++;
					num2++;
				}
				throw new global::System.IndexOutOfRangeException();
			}
			int num3 = 4;
			long num4 = 4L;
			while (true)
			{
				int num5 = array.Length;
				if (num3 + -4 >= num5)
				{
					break;
				}
				if ((uint)(num3 + -4) >= (uint)num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)(num4 + -4L)].Setup(global::Sekai.CardDeckCutOutViewDataBase.CreateEmptyCardData(0, 0));
				global::Sekai.DeckCardView[] array5 = cardViews;
				if ((uint)(num3 + -4) >= (uint)array5.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array5[(nint)(num4 + -4L)].EnableToutch = false;
				array = cardViews;
				num3++;
				num4++;
			}
			global::Sekai.UserData user = source.user;
			if (user != null)
			{
				global::Sekai.UserGamedata userGamedata = user.userGamedata;
				if (userGamedata != null)
				{
					global::CP.LogUtility.LogError($"{userGamedata.userId}のデッキデータ[{source.user.userGamedata.deck}]の取得に失敗しました。");
				}
			}
		}

		public override void Setup(global::Sekai.GetAnotherProfileResponse source)
		{
			global::Sekai.DeckCardView[] array = cardViews;
			global::Sekai.UserDeck userDeck = source.userDeck;
			int num = 4;
			long num2 = 4L;
			while (true)
			{
				if (num + -4 >= array.Length)
				{
					return;
				}
				global::Sekai.DeckView.DeckData deckData = new global::Sekai.DeckView.DeckData(userDeck, userDeck.deckId, source.userCards);
				global::Sekai.DeckCardView[] array2 = cardViews;
				if ((uint)(num + -4) >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.CardDeckCutOutViewDataBase[] memberDatas = deckData.MemberDatas;
				if ((uint)(num + -4) >= (uint)memberDatas.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[(nint)(num2 + -4L)].Setup(memberDatas[(nint)(num2 + -4L)]);
				global::Sekai.DeckCardView[] array3 = cardViews;
				if ((uint)(num + -4) >= (uint)array3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array3[(nint)(num2 + -4L)].UpdateLeaderDisplay();
				global::Sekai.DeckCardView[] array4 = cardViews;
				if ((uint)(num + -4) >= (uint)array4.Length)
				{
					break;
				}
				array4[(nint)(num2 + -4L)].EnableToutch = false;
				array = cardViews;
				num++;
				num2++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		public override void Release()
		{
		}
	}
}
