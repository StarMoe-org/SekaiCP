using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Menu.Transition
{
	public class Common
	{

		private bool IsCheckActiveScreen(global::Sekai.MenuScreenType type)
		{
			return global::Sekai.ScreenManager.Instance.IsActiveScreen(type);
		}

		private void OnFinishDialog()
		{
		}

		private void OnClickPlayStoryButton((int lastOpenedSpecialStoryCellViewDataId, int specialStoryId) result)
		{
			global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerHeader>(global::Sekai.MenuScreenType.Header).RefreshUnreadNewsNoti();
			global::Sekai.MasterSpecialStoryEpisode publishingMasterSpecialStoryEpisode = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetPublishingMasterSpecialStoryEpisode(result.specialStoryId);
			global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
			if (publishingMasterSpecialStoryEpisode != null)
			{
				return;
			}
			instance.ShowOutOfPeriodPlayLoginStoryDialog(() =>
			{
				ShowNewsDialog(result.lastOpenedSpecialStoryCellViewDataId);
			});
		}

		private void ShowNewsDialog(int startNewsId)
		{
		}
	}
}
