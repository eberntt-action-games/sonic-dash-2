using System;
using System.Collections.Generic;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Tools;
using UnityEngine;

namespace Foranj.SDK.IAP
{
	public class SpecialOffers : MonoBehaviour
	{
		public static long timeout = -1L;

		public static long offertime = -1L;

		private OfferType Offer;

		public List<OfferType> offers = new List<OfferType>();

		private float _tm = -1f;

		private bool active
		{
			get
			{
				if (Offer == null)
				{
					return false;
				}
				if (offertime < Clocks.time)
				{
					return false;
				}
				if (timeout > Clocks.time)
				{
					return false;
				}
				return true;
			}
		}

		private void Start()
		{
			Player.OnLoaded += OnPlayerLoad;
			Player.OnLevelUp += LevelUp;
			PlayerItems.OnGlobalPurchased = (Action<VirtualGood>)Delegate.Combine(PlayerItems.OnGlobalPurchased, new Action<VirtualGood>(OnGlobalPurchased));
			PlayerData.SerializationSubscribe("offers", Save, Load);
			UIMainInterface.MainInterface.SpecialOfferButton.onClick.AddListener(ShowOffer);
			ReFreshUI();
		}

		private void OnDestroy()
		{
			Player.OnLevelUp -= LevelUp;
			Player.OnLoaded -= OnPlayerLoad;
			PlayerItems.OnGlobalPurchased = (Action<VirtualGood>)Delegate.Remove(PlayerItems.OnGlobalPurchased, new Action<VirtualGood>(OnGlobalPurchased));
			UIMainInterface.MainInterface.SpecialOfferButton.onClick.RemoveAllListeners();
		}

		private void OnGlobalPurchased(VirtualGood pGood)
		{
			if (active && pGood.Equals(Offer.myGood))
			{
				StopOffer();
			}
		}

		private void OnPlayerLoad(Player pPlayer, bool arg2)
		{
			RefreshOffers(pPlayer.IsCurrent());
		}

		public void LevelUp(Player pPlayer)
		{
			RefreshOffers(pPlayer.IsCurrent());
		}

		private void ShowOffer()
		{
			if (active)
			{
				GUIManager.Instance.GetWindow<UISuperOfferInterface>().Show(Offer);
			}
			else
			{
				ReFreshUI();
			}
		}

		private void Update()
		{
			if (_tm > 0f)
			{
				_tm -= Time.deltaTime;
			}
			else if (active)
			{
				_tm = 0.5f;
				if (offertime < Clocks.time)
				{
					StopOffer();
				}
				else
				{
					UIMainInterface.MainInterface.UpdateOfferTime(offertime - Clocks.time);
				}
			}
			else if (timeout > 0)
			{
				_tm = 2f;
				RefreshOffers(Player.Current.IsCurrent());
			}
			else if (timeout > Clocks.time)
			{
				_tm = Clocks.time - timeout;
			}
			else
			{
				_tm = 1000f;
			}
		}

		private void StopOffer()
		{
			if (Offer != null)
			{
				offertime = -1L;
				timeout = Clocks.time + Offer.Cooldown;
				Offer = null;
			}
			ReFreshUI();
			_tm = 0.5f;
		}

		private void RefreshOffers(bool pIsOn)
		{
			if (timeout < Clocks.time && !active && pIsOn)
			{
				int buySum = BankBundles.BuySum;
				int level = Player.Current.level;
				Offer = null;
				for (int i = 0; i < offers.Count; i++)
				{
					Offer = offers[i];
					if (Offer != null && Offer.CheckPays)
					{
						if (buySum < Offer.minPays)
						{
							Offer = null;
							continue;
						}
						if (buySum > Offer.maxPays)
						{
							Offer = null;
							continue;
						}
					}
					if (Offer != null && Offer.LevelStart > level)
					{
						Offer = null;
					}
					else if (Offer != null && timeout > 0 && Clocks.time - Offer.Cooldown < timeout)
					{
						Offer = null;
					}
					else if (Offer != null)
					{
						break;
					}
				}
				if (Offer != null)
				{
					StartOffer(Offer);
				}
			}
			ReFreshUI();
			_tm = 0.5f;
		}

		private void StartOffer(OfferType pOffer)
		{
			if (offertime < Clocks.time)
			{
				offertime = Clocks.time + pOffer.offerTime;
			}
			timeout = -1L;
			ReFreshUI();
		}

		private void ReFreshUI()
		{
			UIMainInterface.MainInterface.RefreshOfferButton(active && Player.Current.IsCurrent());
		}

		private JsonObject Save(Player pPlayer)
		{
			JsonObject jsonObject = null;
			if (pPlayer.IsCurrent())
			{
				jsonObject = new JsonObject();
				if (timeout > 0)
				{
					jsonObject.Add("to", timeout);
				}
				if (offertime > 0)
				{
					jsonObject.Add("ot", offertime);
				}
			}
			return jsonObject;
		}

		private void Load(Player pPlayer, JsonObject _data)
		{
			if (!pPlayer.IsCurrent())
			{
				return;
			}
			if (_data == null)
			{
				offertime = -1L;
				timeout = -1L;
			}
			else
			{
				if (_data.ContainsKey("ot"))
				{
					offertime = _data.Get("ot", 0L);
				}
				else
				{
					offertime = -1L;
				}
				if (_data.ContainsKey("to"))
				{
					timeout = _data.Get("to", 0L);
				}
				else
				{
					timeout = -1L;
				}
			}
			RefreshOffers(true);
		}
	}
}
