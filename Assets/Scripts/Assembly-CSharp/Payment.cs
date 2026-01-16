using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Quests;
using Foranj.SDK.SocialPlatforms;
using UnityEngine;

public static class Payment
{
	private static Coroutine payment;

	public static bool DidPaid { get; private set; }

	public static void DoPay()
	{
		DidPaid = true;
		if (payment != null)
		{
			Player.Current.StopCoroutine(payment);
		}
		payment = Player.Current.StartCoroutine(PayTimeout());
	}

	private static IEnumerator PayTimeout()
	{
		yield return new WaitForSeconds(0.5f);
		DidPaid = false;
		payment = null;
	}

	public static void Pay(Item item, StatisticTag pStatisticTag, Action payAcceptedFunc, Action payDeclinedFunc, GameObject obj, IFriendHelpTarget helpTarget = null, RequestState _requestState = RequestState.None, QuestInfo pQuest = null)
	{
		PlayerItems items = Player.Current.Items;
		if (item.id == items.Gems.id)
		{
			List<Item> list = new List<Item>();
			list.Add(item);
			List<Item> itemList = list;
			if (Player.Current.Items.CanRemoveItems(itemList))
			{
				Player.Current.Items.RemoveItems(itemList, obj, pStatisticTag);
				DoPay();
				if (payAcceptedFunc != null)
				{
					payAcceptedFunc();
				}
			}
			else
			{
				UIBank.ShowPage(Player.Current.Items.Gems.id, pStatisticTag);
				if (payDeclinedFunc != null)
				{
					payDeclinedFunc();
				}
			}
		}
		else
		{
			List<Item> list = new List<Item>();
			list.Add(item);
			List<Item> price = list;
			Pay(price, pStatisticTag, payAcceptedFunc, payDeclinedFunc, obj, helpTarget, _requestState, pQuest);
		}
	}

	public static void Pay(IList<Item> price, StatisticTag pStatisticTag, Action payAcceptedFunc, Action payDeclinedFunc, GameObject obj, IFriendHelpTarget helpTarget = null, RequestState _requestState = RequestState.None, QuestInfo pQuest = null)
	{
		if (price.Count == 1)
		{
			Item item = price[0];
			PlayerItems items = Player.Current.Items;
			if (item.id == items.Gems.id)
			{
				List<Item> list = new List<Item>();
				list.Add(item);
				List<Item> itemList = list;
				if (Player.Current.Items.CanRemoveItems(itemList))
				{
					Player.Current.Items.RemoveItems(itemList, obj, pStatisticTag);
					DoPay();
					if (payAcceptedFunc != null)
					{
						payAcceptedFunc();
					}
				}
				else
				{
					UIBank.ShowPage(Player.Current.Items.Gems.id, pStatisticTag);
					if (payDeclinedFunc != null)
					{
						payDeclinedFunc();
					}
				}
				return;
			}
		}
		List<Item> resourceShortage = GetResourceShortage(price);
		if (resourceShortage.Count == 0)
		{
			Player.Current.Items.RemoveItems(price, obj, pStatisticTag);
			if (payAcceptedFunc != null)
			{
				payAcceptedFunc();
			}
			return;
		}
		bool flag = false;
		foreach (Item item2 in resourceShortage)
		{
			if (item2.id == Player.Current.Items.Coins.id)
			{
				flag = true;
			}
		}
		if (flag)
		{
			UIBank.ShowPage(Player.Current.Items.Coins.id, pStatisticTag);
			if (payDeclinedFunc != null)
			{
				payDeclinedFunc();
			}
		}
		else
		{
			Item gemPrice = new Item(Item.GemId, GetHardPrice(resourceShortage));
			GUIManager.Instance.CloseAllWindows();
			ShowBuyDialog(resourceShortage, delegate
			{
				TryPay(price, gemPrice, pStatisticTag, payAcceptedFunc, payDeclinedFunc, obj);
			}, payDeclinedFunc, gemPrice);
		}
	}

	private static void TryPay(IList<Item> _items, Item _price, StatisticTag _statisticTag, Action _payAcceptedFunc, Action _payDeclinedFunc, GameObject _obj)
	{
		if (Player.Current.Items.CanRemoveItem(_price))
		{
			DidPaid = true;
			Player.Current.Items.RemoveItem(_price, _obj, _statisticTag);
			foreach (Item _item in _items)
			{
				int count = Mathf.Min(Player.Current.Items.ItemCount(_item.id), _item.Count);
				Player.Current.Items.RemoveItem(_item.id, count, _obj, _statisticTag);
			}
			_payAcceptedFunc.Execute();
		}
		else
		{
			UIBank.ShowPage(Item.GemId, _statisticTag);
			_payDeclinedFunc.Execute();
		}
	}

	public static void PurchaseShortage(List<Item> items, StatisticTag pStatisticTag, Action payAcceptedFunc, Action payDeclinedFunc, GameObject obj)
	{
		List<Item> shortage = GetResourceShortage(items);
		if (shortage.Count == 0)
		{
			if (payAcceptedFunc != null)
			{
				payAcceptedFunc();
			}
			return;
		}
		Item gemPrice = new Item(Item.GemId, GetHardPrice(shortage));
		GUIManager.Instance.CloseAllWindows();
		ShowBuyDialog(shortage, delegate
		{
			TryPurchaseShortage(shortage, gemPrice, pStatisticTag, payAcceptedFunc, payDeclinedFunc, obj);
		}, payDeclinedFunc, gemPrice);
	}

	private static void TryPurchaseShortage(IList<Item> _shortage, Item _price, StatisticTag _statisticTag, Action _payAcceptedFunc, Action _payDeclinedFunc, GameObject _obj)
	{
		if (Player.Current.Items.CanRemoveItem(_price))
		{
			DidPaid = true;
			Player.Current.Items.RemoveItem(_price, _obj, _statisticTag);
			Player.Current.Items.AddItems(_shortage, null, _statisticTag, ProcessMethod.NoCheck, DisplayType.Hidden);
			_payAcceptedFunc.Execute();
		}
		else
		{
			UIBank.ShowPage(Item.GemId, _statisticTag);
			_payDeclinedFunc.Execute();
		}
	}

	private static List<Item> GetResourceShortage(IList<Item> price)
	{
		List<Item> list = new List<Item>();
		IEnumerator<Item> enumerator = price.GetEnumerator();
		while (enumerator.MoveNext())
		{
			int num = (int)enumerator.Current.Count - Player.Current.Items.ItemCount(enumerator.Current.id);
			if (num > 0)
			{
				list.Add(new Item(enumerator.Current.id, num));
			}
		}
		return list;
	}

	public static int GetHardPrice(List<Item> items)
	{
		int num = 0;
		List<Item>.Enumerator enumerator = items.GetEnumerator();
		while (enumerator.MoveNext())
		{
			num += GetHardPrice(enumerator.Current);
		}
		return num;
	}

	public static int GetHardPrice(Item item)
	{
		if (item == null || item.Data == null)
		{
			return 0;
		}
		int b = 0;
		if ((int)item.Category > 1)
		{
			b = item.Count;
		}
		return Mathf.Max(GamePricing.CoinPrice((int)item.Count * item.Data.BasicPrice), b);
	}

	public static int GetShortageHardPrice(List<Item> items)
	{
		List<Item> resourceShortage = GetResourceShortage(items);
		return GetHardPrice(resourceShortage);
	}

	private static void RemoveItems(IList<Item> items, GameObject pObj, StatisticTag pStatisticTag)
	{
		IEnumerator<Item> enumerator = items.GetEnumerator();
		while (enumerator.MoveNext())
		{
			int num = (int)enumerator.Current.Count - Player.Current.Items.ItemCount(enumerator.Current.id);
			Player.Current.Items.RemoveItems((num > 0) ? new List<Item>
			{
				new Item(enumerator.Current.id, Player.Current.Items.ItemCount(enumerator.Current.id))
			} : new List<Item>
			{
				new Item(enumerator.Current.id, enumerator.Current.Count)
			}, pObj, pStatisticTag);
		}
	}

	private static void ShowBuyDialog(List<Item> _items, Action _onAccept, Action _onDecline, Item _price)
	{
		Item item = _items.Find((Item it) => it.Category != ItemCategory.Currency);
		if (item != null)
		{
			UIDialog.Show(Language.Get("paypopup_title"), _onDecline, new UIDialog.ItemList(_items), new UIDialog.VideoButton(new Item(item.id, 1)), new UIDialog.ButtonDefault(Language.Get("paypopup_button"), _onAccept, false, _price));
		}
		else
		{
			UIDialog.Show(Language.Get("paypopup_title"), _onDecline, new UIDialog.ItemList(_items), new UIDialog.ButtonDefault(Language.Get("paypopup_button"), _onAccept, false, _price));
		}
	}
}
