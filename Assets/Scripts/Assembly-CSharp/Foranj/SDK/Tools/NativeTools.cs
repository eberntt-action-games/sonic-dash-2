using System;
using Foranj.SDK.Config;
using UnityEngine;

namespace Foranj.SDK.Tools
{
	public static class NativeTools
	{
		private static string _imei;

		private static string _installerid = "-";

		public static string IMEI
		{
			get
			{
				if (string.IsNullOrEmpty(_imei))
				{
					AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
					AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
					AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getContentResolver", new object[0]);
					AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("android.provider.Settings$Secure");
					_imei = androidJavaClass2.CallStatic<string>("getString", new object[2] { androidJavaObject2, "android_id" });
				}
				return _imei;
			}
		}

		public static string InstallerId
		{
			get
			{
				if (_installerid.Equals("-"))
				{
					try
					{
						AndroidJNI.AttachCurrentThread();
						using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
						{
							using (AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity"))
							{
								using (AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getPackageManager", new object[0]))
								{
									_installerid = androidJavaObject2.Call<string>("getInstallerPackageName", new object[1] { CurrentBundle.identifier });
									AndroidJavaObject androidJavaObject3 = androidJavaObject2.Call<AndroidJavaObject>("getPackageInfo", new object[2]
									{
										CurrentBundle.identifier,
										0
									});
									int revision = androidJavaObject3.Get<int>("versionCode");
									CurrentBundle.revision = revision;
								}
							}
						}
						if (string.IsNullOrEmpty(_installerid) || _installerid.Equals("com.huluxia.gametools") || _installerid.Equals(CurrentBundle.identifier))
						{
							_installerid = "!";
						}
					}
					catch (Exception ex)
					{
						_installerid = "err";
						Debug.LogError(ex.Message);
					}
				}
				return _installerid;
			}
		}

		public static bool isLegal
		{
			get
			{
				return !InstallerId.Equals("!");
			}
		}

		public static void OpenURL(string pUrl)
		{
			Application.OpenURL(pUrl);
		}

		public static void QuitApplication()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
			androidJavaObject.Call<bool>("moveTaskToBack", new object[1] { true });
		}

		private static string getVal(string pPlace, string pVal)
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				string result = "unknown";
				try
				{
					AndroidJavaObject androidJavaObject = new AndroidJavaObject(pPlace);
					result = androidJavaObject.GetStatic<string>(pVal);
				}
				catch
				{
					Debug.Log("err while get " + pPlace + " " + pVal);
				}
				return result;
			}
			return string.Empty;
		}

		private static string getInt(string pPlace, string pVal)
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				long num = 0L;
				try
				{
					AndroidJavaObject androidJavaObject = new AndroidJavaObject(pPlace);
					return androidJavaObject.GetStatic<long>(pVal).ToString();
				}
				catch
				{
					Debug.Log("err while get " + pPlace + " " + pVal);
					return "unknown";
				}
			}
			return string.Empty;
		}

		private static string getVersion()
		{
			string[] array = SystemInfo.operatingSystem.Split('/');
			if (array.Length > 0)
			{
				string[] array2 = array[0].Split(' ');
				string[] array3 = array2;
				foreach (string text in array3)
				{
					bool flag = true;
					string text2 = text;
					foreach (char c in text2)
					{
						if ((c < '0' || c > '9') && c != '.')
						{
							flag = false;
						}
					}
					if (flag)
					{
						return text;
					}
				}
			}
			return SystemInfo.operatingSystem;
		}

		private static string getNumVersion()
		{
			string[] array = SystemInfo.operatingSystem.Split(' ');
			string[] array2 = array;
			foreach (string text in array2)
			{
				string[] array3 = text.Split('-');
				if (array3.Length == 2 && array3[0] == "API")
				{
					return array3[1];
				}
			}
			return SystemInfo.operatingSystem;
		}
	}
}
