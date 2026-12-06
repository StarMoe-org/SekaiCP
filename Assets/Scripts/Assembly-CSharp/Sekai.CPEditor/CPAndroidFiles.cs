using System;
using System.IO;
using UnityEngine;

namespace Sekai.CPEditor
{
	/// <summary>
	/// CP's files on Android, where an app cannot open a folder for the user (Plugins/Android/CPAndroidFiles.java):
	/// imports come in through the system file picker; from Android 10 exports go to the shared Download/SekaiCP
	/// folder and card pictures to the gallery (Pictures/SekaiCP); Android 9 and older keep both in the app's folder.
	/// In the browser the same calls use the page: the browser's file chooser brings files in, exports and pictures
	/// leave as downloads. Elsewhere <see cref="Active"/> is false and the folders open in the file manager as before.
	/// </summary>
	internal static class CPAndroidFiles
	{
		public const string ExportFolder = "Download/SekaiCP";
		public const string PictureFolder = "Pictures/SekaiCP";

#if UNITY_ANDROID && !UNITY_EDITOR
		private static AndroidJavaClass java;
		private static int sdk;

		public static bool Active => true;

		/// <summary>Exports and pictures go to the shared folders (Android 10+).</summary>
		public static bool Shared
		{
			get
			{
				if (sdk == 0)
				{
					using (var version = new AndroidJavaClass("android.os.Build$VERSION")) sdk = version.GetStatic<int>("SDK_INT");
				}
				return sdk >= 29;
			}
		}

		private static AndroidJavaClass Java => java ?? (java = new AndroidJavaClass("com.resekai.customprofile.CPAndroidFiles"));

		private static AndroidJavaObject Activity()
		{
			using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer")) return player.GetStatic<AndroidJavaObject>("currentActivity");
		}

		/// <summary>Moves a file written in the app's folder into a shared folder; returns where it is now.</summary>
		public static string Publish(string path, string folder, string mime)
		{
			string shown;
			using (AndroidJavaObject activity = Activity()) shown = Java.CallStatic<string>("publish", activity, path, folder, mime);
			if (shown == null) return path;
			File.Delete(path);
			return shown;
		}

		/// <summary>Opens the system file picker; the chosen file is copied into folder (see <see cref="TakePicked"/>).</summary>
		public static void Pick(string folder)
		{
			Directory.CreateDirectory(folder);
			using (AndroidJavaObject activity = Activity()) Java.CallStatic("pick", activity, folder);
		}

		/// <summary>The picker's answer once: null while it is open, "" when cancelled, the copied file, or "!" + an error.</summary>
		public static string TakePicked() => Java.CallStatic<string>("takePicked");
#elif UNITY_WEBGL && !UNITY_EDITOR
		private static string pickFolder;

		public static bool Active => true;

		public static bool Shared => true;

		/// <summary>Hands the file to the browser as a download; the page keeps no copy.</summary>
		public static string Publish(string path, string folder, string mime)
		{
			string name = Path.GetFileName(path);
			ReSekai.ReSekaiWeb.Download(name, File.ReadAllBytes(path), mime);
			File.Delete(path);
			return name + "（浏览器下载）";
		}

		public static void Pick(string folder)
		{
			Directory.CreateDirectory(folder);
			pickFolder = folder;
			ReSekai.ReSekaiWeb.Pick(string.Empty);
		}

		public static string TakePicked()
		{
			(string name, byte[] data)? picked = ReSekai.ReSekaiWeb.TakePicked();
			if (picked == null) return null;
			if (picked.Value.data == null) return string.Empty;
			try
			{
				string path = Path.Combine(pickFolder, Path.GetFileName(picked.Value.name));
				File.WriteAllBytes(path, picked.Value.data);
				ReSekai.ReSekaiWeb.SyncFiles();
				return path;
			}
			catch (Exception ex)
			{
				return "!" + ex.Message;
			}
		}
#else
		public static bool Active => false;

		public static bool Shared => false;

		public static string Publish(string path, string folder, string mime) => path;

		public static void Pick(string folder) => throw new PlatformNotSupportedException();

		public static string TakePicked() => null;
#endif
	}
}
