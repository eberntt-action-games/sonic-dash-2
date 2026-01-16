using Foranj.SDK;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FestivalBoxItem : GUIItem, IPointerClickHandler, IEventSystemHandler
{
	private enum Mode
	{
		Empty = 0,
		Selected = 1,
		Buy = 2,
		Sold = 3,
		Slot = 4
	}

	[SerializeField]
	private Text priceText;

	[SerializeField]
	private Text countText;

	[SerializeField]
	private Image itemIcon;

	[SerializeField]
	private Button unloadButton;

	[SerializeField]
	private EntityModeSwitcher modeSwitcher;

	[SerializeField]
	private Text slotBuyPrice;

	private Mode _currentMode;

	private Item _myItem;

	public UINewFestivalInterface Owner;

	private Mode currentMode
	{
		get
		{
			return _currentMode;
		}
		set
		{
			_currentMode = value;
			modeSwitcher.Mode = (int)value;
		}
	}

	private void Awake()
	{
		unloadButton.onClick.AddListener(DoUnload);
	}

	private void DoUnload()
	{
		ShowEmpty();
		Owner.AddItem(null, index);
	}

	public void ShowEmpty()
	{
		_myItem = null;
		currentMode = Mode.Empty;
		priceText.text = "???";
	}

	public void ShowLoaded(Item _item)
	{
		currentMode = Mode.Selected;
		_myItem = _item;
		itemIcon.sprite = _item.Data.icon;
		priceText.text = Owner.Trader.GetSellPrice(_item).Count.ToString();
		countText.text = _item.Count.ToString();
	}

	public void ShowBuy(EntityTrader.ItemFlagged _item)
	{
		_myItem = _item;
		currentMode = ((!_item.IsBought) ? Mode.Buy : Mode.Sold);
		itemIcon.sprite = _item.Data.icon;
		countText.text = _item.Count.ToString();
		priceText.text = Owner.Trader.GetBuyPrice(_item).Count.ToString();
	}

	public void ShowSlotBuy(bool _isSellSlot)
	{
		currentMode = Mode.Slot;
		_myItem = ((!_isSellSlot) ? new EntityTrader.ItemFlagged(0, 0) : new Item());
		slotBuyPrice.text = ((!_isSellSlot) ? Owner.Trader.GetBuySlotPrice() : Owner.Trader.GetSellSlotPrice()).Count.ToString();
	}

	public void ShowCoin(Item _item)
	{
		ShowLoaded(_item);
		unloadButton.gameObject.SetActive(false);
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		OnTap();
	}

	public void OnTap()
	{
		switch (currentMode)
		{
		case Mode.Selected:
			if (_myItem.id == Player.Current.Items.Coins.id)
			{
				Owner.Trader.GetReward(_myItem);
				ShowEmpty();
			}
			else
			{
				UINewStorage.GetItem(_myItem, AcceptItem, null, ItemLimiter, GetPrice, LoadedCount);
			}
			break;
		case Mode.Empty:
			_myItem = new Item(null, 0);
			UINewStorage.GetItem(_myItem, AcceptItem, null, ItemLimiter, GetPrice, LoadedCount);
			break;
		case Mode.Buy:
		{
			EntityTrader.ItemFlagged item = (EntityTrader.ItemFlagged)_myItem;
			if (Owner.Trader.Buy(item))
			{
				ShowBuy(item);
			}
			break;
		}
		case Mode.Slot:
			if (_myItem is EntityTrader.ItemFlagged)
			{
				Owner.Trader.BuyStockSlot();
			}
			else
			{
				Owner.Trader.BuySellSlot();
			}
			Owner.Refresh();
			break;
		case Mode.Sold:
			break;
		}
	}

	private int LoadedCount(ItemData _itemData, Item _expeption)
	{
		return Owner.ItemInListCount(_itemData, _expeption);
	}

	private Item GetPrice(Item _item)
	{
		return Owner.Trader.GetSellPrice(_item);
	}

	private int ItemLimiter(ItemData _itemData)
	{
		return Owner.Trader.GetMaxBuyCount(_itemData);
	}

	private void AcceptItem()
	{
		Owner.AddItem(_myItem, index);
		AudioController.Play("BoxPut");
	}
}
