using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Tools;
using UnityEngine;
using UnityEngine.UI;

public class UINewFestivalInterface : WindowBase
{
	private enum Mode
	{
		Buy = 0,
		Sell = 1
	}

	[Header("Locale")]
	[SerializeField]
	private Text title;

	[SerializeField]
	private Text header;

	[SerializeField]
	private Text bottomMessage;

	[SerializeField]
	private Text bottomSubmessage;

	[Header("Button")]
	[SerializeField]
	private Button actionButton;

	[SerializeField]
	private Text buttonText;

	[SerializeField]
	private GameObject buttonItemPanel;

	[SerializeField]
	private Text buttonIconCount;

	[Header("Lists")]
	[SerializeField]
	private GUIList itemList;

	[SerializeField]
	private GroupLayoutPool tabs;

	[SerializeField]
	private Sprite[] tabImages = new Sprite[Enum.GetNames(typeof(Mode)).Length];

	public static UINewFestivalInterface Instance;

	private Mode mode;

	private Item[] exportItemArray = new Item[0];

	[NonSerialized]
	public EntityTrader Trader;

	private List<Item> exportItemList
	{
		get
		{
			List<Item> list = new List<Item>();
			Item[] array = exportItemArray;
			foreach (Item item in array)
			{
				if (item != null)
				{
					list.Add(item);
				}
			}
			return list;
		}
	}

	public void AddItem(Item item, int index)
	{
		if (item != null && (int)item.Count == 0)
		{
			item = null;
		}
		exportItemArray[index] = item;
		Open(Trader);
	}

	public bool IsOneInList(Item pItem)
	{
		int num = 0;
		Item[] array = exportItemArray;
		foreach (Item item in array)
		{
			if (item != null && pItem.id == item.id)
			{
				num++;
			}
		}
		return num == 1;
	}

	public int ItemInListCount(ItemData pItem, Item _expection = null)
	{
		int num = 0;
		Item[] array = exportItemArray;
		foreach (Item item in array)
		{
			if (item != null && pItem.id == item.id && !object.ReferenceEquals(item, _expection))
			{
				num += (int)item.Count;
			}
		}
		return num;
	}

	public int ItemInListCount(int _position, Item pItem, int _default = 0)
	{
		if (exportItemArray.IsInRange(_position) && exportItemArray[_position].id == pItem.id)
		{
			return exportItemArray[_position].Count;
		}
		return 0;
	}

	public override bool Open(EntityBase _entity)
	{
		Trader = _entity as EntityTrader;
		if (Trader == null)
		{
			return false;
		}
		if (Trader.IsAvailable)
		{
			if (Open() || base.IsOpened)
			{
				Refresh();
				return true;
			}
		}
		else
		{
			GUIElement<WindowBase>.GetElement<UIProgressInterface>().Open(Clocks.ToTime(Trader.NextAvailable), Trader.NextAvailableDuration, Trader.EntityData.name.CapitalLocalize(), delegate
			{
				Trader.SellSpeedup();
				Open(Trader);
			}, Trader.SellSpeedupPrice);
		}
		return false;
	}

	public IEnumerator RefreshImport(int closestHour)
	{
		WaitForSeconds sec = new WaitForSeconds(1f);
		while (true)
		{
			int nextHour = Clocks.GetClosestHour(Trader.RestockHours);
			DateTime nextTime = default(DateTime);
			nextTime = ((nextHour <= DateTime.Now.Hour) ? new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day + 1, nextHour, 0, 0) : new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, nextHour, 0, 0));
			bottomSubmessage.text = Clocks.SecToTime((float)(nextTime - DateTime.Now).TotalSeconds);
			buttonIconCount.text = Trader.BuySpeedupPrice().ToString();
			if (Player.Current.IsTimeReachedNow(closestHour))
			{
				yield return sec;
				Refresh();
			}
			yield return sec;
		}
	}

	public IEnumerator RefreshExport(long _targetTime)
	{
		WaitForSeconds sec = new WaitForSeconds(1f);
		while (Clocks.time < _targetTime)
		{
			bottomSubmessage.text = Clocks.SecToTime(_targetTime - Clocks.time);
			buttonIconCount.text = Trader.SellSpeedupPrice().ToString();
			yield return sec;
		}
		yield return null;
		Refresh();
	}

	public void Refresh()
	{
		StopAllCoroutines();
		itemList.Clear();
		switch (mode)
		{
		case Mode.Buy:
			foreach (EntityTrader.ItemFlagged item in Trader.Items)
			{
				itemList.GetItem<FestivalBoxItem>().ShowBuy(item);
			}
			itemList.GetItem<FestivalBoxItem>().ShowSlotBuy(false);
			actionButton.gameObject.SetActive(true);
			title.text = "traderBuyTitle".Localize();
			header.text = "traderBuyHeader".Localize();
			bottomMessage.text = "traderBuyBottom".Localize();
			buttonText.text = "traderBuySpeedup".Localize();
			buttonItemPanel.SetActive(true);
			StartCoroutine(RefreshImport(Clocks.GetClosestHour(Trader.RestockHours)));
			break;
		case Mode.Sell:
			if (Trader.IsAvailable)
			{
				int num = 0;
				if (Trader.Reward != null && Trader.Reward.Count > 0)
				{
					foreach (Item item2 in Trader.Reward)
					{
						FestivalBoxItem festivalBoxItem = (FestivalBoxItem)itemList.getElement(num);
						festivalBoxItem.ShowCoin(item2);
						num++;
					}
				}
				Array.Resize(ref exportItemArray, Trader.MaxSellItems);
				for (int i = num; i < exportItemArray.Length; i++)
				{
					int id = ((!(exportItemArray[i] == null)) ? exportItemArray[i].id : (-1));
					int num2 = Player.Current.Items.ItemCount(id);
					FestivalBoxItem festivalBoxItem2 = (FestivalBoxItem)itemList.getElement(i);
					if (exportItemArray[i] == null || num2 <= 0)
					{
						festivalBoxItem2.ShowEmpty();
						exportItemArray[i] = null;
						continue;
					}
					if ((int)exportItemArray[i].Count > num2)
					{
						exportItemArray[i].Count = num2;
					}
					festivalBoxItem2.ShowLoaded(exportItemArray[i]);
				}
				itemList.GetItem<FestivalBoxItem>().ShowSlotBuy(true);
			}
			title.text = "traderSellTitle".Localize();
			header.text = "traderSellHeader".Localize();
			if (!Trader.IsAvailable)
			{
				buttonText.text = "traderSellSpeedup".Localize();
				bottomMessage.text = "traderSellBottom".Localize();
				actionButton.gameObject.SetActive(true);
				buttonItemPanel.SetActive(true);
				StartCoroutine(RefreshExport(Clocks.ToTime(Trader.NextAvailable)));
				break;
			}
			buttonItemPanel.SetActive(false);
			if (exportItemList.Count > 0)
			{
				actionButton.gameObject.SetActive(true);
				buttonText.text = "traderDoSell".Localize();
				bottomMessage.text = "traderSellTime".Localize();
				bottomSubmessage.text = Clocks.SecToTime(Trader.GetWaitTime(exportItemList));
			}
			else
			{
				actionButton.gameObject.SetActive(false);
				bottomMessage.text = "traderSellEmpty".Localize();
				bottomSubmessage.text = string.Empty;
			}
			break;
		}
	}

	private void DoAction()
	{
		switch (mode)
		{
		case Mode.Buy:
			Trader.BuySpeedup();
			Refresh();
			break;
		case Mode.Sell:
			if (Trader.IsAvailable)
			{
				List<Item> list = exportItemList;
				if (list.Count > 0 && Trader.Sell(list))
				{
					exportItemArray = new Item[0];
					Close();
				}
			}
			else
			{
				Trader.SellSpeedup();
				Close();
			}
			break;
		}
	}

	public override void OnOpen()
	{
		Player.Current.Items.ItemsUpdatedEvent += ItemUpdate;
		TabItem.onClick = (Action<int>)Delegate.Combine(TabItem.onClick, new Action<int>(OnTabClicked));
		RefreshTabs();
	}

	public override void OnClose()
	{
		StopAllCoroutines();
		Player.Current.Items.ItemsUpdatedEvent -= ItemUpdate;
		TabItem.onClick = (Action<int>)Delegate.Remove(TabItem.onClick, new Action<int>(OnTabClicked));
	}

	private void ItemUpdate(int pId, int removedCount, StatisticTag pStatisticTag)
	{
		if (removedCount >= 0)
		{
			return;
		}
		int num = -1 * removedCount;
		for (int i = 0; i < exportItemArray.Length; i++)
		{
			Item item = exportItemArray[i];
			if (item != null && item.id == pId && num > 0)
			{
				if ((int)item.Count > num)
				{
					int num2 = item.Count;
					Item item2 = new Item(item.id, num2 - num);
					exportItemArray[i] = item2;
					num -= num2;
				}
				else
				{
					num -= (int)item.Count;
					exportItemArray[i] = null;
				}
			}
		}
	}

	private void OnTabClicked(int _i)
	{
		if (mode != (Mode)_i)
		{
			mode = (Mode)_i;
			RefreshTabs();
			Refresh();
		}
	}

	private void RefreshTabs()
	{
		int num = (int)mode;
		for (int i = 0; i < 2; i++)
		{
			TabItem component = tabs.getElement(i).GetComponent<TabItem>();
			component.Reset(i == num);
		}
	}

	protected override void Awake()
	{
		Instance = this;
		base.Awake();
		actionButton.onClick.AddListener(DoAction);
	}

	private void Start()
	{
		for (int i = 0; i < 2; i++)
		{
			TabItem component = tabs.getElement(i, true, false).GetComponent<TabItem>();
			component.gameObject.SetActive(true);
			component.Init(tabImages.Get(i), "tab", mode == (Mode)i, i);
		}
	}
}
