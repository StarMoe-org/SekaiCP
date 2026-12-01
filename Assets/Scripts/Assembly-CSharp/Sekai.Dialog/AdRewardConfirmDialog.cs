using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Dialog
{
	public class AdRewardConfirmDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton webviewOpenButton;

		public void Setup(string adRewardPlayType)
		{
			global::Sekai.WebviewPageType webviewPageType;
			if ((webviewPageType = ConvertAdRewardPlayTypeToWebviewPageType(adRewardPlayType)) == global::Sekai.WebviewPageType.None)
			{
				messageBodyTextMesh.RectTransform.anchoredPosition = new global::UnityEngine.Vector2
				{
					y = 84f
				};
				webviewOpenButton.gameObject.SetActive(value: false);
			}
			else
			{
				webviewOpenButton.RemoveAllAndAddListener(() =>
				{
				});
			}
		}

		private global::Sekai.WebviewPageType ConvertAdRewardPlayTypeToWebviewPageType(string adRewardPlayType)
		{
			int result;
			switch (adRewardPlayType)
			{
			case "event_exchange":
				return global::Sekai.WebviewPageType.AdRewardEventExchange;
			case "present_box":
				return global::Sekai.WebviewPageType.AdRewardPresentBox;
			case "billing_shop_for_jewel":
				return global::Sekai.WebviewPageType.AdRewardBillingShopForJewel;
			case "live_mission":
				result = 17;
				break;
			default:
				result = 21;
				break;
			}
			return (global::Sekai.WebviewPageType)result;
		}
	}
}
