using System;
using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;
using UnityEngine.UI;

public class UISaleItem : WindowBase
{
	[SerializeField]
	private Button saleButton;

	[SerializeField]
	private Image itemImage;

	[SerializeField]
	private Text itemForLoadText;

	[SerializeField]
	private Text priceText;

	[SerializeField]
	private Button upButton;

	[SerializeField]
	private Button downButton;

	[SerializeField]
	private Button closeButton;

	public static UISaleItem Instance;

	private Item selectedItem;

	private EntityData selectedEntity;

	private int entityCount;

	protected override void Awake()
	{
		Instance = this;
		base.Awake();
	}

	public override void OnOpen()
	{
		saleButton.onClick.AddListener(SaleItem);
		upButton.onClick.AddListener(Up);
		downButton.onClick.AddListener(Down);
		closeButton.onClick.AddListener(delegate
		{
			Close();
		});
	}

	public override void OnClose()
	{
		saleButton.onClick.RemoveAllListeners();
		upButton.onClick.RemoveAllListeners();
		downButton.onClick.RemoveAllListeners();
		closeButton.onClick.RemoveAllListeners();
		GUIManager.Instance.GetWindow<UINewStorage>().Open();
	}

	public void Init(Item item)
	{
		itemImage.sprite = item.Data.icon;
		double num = Player.Current.Items.ItemCount(item.id);
		double num2 = ((num != 1.0) ? Math.Truncate(num / 2.0) : 1.0);
		itemForLoadText.text = string.Format("{0}/{1}", num2, num);
		priceText.text = (num2 * (double)item.Data.BasicPrice).ToString();
		selectedEntity = null;
		selectedItem = item;
		selectedItem.Count = (int)num2;
	}

	public void Init(EntityData entity)
	{
		selectedEntity = entity;
		selectedItem = null;
		itemImage.sprite = entity.icon;
		double num = Player.Current.Entities.GetEntitiesInStorage(entity.id).Count;
		double num2 = 1.0;
		itemForLoadText.text = string.Format("{0}/{1}", num2, num);
		priceText.text = GetEntityPriceCoin().ToString();
		selectedItem = null;
		selectedEntity = entity;
		entityCount = 1;
	}

	private void Up()
	{
		if (selectedItem != null)
		{
			if ((int)selectedItem.Count < Player.Current.Items.ItemCount(selectedItem.id))
			{
				++selectedItem.Count;
				itemForLoadText.text = string.Format("{0}/{1}", selectedItem.Count, Player.Current.Items.ItemCount(selectedItem.id));
				priceText.text = ((int)selectedItem.Count * selectedItem.Data.BasicPrice).ToString();
			}
		}
		else if (selectedEntity != null)
		{
			int count = Player.Current.Entities.GetEntitiesInStorage(selectedEntity.id).Count;
			if (entityCount < count)
			{
				entityCount++;
				itemForLoadText.text = string.Format("{0}/{1}", entityCount, count);
				priceText.text = GetEntityPriceCoin().ToString();
			}
		}
	}

	private void Down()
	{
		if (selectedItem != null)
		{
			if ((int)selectedItem.Count > 1)
			{
				--selectedItem.Count;
				itemForLoadText.text = string.Format("{0}/{1}", selectedItem.Count, Player.Current.Items.ItemCount(selectedItem.id));
				priceText.text = ((int)selectedItem.Count * selectedItem.Data.BasicPrice).ToString();
			}
		}
		else if (selectedEntity != null)
		{
			int count = Player.Current.Entities.GetEntitiesInStorage(selectedEntity.id).Count;
			if (entityCount > 1)
			{
				entityCount--;
				itemForLoadText.text = string.Format("{0}/{1}", entityCount, count);
				priceText.text = GetEntityPriceCoin().ToString();
			}
		}
	}

	private int GetEntityPriceCoin()
	{
		if (selectedEntity == null)
		{
			return 0;
		}
		Item item = selectedEntity.SellPrice(Player.Active);
		if (item.id == Player.Current.Items.Coins.id)
		{
			return (int)Math.Round((double)(int)item.Count * 0.5);
		}
		return (int)Math.Round((double)(item.Data.BasicPrice * (int)item.Count) * 0.5);
	}

	private void SaleItem()
	{
		if (selectedItem != null)
		{
			Player.Current.Items.RemoveItem(selectedItem, base.gameObject, StatisticTag.SALE);
			Player.Current.Items.AddItem(Player.Current.Items.Coins.id, (int)selectedItem.Count * selectedItem.Data.BasicPrice, base.gameObject, StatisticTag.SALE);
		}
		else if (selectedEntity != null)
		{
			for (int i = 0; i < entityCount; i++)
			{
				Player.Current.Entities.RemoveEntityFromStorage(selectedEntity);
			}
			Player.Current.Items.AddItem(Player.Current.Items.Coins.id, entityCount * GetEntityPriceCoin(), base.gameObject, StatisticTag.SALE);
		}
		Close();
	}
}
