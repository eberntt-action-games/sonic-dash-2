using Foranj.SDK.IAP;
using Foranj.SDK.SocialPlatforms;
using Foranj.SDK.Tools;
using UnityEngine;
using UnityEngine.Purchasing;

namespace Foranj.SDK.Config
{
	public static class CurrentBundle
	{
		public static int revision;

		private static PlatformTypes _platform;

		public static string version
		{
			get
			{
				return Application.version;
			}
		}

		public static string identifier
		{
			get
			{
				return Application.identifier;
			}
		}

		public static string name
		{
			get
			{
				return Application.productName;
			}
		}

		public static string fullInfo
		{
			get
			{
				string text = string.Empty;
				string[] buildTags = Application.GetBuildTags();
				foreach (string text2 in buildTags)
				{
					text = text + text2 + ";";
				}
				return string.Format("device: {0} {1} {2} proc: {11} \r\nlang: device:{12} game:{18}\r\nmemory: base {3} video {4} \r\nproc: {6} MHz os: {5}\r\nbundle: {8} v.{14}({22}) for {21} u{13}\r\ninst: {9} - {10}  {24}\r\nUDID: {23} \r\nIMEI: {16}  \r\nFBID: {17} IAP: amo: {19} pcs:{20}\r\n", SystemInfo.deviceModel, SystemInfo.deviceName, SystemInfo.deviceType.ToString(), SystemInfo.systemMemorySize, SystemInfo.graphicsMemorySize, SystemInfo.operatingSystem, SystemInfo.processorFrequency, Application.buildGUID, identifier, Application.installerName, Application.installMode.ToString(), SystemInfo.processorType.ToString(), Application.systemLanguage, Application.unityVersion, Application.version, text, NativeTools.IMEI, (!string.IsNullOrEmpty(SocialManager.id)) ? SocialManager.id : "n/c", Language.CurrentLanguage.ToString(), BankBundles.BuySum, BankBundles.BuyCount, platform.ToString(), revision, SystemInfo.deviceUniqueIdentifier, Application.identifier);
			}
		}

		public static PlatformTypes platform
		{
			get
			{
				if (_platform.Equals(PlatformTypes.NONE))
				{
					StandardPurchasingModule standardPurchasingModule = StandardPurchasingModule.Instance();
					_platform = (PlatformTypes)standardPurchasingModule.appStore;
				}
				return _platform;
			}
			set
			{
				_platform = value;
			}
		}
	}
}
