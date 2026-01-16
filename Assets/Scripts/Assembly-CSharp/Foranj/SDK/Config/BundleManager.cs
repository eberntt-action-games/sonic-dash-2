using System;
using System.Collections.Generic;
using Foranj.SDK.Tools;
using UnityEngine;

namespace Foranj.SDK.Config
{
	public class BundleManager : MonoBehaviour, ISerializationCallbackReceiver
	{
		[Serializable]
		public class BundleDataSpecs
		{
			[Header("Store")]
			public string bundle;

			public PlatformTypes platform;

			public string publicMarketKey;

			public string MarketAppID;

			[Header("GoogleADS")]
			public string GoogleAdsID;

			public string GoogleAdUnitId;

			[Tooltip("Ключевые слова через пробел")]
			public string AdsKeywords;
		}

		public List<BundleDataSpecs> bundleList = new List<BundleDataSpecs>();

		[SerializeField]
		[Header("Globals")]
		protected string helpEmail;

		[SerializeField]
		[Header("Facebook")]
		protected string facebookLink;

		[SerializeField]
		protected string facebookID;

		private static BundleManager _instance;

		public static PlatformTypes platform
		{
			get
			{
				if (instance == null)
				{
					Debug.LogError("Possible wrong platform");
					return PlatformTypes.ANDROID;
				}
				return CurrentBundle.platform;
			}
		}

		public static BundleManager instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = (BundleManager)UnityEngine.Object.FindObjectOfType(typeof(BundleManager));
				}
				return _instance;
			}
			private set
			{
				_instance = value;
			}
		}

		private static BundleDataSpecs currentBundle
		{
			get
			{
				return findBundle(CurrentBundle.identifier);
			}
		}

		public static bool isAmazon
		{
			get
			{
				BundleDataSpecs bundleDataSpecs = currentBundle;
				return bundleDataSpecs != null && bundleDataSpecs.platform == PlatformTypes.AMAZON;
			}
		}

		public static string publicMarketKey
		{
			get
			{
				BundleDataSpecs bundleDataSpecs = currentBundle;
				return (bundleDataSpecs != null) ? bundleDataSpecs.publicMarketKey : string.Empty;
			}
		}

		public static string forumLink
		{
			get
			{
				return (!(instance == null)) ? instance.facebookLink : string.Empty;
			}
		}

		public static string forumLinkShort
		{
			get
			{
				return (!(instance == null)) ? instance.facebookID : string.Empty;
			}
		}

		public static string MarketAppID
		{
			get
			{
				BundleDataSpecs bundleDataSpecs = currentBundle;
				return (bundleDataSpecs != null) ? bundleDataSpecs.MarketAppID : string.Empty;
			}
		}

		public static string GoogleAdsID
		{
			get
			{
				BundleDataSpecs bundleDataSpecs = currentBundle;
				return (bundleDataSpecs != null) ? bundleDataSpecs.GoogleAdsID : string.Empty;
			}
		}

		public static string GoogleAdUnitId
		{
			get
			{
				BundleDataSpecs bundleDataSpecs = currentBundle;
				return (bundleDataSpecs != null) ? bundleDataSpecs.GoogleAdUnitId : string.Empty;
			}
		}

		public static string[] AdsKeywords
		{
			get
			{
				BundleDataSpecs bundleDataSpecs = currentBundle;
				return (bundleDataSpecs != null) ? bundleDataSpecs.AdsKeywords.Split(' ') : null;
			}
		}

		public static string HelpEmail
		{
			get
			{
				return instance.helpEmail;
			}
		}

		public void OnAfterDeserialize()
		{
			if (_instance == null)
			{
				_instance = this;
			}
		}

		public void OnBeforeSerialize()
		{
		}

		private void Awake()
		{
			if (_instance == null)
			{
				_instance = this;
			}
		}

		private void Start()
		{
			if (!NativeTools.isLegal)
			{
				Debug.Log(CurrentBundle.fullInfo);
			}
		}

		private static BundleDataSpecs findBundle(string pName)
		{
			return instance.bundleList.Find((BundleDataSpecs b) => b.bundle == CurrentBundle.identifier && b.platform == platform);
		}

		public static bool isValidID(string bundleID)
		{
			return instance != null && findBundle(bundleID) != null;
		}

		public static string AppLink()
		{
			if (isAmazon)
			{
				return "amzn://apps/android?p=" + CurrentBundle.identifier;
			}
			return "market://details?id=" + CurrentBundle.identifier;
		}
	}
}
