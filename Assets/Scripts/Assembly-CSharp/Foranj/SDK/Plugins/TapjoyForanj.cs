using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK.IAP;
using Foranj.SDK.Items;
using Foranj.SDK.Tools;
using TapjoyUnity;
using UnityEngine;

namespace Foranj.SDK.Plugins
{
	public class TapjoyForanj : MonoBehaviour
	{
		[NonSerialized]
		public bool isConnected;

		private static bool isLegal = true;

		private static float timer = 180f;

		private static float deltatime = 180f;

		private static bool bannerShowed;

		private static float checkTimer;

		private long lastTimeAdd;

		private static TJPlacement place;

		private static TJPlacement banner;

		public static bool OffersCached
		{
			get
			{
				if (place == null)
				{
					return false;
				}
				return place.IsContentReady();
			}
		}

		private void Awake()
		{
			isLegal = NativeTools.isLegal;
			Tapjoy.OnConnectSuccess += HandleConnectSuccess;
			Tapjoy.OnConnectFailure += HandleConnectFailure;
			Tapjoy.OnGetCurrencyBalanceResponse += OnGetCurrencyBalanceResponseHandler;
			Tapjoy.OnGetCurrencyBalanceResponseFailure += OnGetCurrencyBalanceResponseFailureHandler;
			Tapjoy.OnEarnedCurrency += OnGetCurrencyEarnedHandler;
			Player.OnAfterLoaded += OnGameLoaded;
			Player.OnLevelUp += OnLevelUp;
			if (Tapjoy.IsConnected)
			{
				HandleConnectSuccess();
			}
		}

		private void OnLevelUp(Player pPlayer)
		{
			Tapjoy.SetUserLevel(Player.Current.level);
		}

		private void OnGameLoaded(Player pPlayer, bool firstLoad)
		{
			if (pPlayer.IsCurrent())
			{
				Tapjoy.SetUserLevel(Player.Current.level);
			}
		}

		private void OnDestroy()
		{
			Tapjoy.OnConnectSuccess -= HandleConnectSuccess;
			Tapjoy.OnConnectFailure -= HandleConnectFailure;
			Tapjoy.OnGetCurrencyBalanceResponse -= OnGetCurrencyBalanceResponseHandler;
			Tapjoy.OnGetCurrencyBalanceResponseFailure -= OnGetCurrencyBalanceResponseFailureHandler;
			Tapjoy.OnEarnedCurrency -= OnGetCurrencyEarnedHandler;
		}

		private void Update()
		{
			if (bannerShowed)
			{
				checkTimer -= Time.deltaTime;
				if (checkTimer < 0f)
				{
					checkTimer = 5f;
					Tapjoy.GetCurrencyBalance();
				}
			}
			if (timer < -15f)
			{
				return;
			}
			timer -= Time.deltaTime;
			if (timer < 0f && timer > -10f)
			{
				if ((string.IsNullOrEmpty(BankBundles.Buyed()) || !isLegal) && Player.Current.level >= 5)
				{
					ShowBanner();
				}
				else
				{
					timer = -15f;
				}
			}
		}

		public static void ShowBanner()
		{
			Player.Current.Save(true);
			timer = deltatime;
			if (isLegal)
			{
				timer *= 2f;
			}
			if (banner != null)
			{
				if (banner.IsContentReady())
				{
					banner.ShowContent();
					bannerShowed = true;
				}
				else
				{
					banner.RequestContent();
				}
			}
		}

		public static void ShowOffers()
		{
			if (place == null)
			{
				SoaringText.instance.Init(Language.Get("no_internet"));
			}
			else if (place.IsContentReady())
			{
				place.ShowContent();
				place.RequestContent();
				bannerShowed = true;
			}
			else
			{
				place.RequestContent();
			}
		}

		private void OnApplicationPause(bool p)
		{
			if (!p)
			{
				StopAllCoroutines();
				StartCoroutine(lateAsk());
				if (place != null && !place.IsContentReady())
				{
					place.RequestContent();
				}
			}
		}

		private IEnumerator lateAsk()
		{
			yield return new WaitForSeconds(2f);
			Tapjoy.GetCurrencyBalance();
		}

		private void addItems(int balance)
		{
			if (Clocks.time - lastTimeAdd < 5)
			{
				StopAllCoroutines();
				StartCoroutine(lateAsk());
				return;
			}
			lastTimeAdd = Clocks.time;
			Tapjoy.SpendCurrency(balance);
			UIDialog.Show("FB_FRIENDLY".Localize(), new UIDialog.ItemList(new List<Item>
			{
				new Item(ItemDatabase.instance.bankCurrencyId, balance)
			}), new UIDialog.ButtonConfirm(delegate
			{
				Player.Current.Items.AddItem(ItemDatabase.instance.bankCurrencyId, balance, base.gameObject, StatisticTag.PROMO, ProcessMethod.NoCheck);
			}, true));
			bannerShowed = false;
		}

		private void OnGetCurrencyEarnedHandler(string currencyName, int balance)
		{
			if (balance > 0)
			{
				addItems(balance);
			}
		}

		private void OnGetCurrencyBalanceResponseHandler(string currencyName, int balance)
		{
			if (balance > 0)
			{
				addItems(balance);
			}
		}

		private void OnGetCurrencyBalanceResponseFailureHandler(string errorMessage)
		{
		}

		public void HandleConnectSuccess()
		{
			Tapjoy.GetCurrencyBalance();
			isConnected = true;
			banner = TJPlacement.CreatePlacement((!isLegal) ? "Com video" : "Banner");
			banner.RequestContent();
			place = TJPlacement.CreatePlacement("Default");
			place.RequestContent();
			ShowBanner();
		}

		public void HandleConnectFailure()
		{
		}

		public void HandleViewWillOpen(int viewType)
		{
		}

		public void HandleViewDidOpen(int viewType)
		{
		}

		public void HandleViewWillClose(int viewType)
		{
		}

		public void HandleViewDidClose(int viewType)
		{
			Tapjoy.GetCurrencyBalance();
		}
	}
}
