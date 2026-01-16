using System;
using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.UI;

public class UILoadGoods : MonoBehaviour
{
	[SerializeField]
	private Button sendOrder;

	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private Image itemImage;

	[SerializeField]
	private Text itemLoadProgressText;

	[SerializeField]
	private Text itemNameText;

	[SerializeField]
	private Text priceText;

	[SerializeField]
	private Button upButton;

	[SerializeField]
	private Button downButton;

	[SerializeField]
	private MainSlider progressBar;

	private Item itemTarget;

	private ItemData itemSelected;

	private int currentCount;

	private int currentMax;

	private Action onSelected;

	private Action onCanceled;

	private Func<ItemData, int> itemLimiter;

	private Func<Item, Item> priceCalculator;

	private Func<ItemData, Item, int> loadedCount;

	public static UILoadGoods Instance;

	private void AcceptItem()
	{
		itemTarget.Data = itemSelected;
		itemTarget.Count = Mathf.Clamp(currentCount, 0, currentMax);
		onSelected.Execute();
		onSelected = null;
		onCanceled = null;
		Close();
	}

	private void Up()
	{
		if (currentCount < currentMax)
		{
			currentCount++;
			SetProgress();
		}
	}

	private void Down()
	{
		if (currentCount > 0)
		{
			currentCount--;
			SetProgress();
		}
	}

	private int DefaultItemLimiter(ItemData _item)
	{
		return 999;
	}

	private Item DefaultPriceCalculator(Item _item)
	{
		if (_item == null || _item.Data == null)
		{
			return new Item(null, 0);
		}
		return new Item(ItemDatabase.instance.basicCurrency, _item.Data.BasicPrice * (int)_item.Count);
	}

	private int LoadedCountDefault(ItemData _item, Item _itemIgnored)
	{
		return 0;
	}

	public void Init(Item _item, Action _onSelected, Action _onCanceled = null, Func<ItemData, int> _itemLimiter = null, Func<Item, Item> _priceCalculator = null, Func<ItemData, Item, int> _loadedCount = null)
	{
		itemTarget = _item;
		onSelected = _onSelected;
		onCanceled = _onCanceled;
		itemLimiter = _itemLimiter ?? new Func<ItemData, int>(DefaultItemLimiter);
		priceCalculator = _priceCalculator ?? new Func<Item, Item>(DefaultPriceCalculator);
		loadedCount = _loadedCount ?? new Func<ItemData, Item, int>(LoadedCountDefault);
		currentCount = _item.Count;
		SelectItem(_item.Data);
	}

	private void SetProgress()
	{
		if (itemSelected != null)
		{
			progressBar.SetAnimated((currentMax <= 0) ? 0f : ((float)currentCount / (float)currentMax), 1f, Easing.easeOutBounce);
			itemLoadProgressText.text = currentCount + "/" + currentMax;
			priceText.text = ((currentCount <= 0) ? "0" : priceCalculator(new Item(itemSelected, currentCount)).Count.ToString());
		}
		else
		{
			progressBar.value = 0f;
			itemLoadProgressText.text = "0/0";
			priceText.text = "0";
		}
	}

	public void SelectItem(ItemData _item)
	{
		if (itemTarget == null)
		{
			return;
		}
		bool flag = itemSelected != _item;
		itemSelected = _item;
		if (itemSelected == null)
		{
			itemImage.enabled = false;
			itemNameText.text = string.Empty;
			currentCount = 0;
			currentMax = 0;
			SetProgress();
			return;
		}
		int num = Player.Current.Items.ItemCount(itemSelected.id);
		int num2 = loadedCount(itemSelected, itemTarget);
		if (flag)
		{
			itemNameText.text = itemSelected.name.CapitalLocalize();
			itemImage.enabled = true;
			itemImage.sprite = itemSelected.icon;
			currentMax = Math.Min(itemLimiter(itemSelected), num - num2);
			currentCount = ((currentMax > 0) ? Mathf.Max(1, currentCount) : 0);
		}
		SetProgress();
	}

	private void Awake()
	{
		Instance = this;
		sendOrder.onClick.AddListener(AcceptItem);
		upButton.onClick.AddListener(Up);
		downButton.onClick.AddListener(Down);
		UINewStorage window = GUIManager.Instance.GetWindow<UINewStorage>();
		window.OnThisClosed += OnStorageClosed;
	}

	private void OnStorageClosed()
	{
		itemSelected = null;
		itemTarget = null;
		onCanceled.Execute();
		onSelected = null;
		onCanceled = null;
		itemLimiter = null;
		priceCalculator = null;
		loadedCount = null;
	}

	private void Close()
	{
		closeButton.onClick.Invoke();
	}
}
