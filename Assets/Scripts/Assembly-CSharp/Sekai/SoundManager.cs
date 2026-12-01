using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai
{
	public class SoundManager : global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>
	{

		public delegate void DestroyPlayerHandler(string playerName);

		public enum BundleWorkingStatus
		{
			Ready,
			Working
		}

		public class AcbDataMemoryContainer
		{
			private global::System.Runtime.InteropServices.GCHandle handle;

			public byte[] Data
			{
				get
				{
					byte[] array;
					if (!handle.IsAllocated)
					{
						array = null;
					}
					else
					{
						object target = handle.Target;
						if (target == null)
						{
							return null;
						}
						array = target as byte[];
						if (array == null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					return array;
				}
			}

			public AcbDataMemoryContainer(byte[] data)
			{
				handle = global::System.Runtime.InteropServices.GCHandle.Alloc(data, global::System.Runtime.InteropServices.GCHandleType.Pinned);
			}

			public void PinnedMemory(byte[] data)
			{
				handle = global::System.Runtime.InteropServices.GCHandle.Alloc(data, global::System.Runtime.InteropServices.GCHandleType.Pinned);
			}

			public void Destroy()
			{
				handle.Free();
			}
		}

		private const string ACF_FILE_NAME = "ProjectSekai.acf";

		public const float BGM_CROSSFADE_BASIC_TIME = 0.25f;

		private float masterVolume;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.SoundManager.BundleWorkingStatus> workingBundleLockStatusMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.SoundManager.BundleWorkingStatus>();

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.SoundManager.AcbDataMemoryContainer> acbBundleMemoryMap;

		private AcbDataMemoryContainer acfMemContainer;

		private global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<string>> bundleNameCueSheetMap;

		private global::System.Collections.Generic.HashSet<string> unloadIgnoreList = new global::System.Collections.Generic.HashSet<string>();

		private global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, float>> bgmAisacCurrentValue = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, float>>();

		private global::System.Collections.IEnumerator loadSoundCoroutine;

		public global::System.Collections.Generic.Dictionary<int, string> AreaAmbientCueName;

		public const string GayaCueName = "SE_GAYA_NORMAL";

		public const string CheerCueName = "SE_GAYA_CHEER";

		public const string GayaAisacKey = "GAYA_Normal";

		public const string CheerAisacKey = "GAYA_Cheer";

		public const string GayaNormalBuzzAisacKey = "GAYA_Normal_Buzz";

		public const string GayaNormalClapAisacKey = "GAYA_Normal_Clap";

		public const string GayaCheerBuzzAisacKey = "GAYA_Cheer_Buzz";

		public const string GayaCheerClapAisacKey = "GAYA_Cheer_Clap";

		public global::System.Collections.Generic.Dictionary<global::Sekai.AisacKey, string> AisacKeyStrings = new global::System.Collections.Generic.Dictionary<global::Sekai.AisacKey, string>
		{
			{
				AisacKey.gaya_normal,
				"GAYA_Normal"
			},
			{
				AisacKey.gaya_cheer,
				"GAYA_Cheer"
			},
			{
				AisacKey.gaya_normal_buzz,
				"GAYA_Normal_Buzz"
			},
			{
				AisacKey.gaya_normal_clap,
				"GAYA_Normal_Clap"
			},
			{
				AisacKey.gaya_cheer_buzz,
				"GAYA_Cheer_Buzz"
			},
			{
				AisacKey.gaya_cheer_clap,
				"GAYA_Cheer_Clap"
			}
		};

		private global::System.Collections.Generic.Dictionary<string, string> _convertSeTable = new global::System.Collections.Generic.Dictionary<string, string>();

		private global::System.Collections.Generic.Dictionary<string, int> soundBundleRefCounter = new global::System.Collections.Generic.Dictionary<string, int>();

		public bool IsInitialized { get; private set; }

		public override void OnInitialize()
		{
			IsInitialized = false;
			Initialize();
		}

		private global::System.Collections.IEnumerator DelayInitialize()
		{
			while (!global::UnityEngine.Rendering.SplashScreen.isFinished)
			{
				yield return null;
			}
			Initialize();
		}

		private void Initialize()
		{
			acbBundleMemoryMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.SoundManager.AcbDataMemoryContainer>();
			bundleNameCueSheetMap = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<string>>();
			SetupVolume(1f, 1f, 1f, 1f);
			AreaAmbientCueName = new global::System.Collections.Generic.Dictionary<int, string>();
			AreaAmbientCueName.Add(1, "SE_AREA_AMBIENT_001");
			AreaAmbientCueName.Add(2, "SE_AREA_AMBIENT_002");
			AreaAmbientCueName.Add(13, "SE_AREA_AMBIENT_003");
			IsInitialized = true;
		}

		public void SetSeConvertTable(global::System.Collections.Generic.Dictionary<string, string> convertTable)
		{
			_convertSeTable = convertTable;
		}

		public void SetupVolume(float master, float bgm, float se, float voice)
		{
			masterVolume = master;
		}

		public void SetBGMVolume(float volume)
		{
		}

		public void SetIngameBGMFadeInTime(int ms)
		{
		}

		public void StopIngameBGMWithFade(float fadeTimeSec)
		{
		}

		protected void DestroyPlayerResourcePool(string playerName)
		{
		}

		public void FadeSEVolume(float fadeTime, float vol = 1f)
		{
		}

		public void FadeStopSE(float fadeTime)
		{
		}

		public void StopEnvironmentSE(float fadeTime)
		{
		}

		public void PlaySEOneShot(string cueName, int priority = 0)
		{
			try
			{
				string cueName2 = (_convertSeTable.ContainsKey(cueName) ? _convertSeTable[cueName] : cueName);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void StopSE(uint id)
		{
		}

		public void Stop(uint id, bool requireCallBack)
		{
		}

		public global::System.Collections.IEnumerator DelayCall(float delayTime, global::System.Action onFinish)
		{
			yield return new global::UnityEngine.WaitForSeconds(delayTime);
			onFinish?.Invoke();
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayVoiceAsync(string cueName, float volume = 1f)
		{
		}

		public void StopVoice(uint playbackId)
		{
			if (playbackId != 0)
			{
			}
		}

		public void ResetOutGameBGMStack()
		{
		}

		public void SetBGMBlockIndex(uint playbackId, int index)
		{
		}

		public void SetFirstBGMBlockIndex(int index)
		{
		}

		public void SetValueToBGMAISAC(string cueName, string controlName, float value)
		{
			object[] array = new object[1];
			if (cueName != null)
			{
				array[0] = cueName;
				global::CP.LogUtility.LogError("{0} は登録されていません。", array);
			}
			else
			{
				array[0] = cueName;
				global::CP.LogUtility.LogError("{0} は登録されていません。", array);
			}
		}

		public void FadeValueToBGMAISAC(string cueName, string controlName, float value)
		{
		}

		private bool HasChangeBgmAisacValue(string cueName, string controlName, float value)
		{
			bool flag = bgmAisacCurrentValue.ContainsKey(cueName);
			global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, float>> dictionary = bgmAisacCurrentValue;
			if (flag)
			{
				bool flag2 = dictionary[cueName].ContainsKey(controlName);
				global::System.Collections.Generic.Dictionary<string, float> dictionary2 = bgmAisacCurrentValue[cueName];
				if (!flag2)
				{
					dictionary2.Add(controlName, value);
					return true;
				}
				float num = dictionary2[controlName];
				bgmAisacCurrentValue[cueName][controlName] = value;
				return value - num != 0f;
			}
			dictionary.Add(cueName, new global::System.Collections.Generic.Dictionary<string, float>());
			bgmAisacCurrentValue[cueName].Add(controlName, value);
			return true;
		}

		public void StartBPMHandling(int bpm)
		{
		}

		public void SetVolumeSEPlayer(float volume, float masterVolume)
		{
		}

		public void PlayIngameSEOneShot(string cueName)
		{
		}

		public void PlayVirtualLiveSEOneShot(string cueName, float startTime)
		{
		}

		public void StopVirtualLiveLoopSE(float fadeOutTime)
		{
		}

		public void SetVirtualLiveSeVolume(float volume)
		{
		}

		public void CleanupVirtualLive3DPlayers()
		{
		}

		public void UpdateVirtualLiveAisacBgm(string controlName, float value)
		{
		}

		public void UpdateVirtualLiveAisacSe(string controlName, float value)
		{
		}

		public void UpdateMysekaiAisacSE(string controlName, float value)
		{
		}

		public void PlayIngameVoiceOneShot(string cueName)
		{
		}

		public void StopBGM(uint id)
		{
		}

		public void StopBGM(float fadeTime)
		{
		}

		public void StopVRBGM(float fadeTime)
		{
		}

		public void StopAll()
		{
		}

		public void StopVoiceAll(bool requreCallback = false)
		{
		}

		public void StopSEAll()
		{
		}

		public void StopIngame()
		{
		}

		public void PauseIngame(long time)
		{
		}

		public void ResumeIngame(long time)
		{
		}

		public void ResumeIngameSe()
		{
		}

		public void ResumePreparedPlaybackIngame()
		{
		}

		public void PauseVirtualLive()
		{
		}

		public void ResumeVirtualLive()
		{
		}

		public void SetAisacVolumeBGM(float value)
		{
		}

		public void SetCategoryVolume(string categoryName, float volume)
		{
		}

		public void Pause()
		{
		}

		public void Resume()
		{
		}

		public long Time(uint id = 0u)
		{
			return 0L;
		}

		public long GetTime(uint id = 0u)
		{
			return 0L;
		}

		public long GetTimeSyncedWithAudio(uint id = 0u)
		{
			return 0L;
		}

		public void SetAudioSyncedUnityTimer(uint id)
		{
		}

		private new void OnDestroy()
		{
		}

		public void Register1BeatEvent(global::System.Action callback)
		{
		}

		public void Unregister1BeatEvent(global::System.Action callback)
		{
		}

		public void Register2BeatEvent(global::System.Action callback)
		{
		}

		public void Unregister2BeatEvent(global::System.Action callback)
		{
		}

		public void Register4BeatEvent(global::System.Action callback)
		{
		}

		public void Unregister4BeatEvent(global::System.Action callback)
		{
		}

		public void Register8BeatEvent(global::System.Action callback)
		{
		}

		public void Unregister8BeatEvent(global::System.Action callback)
		{
		}

		private void LockWorkingName(string bundleName)
		{
			if (!workingBundleLockStatusMap.ContainsKey(bundleName))
			{
				workingBundleLockStatusMap.Add(bundleName, BundleWorkingStatus.Working);
			}
		}

		private void UnlockWorkingName(string bundleName)
		{
			if (workingBundleLockStatusMap.ContainsKey(bundleName))
			{
				workingBundleLockStatusMap.Remove(bundleName);
			}
		}

		public void UnlockWorkingNameForce()
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.SoundManager.BundleWorkingStatus> dictionary = workingBundleLockStatusMap;
			if (dictionary == null)
			{
				workingBundleLockStatusMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.SoundManager.BundleWorkingStatus>();
				dictionary = workingBundleLockStatusMap;
			}
			dictionary.Clear();
		}

		public global::System.Collections.IEnumerator WaitForLoadSoundBundle(string bundleName, float timeout = 10f)
		{
			if (workingBundleLockStatusMap.ContainsKey(bundleName))
			{
				if (!(UnityEngine.Time.deltaTime + 0f >= timeout))
				{
					yield return null;
				}
				else
				{
					global::CP.LogUtility.LogError("WaitForLoadSoundBundle Timeout:" + timeout);
				}
			}
		}

		public global::System.Collections.IEnumerator WaitForLoadSoundBundle(float timeout = 10f)
		{
			if (workingBundleLockStatusMap.Count >= 1)
			{
				if (!(UnityEngine.Time.deltaTime + 0f >= timeout))
				{
					yield return null;
				}
				else
				{
					global::CP.LogUtility.LogError("WaitForLoadSoundBundle Timeout:" + timeout);
				}
			}
		}

		public void LoadSoundBundleAsync(string bundleName, global::System.Action<bool> onFinished, bool unloadAssetLoader = true)
		{
			loadSoundCoroutine = LoadSoundBundleAsyncCore(bundleName, onFinished, unloadAssetLoader);
			StartCoroutine(loadSoundCoroutine);
		}

		public void StopLoadSound()
		{
			if (!global::CP.GameObjectUtility.IsNull(loadSoundCoroutine))
			{
				StopCoroutine(loadSoundCoroutine);
				loadSoundCoroutine = null;
			}
		}

		public global::System.Collections.IEnumerator LoadSoundBundleAsyncCore(string bundleName, global::System.Action<bool> onFinished = null, bool unloadAssetLoader = true)
		{
			if (workingBundleLockStatusMap.ContainsKey(bundleName))
			{
				global::CP.LogUtility.LogError("作業ロック中は処理不可:" + bundleName);
			}
			else
			{
				LockWorkingName(bundleName);
				AssetBundleLoader soundAssetLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(bundleName, null);
				yield return StartCoroutine(soundAssetLoader.WaitForLoadedAssetBundle());
				AssetBundleLoader assetBundleLoader = soundAssetLoader;
				if (assetBundleLoader.AssetBundleLoadState == AssetLoader.LoadState.Error)
				{
					global::CP.LogUtility.LogError("SoundManager LoadSoundBundleAsync Error:" + bundleName);
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(soundAssetLoader);
				}
				else
				{
					assetBundleLoader.AB.LoadAllAssets();
					SoundBundleBuildData buildData = soundAssetLoader.LoadResource<SoundBundleBuildData>("SoundBundleBuildData");
					if (!(buildData == null))
					{
						SoundBundleBuildData soundBundleBuildData = buildData;
						bool result = true;
						if (!string.IsNullOrEmpty(soundBundleBuildData.AcfFile))
						{
							global::UnityEngine.TextAsset acf = soundAssetLoader.LoadResource<global::UnityEngine.TextAsset>(buildData.AcfFile);
							if (acf != null)
							{
								acfMemContainer?.Destroy();
								acfMemContainer = new AcbDataMemoryContainer(acf.bytes);
							}
							else
							{
								global::CP.LogUtility.LogError("ACF loadError:" + buildData.AcfFile);
								result = false;
							}
						}
						LoadAcbFromAssetLoader(bundleName, soundAssetLoader, buildData);
						if (unloadAssetLoader)
						{
							global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(soundAssetLoader);
						}
						UnlockWorkingName(bundleName);
						global::CP.SystemUtility.SafeCallback(onFinished, result);
						loadSoundCoroutine = null;
						yield break;
					}
					global::CP.LogUtility.LogError("buildData not found:" + bundleName);
				}
				UnlockWorkingName(bundleName);
			}
			global::CP.SystemUtility.SafeCallback(onFinished, false);
		}

		public bool LoadSoundBundleRefCount(string bundleName, bool unloadAssetLoader = true)
		{
			if (!soundBundleRefCounter.ContainsKey(bundleName))
			{
				soundBundleRefCounter.Add(bundleName, 0);
			}
			global::System.Collections.Generic.Dictionary<string, int> dictionary = soundBundleRefCounter;
			dictionary[bundleName] += 1;
			if (bundleNameCueSheetMap.ContainsKey(bundleName))
			{
				return true;
			}
			return LoadSoundBundle(bundleName, unloadAssetLoader);
		}

		public void UnloadSoundBundleRefCount(string bundleName)
		{
			if (soundBundleRefCounter.ContainsKey(bundleName))
			{
				global::System.Collections.Generic.Dictionary<string, int> dictionary = soundBundleRefCounter;
				int num = dictionary[bundleName];
				dictionary[bundleName] = num + -1;
				if (num + -1 <= 0)
				{
					UnloadSoundBundle(bundleName);
				}
			}
			else
			{
				global::CP.LogUtility.LogError("参照カウンタを持たない設定のAssetBundleをDisposeしようとしています");
			}
		}

		public bool LoadSoundBundle(string bundleName, bool unloadAssetLoader = true)
		{
			if (!workingBundleLockStatusMap.ContainsKey(bundleName))
			{
				AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(bundleName);
				if (assetBundleLoader != null)
				{
					SoundBundleBuildData soundBundleBuildData = assetBundleLoader.LoadResource<SoundBundleBuildData>("SoundBundleBuildData");
					if (soundBundleBuildData == null)
					{
						global::CP.LogUtility.LogError("buildData not found:" + bundleName);
						return false;
					}
					if (!string.IsNullOrEmpty(soundBundleBuildData.AcfFile))
					{
						global::UnityEngine.TextAsset textAsset = assetBundleLoader.LoadResource<global::UnityEngine.TextAsset>(soundBundleBuildData.AcfFile);
						if (textAsset != null)
						{
							acfMemContainer?.Destroy();
							acfMemContainer = new AcbDataMemoryContainer(textAsset.bytes);
						}
						else
						{
							global::CP.LogUtility.LogError("ACF loadError:" + soundBundleBuildData.AcfFile);
						}
					}
					LoadAcbFromAssetLoader(bundleName, assetBundleLoader, soundBundleBuildData);
					if (unloadAssetLoader)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(assetBundleLoader);
						return true;
					}
					return true;
				}
				global::CP.LogUtility.LogError("SoundManager LoadSoundBundleAsync Error:" + bundleName);
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose((AssetLoader)null, true);
				return false;
			}
			global::CP.LogUtility.LogError("作業ロック中は処理不可:" + bundleName);
			return false;
		}

		public SoundBundleBuildData GetSoundBundleBuildData(string bundleName)
		{
			AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(bundleName);
			if (assetBundleLoader != null)
			{
				return assetBundleLoader.LoadResource<SoundBundleBuildData>("SoundBundleBuildData");
			}
			global::CP.LogUtility.LogError("SoundManager LoadSoundBundleAsync Error:" + bundleName);
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose((AssetLoader)null, true);
			return null;
		}

		private void LoadAcbFromAssetLoader(string bundleName, AssetBundleLoader soundAssetLoader, SoundBundleBuildData buildData)
		{
			SoundBundleData[] acbFiles = buildData.AcbFiles;
			if (acbFiles == null || acbFiles.Length == 0)
			{
				return;
			}
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			SoundBundleData[] acbFiles2 = buildData.AcbFiles;
			if (acbFiles2.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					SoundBundleData soundBundleData = acbFiles2[(nint)num];
					SoundBundleData.FormatType format = soundBundleData.Format;
					global::System.Collections.Generic.Dictionary<string, global::Sekai.SoundManager.AcbDataMemoryContainer> dictionary;
					if (format != SoundBundleData.FormatType.Split)
					{
						if (format != SoundBundleData.FormatType.Normal)
						{
							list.Add(soundBundleData.CueSheetName);
							goto IL_0505;
						}
						global::UnityEngine.TextAsset textAsset = soundAssetLoader.LoadResource<global::UnityEngine.TextAsset>(soundBundleData.AssetBundleFileName);
						if (textAsset == null)
						{
							goto IL_0505;
						}
						if (acbBundleMemoryMap.ContainsKey(soundBundleData.CueSheetName))
						{
						}
						AcbDataMemoryContainer value = new AcbDataMemoryContainer(textAsset.bytes);
						acbBundleMemoryMap.Add(soundBundleData.CueSheetName, value);
						dictionary = acbBundleMemoryMap;
					}
					else
					{
						global::System.Collections.Generic.List<global::UnityEngine.TextAsset> list2 = new global::System.Collections.Generic.List<global::UnityEngine.TextAsset>();
						byte[] array;
						if (soundBundleData.SpilitFileNum >= 1)
						{
							int num3 = 0;
							int num4 = 0;
							int num5;
							while (true)
							{
								global::UnityEngine.TextAsset textAsset2 = soundAssetLoader.LoadResource<global::UnityEngine.TextAsset>(string.Format(soundBundleData.AssetBundleFileName, num3 + 1));
								num5 = textAsset2.bytes.Length;
								list2.Add(textAsset2);
								if (num3 + 1 >= soundBundleData.SpilitFileNum)
								{
									break;
								}
								num3++;
								num4 += num5;
							}
							array = new byte[num4 + num5];
						}
						else
						{
							array = new byte[0];
						}
						global::System.Collections.Generic.List<global::UnityEngine.TextAsset>.Enumerator enumerator = list2.GetEnumerator();
						int num6 = 0;
						try
						{
							while (enumerator.MoveNext())
							{
								global::UnityEngine.TextAsset current = enumerator.Current;
								int num7 = current.bytes.Length;
								global::System.Array.Copy(current.bytes, 0L, array, (uint)num6, num7);
								num6 += num7;
							}
						}
						finally
						{
							enumerator.Dispose();
						}
						if (acbBundleMemoryMap.ContainsKey(soundBundleData.CueSheetName))
						{
						}
						AcbDataMemoryContainer value2 = new AcbDataMemoryContainer(array);
						acbBundleMemoryMap.Add(soundBundleData.CueSheetName, value2);
						int count = list2.Count;
						list2.Clear();
						dictionary = acbBundleMemoryMap;
					}
					string cueSheetName = soundBundleData.CueSheetName;
					list.Add(soundBundleData.CueSheetName);
					IL_0505:
					if (num2 + 1 >= acbFiles2.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			bool flag = bundleNameCueSheetMap.ContainsKey(bundleName);
			global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<string>> dictionary2 = bundleNameCueSheetMap;
			if (flag)
			{
				dictionary2[bundleName] = list;
			}
			else
			{
				dictionary2.Add(bundleName, list);
			}
		}

		public string[] GetCueSheetArray(string bundleName)
		{
			if (bundleNameCueSheetMap.ContainsKey(bundleName))
			{
				return bundleNameCueSheetMap[bundleName].ToArray();
			}
			return null;
		}

		public void AddUnloadIgnoreSoundBundle(string bundleName)
		{
			if (!unloadIgnoreList.Contains(bundleName))
			{
				unloadIgnoreList.Add(bundleName);
			}
		}

		public void RemoveUnloadIgnoreSoundBundle(string bundleName)
		{
			if (unloadIgnoreList.Contains(bundleName))
			{
				unloadIgnoreList.Remove(bundleName);
			}
		}

		public void ClearUnloadIgnoreSoundBundle()
		{
			unloadIgnoreList.Clear();
		}

		public void UnloadSoundBundle(string bundleName, bool unloadAssetLoader, bool unloadLoadedAsset = false)
		{
			if (!unloadIgnoreList.Contains(bundleName))
			{
				UnloadSoundBundle(bundleName);
				if (unloadAssetLoader)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(bundleName, unloadLoadedAsset);
				}
			}
		}

		public void UnloadSoundBundle(string bundleName)
		{
			if (!bundleNameCueSheetMap.ContainsKey(bundleName) || unloadIgnoreList.Contains(bundleName))
			{
				return;
			}
			foreach (string item in bundleNameCueSheetMap[bundleName])
			{
			}
			bool flag = bundleNameCueSheetMap.Remove(bundleName);
		}

		public void UnloadSoundBundleAll()
		{
			string[] array = bundleNameCueSheetMap.Keys.ToArray();
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					UnloadSoundBundle(array[(nint)num], unloadAssetLoader: true);
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
			}
			soundBundleRefCounter.Clear();
		}

		public void UnloadSoundBundle(string bundleName, float delay)
		{
			StartCoroutine(UnloadSoundBundleDelay(bundleName, delay));
		}

		private global::System.Collections.IEnumerator UnloadSoundBundleDelay(string bundleName, float delay)
		{
			yield return StartCoroutine(global::CP.SystemUtility.WaitForSeconds(delay));
			UnloadSoundBundle(bundleName);
		}

		public bool IsLoadedSoundBundle(string bundleName)
		{
			return bundleNameCueSheetMap.ContainsKey(bundleName);
		}

		public long GetCueLength(string cueName)
		{
			object[] array = new object[1];
			if (cueName != null)
			{
				array[0] = cueName;
				global::CP.LogUtility.LogError("該当のCueが存在しません. {0}", array);
				return 0L;
			}
			array[0] = cueName;
			global::CP.LogUtility.LogError("該当のCueが存在しません. {0}", array);
			return 0L;
		}
	}
}
