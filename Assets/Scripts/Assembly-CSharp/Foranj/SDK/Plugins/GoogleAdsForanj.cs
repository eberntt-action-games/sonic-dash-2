using System;
using System.Collections;
using Foranj.SDK.Config;
using Foranj.SDK.Tools;
using GoogleMobileAds.Api;
using UnityEngine;

namespace Foranj.SDK.Plugins
{
	public class GoogleAdsForanj : AdsForanj
	{
		private static onAdsShowComplete OnAdsShowComplete;

		private RewardBasedVideoAd rewardBasedVideo;

		private static long lastShow;

		private static int _currentPoolSize;

		private static int currentPoolSize
		{
			get
			{
				int val = _currentPoolSize + Mathf.FloorToInt((float)(Clocks.time - lastShow) / (float)AdsForanj.instance.CoolDownTime);
				return Math.Min(val, AdsForanj.instance.poolSize);
			}
			set
			{
				_currentPoolSize = value;
				long num = (Clocks.time - lastShow) % AdsForanj.instance.CoolDownTime;
				lastShow = Clocks.time - num;
			}
		}

		private void Awake()
		{
			if (AdsForanj.instance != null)
			{
				UnityEngine.Object.Destroy(this);
			}
			else
			{
				AdsForanj.instance = this;
			}
		}

		private void Start()
		{
			MobileAds.Initialize(BundleManager.GoogleAdsID);
			SubscribeEvents();
			StartCoroutine(RequestRewardBasedVideo());
		}

		private void OnApplicationPause(bool p)
		{
			if (p)
			{
				Serialize();
			}
		}

		private void OnDestroy()
		{
			unSubscibeEvents();
		}

		private void SubscribeEvents()
		{
			rewardBasedVideo = RewardBasedVideoAd.Instance;
			rewardBasedVideo.OnAdLoaded += HandleRewardBasedVideoLoaded;
			rewardBasedVideo.OnAdFailedToLoad += HandleRewardBasedVideoFailedToLoad;
			rewardBasedVideo.OnAdOpening += HandleRewardBasedVideoOpened;
			rewardBasedVideo.OnAdStarted += HandleRewardBasedVideoStarted;
			rewardBasedVideo.OnAdRewarded += HandleRewardBasedVideoRewarded;
			rewardBasedVideo.OnAdClosed += HandleRewardBasedVideoClosed;
			rewardBasedVideo.OnAdLeavingApplication += HandleRewardBasedVideoLeftApplication;
		}

		private void unSubscibeEvents()
		{
			rewardBasedVideo.OnAdLoaded -= HandleRewardBasedVideoLoaded;
			rewardBasedVideo.OnAdFailedToLoad -= HandleRewardBasedVideoFailedToLoad;
			rewardBasedVideo.OnAdOpening -= HandleRewardBasedVideoOpened;
			rewardBasedVideo.OnAdStarted -= HandleRewardBasedVideoStarted;
			rewardBasedVideo.OnAdRewarded -= HandleRewardBasedVideoRewarded;
			rewardBasedVideo.OnAdClosed -= HandleRewardBasedVideoClosed;
			rewardBasedVideo.OnAdLeavingApplication -= HandleRewardBasedVideoLeftApplication;
		}

		private IEnumerator RequestRewardBasedVideo()
		{
			yield return new WaitForSeconds(5f);
			rewardBasedVideo.LoadAd(CreateAdRequest(), BundleManager.GoogleAdUnitId);
		}

		private AdRequest CreateAdRequest()
		{
			AdRequest.Builder builder = new AdRequest.Builder();
			string[] adsKeywords = BundleManager.AdsKeywords;
			if (adsKeywords != null)
			{
				for (int num = adsKeywords.Length - 1; num >= 0; num--)
				{
					builder.Keywords.Add(adsKeywords[num]);
				}
			}
			return builder.Build();
		}

		protected override bool rewardVideoReady()
		{
			if (AdsForanj.instance == null)
			{
				return false;
			}
			if (Player.Current == null)
			{
				return false;
			}
			if (!Player.Active.IsCurrent())
			{
				return false;
			}
			if (Player.Current.level < 5)
			{
				return false;
			}
			if (!rewardBasedVideo.IsLoaded())
			{
				return false;
			}
			if (currentPoolSize <= 0)
			{
				return false;
			}
			return true;
		}

		protected override void showRewardVideo(onAdsShowComplete pOnAdsShowComplete)
		{
			if (rewardBasedVideo.IsLoaded())
			{
				OnAdsShowComplete = pOnAdsShowComplete;
				rewardBasedVideo.Show();
			}
			else
			{
				HandleShowResult(false);
			}
		}

		private void HandleShowResult(bool isOk)
		{
			if (isOk)
			{
				currentPoolSize--;
			}
			if (OnAdsShowComplete != null)
			{
				OnAdsShowComplete(isOk);
			}
			OnAdsShowComplete = null;
			StopAllCoroutines();
			StartCoroutine(RequestRewardBasedVideo());
		}

		private void HandleRewardBasedVideoLoaded(object sender, EventArgs args)
		{
		}

		private void HandleRewardBasedVideoFailedToLoad(object sender, AdFailedToLoadEventArgs args)
		{
			HandleShowResult(false);
		}

		private void HandleRewardBasedVideoOpened(object sender, EventArgs args)
		{
		}

		private void HandleRewardBasedVideoStarted(object sender, EventArgs args)
		{
		}

		private void HandleRewardBasedVideoClosed(object sender, EventArgs args)
		{
			HandleShowResult(false);
		}

		private void HandleRewardBasedVideoRewarded(object sender, Reward args)
		{
			HandleShowResult(true);
		}

		private void HandleRewardBasedVideoLeftApplication(object sender, EventArgs args)
		{
			HandleShowResult(false);
		}

		private void Serialize()
		{
			JsonObject jsonObject = new JsonObject();
			jsonObject.Add("last", lastShow);
			jsonObject.Add("pool", _currentPoolSize);
			PlayerPrefs.SetString("ads", jsonObject.ToJson());
			PlayerPrefs.Save();
		}

		private void Deserialize()
		{
			lastShow = Clocks.time;
			_currentPoolSize = poolSize;
			try
			{
				string text = ((!PlayerPrefs.HasKey("ads")) ? string.Empty : PlayerPrefs.GetString("ads"));
				if (!string.IsNullOrEmpty(text))
				{
					JsonObject jsonObject = JsonObject.FromJson(text);
					if (jsonObject != null && jsonObject.ContainsKey("last"))
					{
						lastShow = jsonObject.Get("last", Clocks.time);
					}
					_currentPoolSize = jsonObject.Get("pool", poolSize);
				}
			}
			catch
			{
			}
			currentPoolSize = currentPoolSize;
		}
	}
}
