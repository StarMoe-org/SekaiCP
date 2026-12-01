using System;
using CP;
using Sekai.FSM;

namespace Sekai.CustomProfile
{
	public class SelectContentState : global::Sekai.FSM.IState
	{
		private readonly ScreenLayerCustomProfileCardEditor owner;

		public SelectContentState(ScreenLayerCustomProfileCardEditor owner)
		{
			this.owner = owner;
		}

		public void OnEnter()
		{
			owner.RemoveScreenEditParameterIfActive();
			global::System.Action<global::Sekai.CustomProfile.SelectContentInfo> b = (SelectContentInfo _selectedInfo) =>
			{
				SelectContentInfo info = _selectedInfo;
				if (info.IsValid)
				{
					ProfileContentViewBase content = CreateContent(info);
					owner.ApplyToCard(content);
					owner.PopBackButtonCallback();
					owner.ChangeStateTo(CardEditorStateType.EditContent);
					if (info.contentType == ContentType.IconOther || info.contentType == ContentType.Shape)
					{
						ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor2 = owner;
						screenLayerCustomProfileCardEditor2.SafeOpenEditParamScreen(screenLayerCustomProfileCardEditor2.EditTarget);
					}
				}
				else
				{
					owner.PopBackButtonCallback();
					owner.ChangeStateTo(CardEditorStateType.Top);
				}
			};
			ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor = owner;
			IProfileContentSelectable currentContentSelector = screenLayerCustomProfileCardEditor.CurrentContentSelector;
			if (currentContentSelector != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(currentContentSelector.OnSelected, b);
				global::System.Action<global::Sekai.CustomProfile.SelectContentInfo> action;
				if (obj is not null)
				{
					action = obj as global::System.Action<global::Sekai.CustomProfile.SelectContentInfo>;
					if (action == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					action = null;
				}
				currentContentSelector.OnSelected = action;
				screenLayerCustomProfileCardEditor = owner;
			}
			if (screenLayerCustomProfileCardEditor.CurrentSelectorWindow != null)
			{
				CustomProfileSelectorSubWindowBase currentSelectorWindow = owner.CurrentSelectorWindow;
				global::System.Delegate obj2 = global::System.Delegate.Combine(currentSelectorWindow.OnSelected, b);
				global::System.Action<global::Sekai.CustomProfile.SelectContentInfo> action2;
				if (obj2 is not null)
				{
					action2 = obj2 as global::System.Action<global::Sekai.CustomProfile.SelectContentInfo>;
					if (action2 == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					action2 = null;
				}
				currentSelectorWindow.OnSelected = action2;
			}
			owner.PushBackButtonCallback((bool _isWaitAnimation) =>
			{
				owner.ChangeStateTo(CardEditorStateType.Top);
			});
		}

		public void OnExit()
		{
			owner.DeselectCategoryButton();
			ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor = owner;
			IProfileContentSelectable currentContentSelector = screenLayerCustomProfileCardEditor.CurrentContentSelector;
			if (currentContentSelector != null)
			{
				currentContentSelector.Close();
				owner.CurrentContentSelector.OnSelected = null;
				screenLayerCustomProfileCardEditor = owner;
			}
			if (screenLayerCustomProfileCardEditor.CurrentSelectorWindow != null)
			{
				owner.CurrentSelectorWindow.Close();
				owner.CurrentSelectorWindow.OnSelected = null;
			}
		}

		public void OnUpdate()
		{
		}

		private ProfileContentViewBase CreateContent(SelectContentInfo info)
		{
			GeneralContentViewBase generalContentViewBase;
			if ((uint)(info.contentType + -1) > 13u)
			{
				generalContentViewBase = null;
			}
			else
			{
				GenerateImageData data;
				ContentType type;
				switch (info.contentType + -1)
				{
				case ContentType.Honor:
					generalContentViewBase = null;
					break;
				case ContentType.IconItem:
					return CustomProfileUtility.InstantiateIconShapeContent(global::CP.BinarySerializer.Deserialize<GenerateIconShapeData>(info.data));
				case ContentType.MemberIcon:
					data = global::CP.BinarySerializer.Deserialize<GenerateImageData>(info.data);
					type = ContentType.IconItem;
					goto IL_0283;
				case ContentType.Stamp:
					data = global::CP.BinarySerializer.Deserialize<GenerateImageData>(info.data);
					type = ContentType.MemberIcon;
					goto IL_0283;
				case ContentType.Collection:
					return CustomProfileUtility.InstantiateStampContent(global::CP.BinarySerializer.Deserialize<GenerateStampData>(info.data));
				case ContentType.Shape:
					return CustomProfileUtility.InstantiateCollectionContent(global::CP.BinarySerializer.Deserialize<GenerateCollectionData>(info.data));
				case ContentType.Other:
					return CustomProfileUtility.InstantiateShapeContent(global::CP.BinarySerializer.Deserialize<GenerateShapeData>(info.data));
				case ContentType.Text:
					data = global::CP.BinarySerializer.Deserialize<GenerateImageData>(info.data);
					type = ContentType.Other;
					goto IL_0283;
				case ContentType.CardMember:
					return CustomProfileUtility.InstantiateHonorContent(global::CP.BinarySerializer.Deserialize<GenerateHonorData>(info.data));
				case ContentType.StandMember:
					return CustomProfileUtility.InstantiateCardMemberContent(global::CP.BinarySerializer.Deserialize<GenerateCardMemberData>(info.data));
				case ContentType.StoryBackground:
					data = global::CP.BinarySerializer.Deserialize<GenerateImageData>(info.data);
					type = ContentType.StandMember;
					goto IL_0283;
				case ContentType.GeneralBackground:
					data = global::CP.BinarySerializer.Deserialize<GenerateImageData>(info.data);
					type = ContentType.StoryBackground;
					goto IL_0283;
				case ContentType.General:
					data = global::CP.BinarySerializer.Deserialize<GenerateImageData>(info.data);
					type = ContentType.GeneralBackground;
					goto IL_0283;
				default:
					{
						generalContentViewBase = CustomProfileUtility.InstantiateGeneralContent(global::CP.BinarySerializer.Deserialize<GenerateGeneralData>(info.data), CustomProfileUtility.GetClientUserProfileData());
						generalContentViewBase.Interactable = false;
						break;
					}
					IL_0283:
					return CustomProfileUtility.InstantiateImageContent(type, data);
				}
			}
			return generalContentViewBase;
		}
	}
}
