using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.LotteryGame
{
	public class LotteryResultView : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		private class TextGroupInfo
		{
			public global::Sekai.UI.CustomText title;

			public global::Sekai.UI.CustomText message;
		}

		private readonly string BACKGROUND_FILE_FORMAT = "bg_{0}";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage coverImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage reultImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage unitImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText summryText;

		[global::UnityEngine.SerializeField]
		private TextGroupInfo[] textGroups;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] unitColorImages;

		private MasterOmikuji currentData;

		public void Setup(MasterOmikuji masterData)
		{
			currentData = masterData;
			if (coverImage != null)
			{
				global::Sekai.UI.CustomImage customImage = coverImage;
				global::Sekai.AssetManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance;
				MasterOmikuji masterOmikuji = currentData;
				customImage.sprite = instance.LoadAssetBundle<global::UnityEngine.Sprite>(bundleName: masterOmikuji.omikujiCoverAssetbundleName, fileName: string.Format(BACKGROUND_FILE_FORMAT, masterOmikuji.omikujiCoverFilePath));
			}
			if (reultImage != null)
			{
				global::Sekai.UI.CustomImage customImage2 = reultImage;
				global::Sekai.AssetManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance;
				MasterOmikuji masterOmikuji2 = currentData;
				customImage2.sprite = instance2.LoadAssetBundle<global::UnityEngine.Sprite>(bundleName: masterOmikuji2.fortuneAssetbundleName, fileName: masterOmikuji2.fortuneFilePath);
			}
			if (unitImage != null)
			{
				global::Sekai.UI.CustomImage customImage3 = unitImage;
				global::Sekai.AssetManager instance3 = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance;
				MasterOmikuji masterOmikuji3 = currentData;
				customImage3.sprite = instance3.LoadAssetBundle<global::UnityEngine.Sprite>(bundleName: masterOmikuji3.unitAssetbundleName, fileName: masterOmikuji3.unitFilePath);
			}
			if (summryText != null)
			{
				MasterOmikuji masterOmikuji4 = currentData;
				summryText.text = masterOmikuji4.summary;
			}
			(string, string)[] array = new (string, string)[3];
			string title = masterData.title1;
			string description = masterData.description1;
			(string, string) tuple = default;
			array[0] = (title, description);
			string title2 = masterData.title2;
			string description2 = masterData.description2;
			(string, string) tuple2 = default;
			array[1] = (title2, description2);
			string title3 = masterData.title3;
			string description3 = masterData.description3;
			(string, string) tuple3 = default;
			array[2] = (title3, description3);
			int num = array.Length;
			global::Sekai.UI.CustomImage[] array3;
			long num6;
			if (num >= 1)
			{
				int num2 = 4;
				long num3 = 4L;
				long num4 = 0L;
				while (true)
				{
					TextGroupInfo[] array2 = textGroups;
					int num5 = array2.Length;
					if (num2 + -4 >= num5)
					{
						array3 = unitColorImages;
						num6 = 4L;
						break;
					}
					if ((uint)(num2 + -4) >= (uint)num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					TextGroupInfo textGroupInfo = array2[(nint)(num3 + -4L)];
					if (textGroupInfo == null)
					{
						throw new global::System.NullReferenceException();
					}
					if ((uint)(num2 + -4) >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					textGroupInfo.title.text = array[(nint)num4].Item1;
					TextGroupInfo[] array4 = textGroups;
					if ((uint)(num2 + -4) >= (uint)array4.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					TextGroupInfo textGroupInfo2 = array4[(nint)(num3 + -4L)];
					if (textGroupInfo2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					if ((uint)(num2 + -4) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::Sekai.UI.CustomText message = textGroupInfo2.message;
					if (message is null)
					{
						throw new global::System.NullReferenceException();
					}
					message.text = array[(nint)num4].Item2;
					num = array.Length;
					if (num2 + -3 < num)
					{
						num2++;
						num3++;
						num4++;
						continue;
					}
					array3 = unitColorImages;
					num6 = 4L;
					break;
				}
			}
			else
			{
				array3 = unitColorImages;
				num6 = 4L;
			}
			while (num6 + -4L < array3.Length)
			{
				if (!(array3[(nint)(num6 + -4L)] == null))
				{
					if (masterData.UnitType == global::Sekai.UnitType.piapro && UnityEngine.ColorUtility.TryParseHtmlString("#00ccbb", out var color))
					{
						unitColorImages[(nint)(num6 + -4L)].color = color;
					}
					else
					{
						unitColorImages[(nint)(num6 + -4L)].color = global::Sekai.UnitUtility.GetUnitColor(masterData.UnitType);
					}
				}
				array3 = unitColorImages;
				num6++;
			}
		}

		public void Teardown()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(currentData.unitAssetbundleName);
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(currentData.fortuneAssetbundleName);
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(currentData.omikujiCoverAssetbundleName);
			currentData = null;
		}
	}
}
