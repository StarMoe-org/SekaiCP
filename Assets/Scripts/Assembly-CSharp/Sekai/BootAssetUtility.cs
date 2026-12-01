using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Core;
using Sekai.Core.Live;
using Sekai.Extensions;

namespace Sekai
{
	public static class BootAssetUtility
	{
		public static global::System.Collections.Generic.List<string> GetPrePreDownloadAssetBundleNameList(BootDataBase bootData)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			if (bootData != null)
			{
			}
			return list;
		}

		public static global::System.Collections.Generic.List<string> GetPreDownloadAssetBundleNameList(BootDataBase bootData)
		{
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			if (bootData != null)
			{
			}
			return hashSet.ToList();
		}

		private static void AddMusicVideoPreDownloadAssetBundleNameList(BootDataBase bootData, global::System.Collections.Generic.HashSet<string> datas, int musicId)
		{
			if (bootData != null)
			{
				string musicVideoDataBundleName = AssetBundleNames.GetMusicVideoDataBundleName(musicId);
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.CheckNeedsDownload(musicVideoDataBundleName))
				{
					global::Sekai.Core.MusicVideoData musicVideoData = AssetBundleUtility.LoadAsset<global::Sekai.Core.MusicVideoData>(musicVideoDataBundleName, "data", disposeAssetBundle: true);
					int[] childIds = musicVideoData.CutinInfo.ChildIds;
					if (childIds == null || childIds.Length == 0)
					{
						return;
					}
					int[] childIds2 = musicVideoData.CutinInfo.ChildIds;
					for (long num = 0L; num < childIds2.Length; num++)
					{
						bool flag = datas.Add(AssetBundleNames.GetMusicVideoDataBundleName(childIds2[(nint)num]));
						childIds2 = musicVideoData.CutinInfo.ChildIds;
					}
				}
				else
				{
					datas.Add(musicVideoDataBundleName);
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"bootDataがnullです。 musicId = {musicId}");
			}
		}

		public static global::System.Collections.Generic.List<string> GetDownloadAssetBundleNameList(BootDataBase bootData)
		{
			if (bootData != null)
			{
			}
			return null;
		}

		public static bool Add3DCutinBundleName(global::Sekai.Core.MusicVideoData mvData, global::System.Collections.Generic.HashSet<string> bundleNameList, global::Sekai.Core.MusicVideoData[] cutinMvDataArray, bool isEpisodeMusicVideo)
		{
			bool result;
			if (!isEpisodeMusicVideo)
			{
				int[] childIds = mvData.CutinInfo.ChildIds;
				if (childIds == null)
				{
					result = false;
				}
				else if (childIds.Length == 0)
				{
					result = false;
				}
				else
				{
					bool flag = bundleNameList.Add(AssetBundleNames.GetLiveTimelinelName(mvData.Id, "cutin"));
					int[] childIds2 = mvData.CutinInfo.ChildIds;
					long num = 0L;
					int num2 = 0;
					result = false;
					while (num < childIds2.Length)
					{
						int mvId = childIds2[(nint)num];
						childIds2 = mvData.CutinInfo.ChildIds;
						num++;
						num2++;
					}
				}
			}
			else
			{
				result = false;
			}
			return result;
		}
	}
}
