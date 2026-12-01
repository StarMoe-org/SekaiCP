using System.Runtime.CompilerServices;
using Cysharp.Threading.Tasks;
using Sekai.FSM;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class SaveCardState : global::Sekai.FSM.IState
	{
		private readonly ScreenLayerCustomProfileCardEditor owner;

		private global::Sekai.UI.TextureFromUIFactory imageFactory;

		public SaveCardState(ScreenLayerCustomProfileCardEditor owner)
		{
			this.owner = owner;
		}

		public void OnEnter()
		{
			ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor = owner;
			screenLayerCustomProfileCardEditor.IsSaving = true;
			global::UnityEngine.Vector2 sizeDelta = screenLayerCustomProfileCardEditor.ProfileCardRectTransform.sizeDelta;
			float thumbnailQuarity = CustomProfileUtility.ThumbnailQuarity;
			imageFactory = owner.CreateImageFactory(new global::UnityEngine.Vector2
			{
				x = sizeDelta.x * thumbnailQuarity,
				y = sizeDelta.y * thumbnailQuarity
			});
			owner.ScreenShotAsync(imageFactory, OnCreatedTexture).Forget();
			global::Sekai.ScreenManager.Instance.ShowNetworkIndicatorScreen(owner);
		}

		public void OnExit()
		{
			global::Sekai.ScreenManager.Instance.ReleaseNetworkIndicatorScreen(owner);
			owner.DestroyImageFactory(ref imageFactory);
			imageFactory = null;
			owner.IsSaving = false;
		}

		public void OnUpdate()
		{
		}

		private async void OnCreatedTexture(global::UnityEngine.Texture2D texture)
		{
			global::UnityEngine.Texture2D texture2 = texture;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			string thumbnailData = CustomProfileUtility.EncodeCardTexture(texture2);
			ProfileCardData buildData = owner.BuildCardData();
			ScreenLayerCustomProfileCardEditor.BootArgs bootData = owner.BootData;
			bool success = await CustomProfileUtility.SaveCardAPI(bootData.ProfileId, bootData.CardId, buildData, thumbnailData);
			int profileId = owner.BootData.ProfileId;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			ProfileCardGroup cardGroupData = CustomProfileUtility.GetCardGroupData(profileId);
			if (cardGroupData != null)
			{
				int num = cardGroupData.cardInfoTuples.FindIndex(((int cardId, string thumbnailPath, ProfileCardData data) x) =>
				{
					int cardId = owner.BootData.CardId;
					return x.cardId == cardId;
				});
				if ((uint)num >> 31 << 31 == 0)
				{
					(int, string, ProfileCardData) tuple = cardGroupData.cardInfoTuples[num];
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
					CustomProfileUtility.DeleteThumbnailCache(tuple.Item2);
				}
			}
			if (!success)
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => global::Sekai.ScreenManager.Instance.ExistsDialog(global::Sekai.DisplayLayerType.Layer_Overlay));
			}
			else
			{
				ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor = owner;
				if (screenLayerCustomProfileCardEditor.EnableSavedNotice)
				{
					screenLayerCustomProfileCardEditor.CompletedSaveNotice(ref texture, buildData);
				}
			}
			ScreenLayerCustomProfileCardEditor screenLayerCustomProfileCardEditor2 = owner;
			screenLayerCustomProfileCardEditor2.LatestSaveResult = success;
			screenLayerCustomProfileCardEditor2.ChangeStateTo(CardEditorStateType.Top);
		}
	}
}
