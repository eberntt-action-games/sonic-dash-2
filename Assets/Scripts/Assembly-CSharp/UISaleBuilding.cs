using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Fences;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Road;
using UnityEngine;
using UnityEngine.UI;

public class UISaleBuilding : UIMoveBuildingsInStorage
{
	[SerializeField]
	protected Button closeButton;

	[SerializeField]
	protected Image priceIcon;

	[SerializeField]
	protected Text priceText;

	private Item priceItem;

	[SerializeField]
	protected Image houseIcon;

	public new static void Show(EntityBase entity)
	{
		GUIManager.Instance.GetWindow<UISaleBuilding>().Init(entity);
	}

	public override void Init(EntityBase entity)
	{
		if (entity.EntityData.Category == EntityCategory.Factory || entity.EntityData.Category == EntityCategory.Farm || entity.EntityData.Category == EntityCategory.House)
		{
			Path.Instance.CancelChanges();
		}
		Item item = null;
		if (entity.EntityData.Category == EntityCategory.House && HouseFenceBuilder.Instance.FenceExists(entity.ID))
		{
			HouseFenceBuilder.Instance.ReBuild(entity.ID);
			item = HouseFenceBuilder.Instance.GetFencePrice(entity.ID);
		}
		Item item2 = entity.EntityData.SellPrice();
		int id = Player.Current.Items.Coins.id;
		priceItem = ((item2.id == id) ? new Item(id, (int)((float)(int)item2.Count * 0.75f)) : new Item(id, (int)((float)(item2.Data.BasicPrice * (int)item2.Count) * 0.75f)));
		if (item != null)
		{
			priceItem += ((item.id == id) ? new Item(id, (int)((float)(int)item.Count * 0.75f)) : new Item(id, (int)((float)(item.Data.BasicPrice * (int)item.Count) * 0.75f)));
		}
		priceIcon.sprite = priceItem.Data.icon;
		priceText.text = priceItem.Count.ToString();
		houseIcon.sprite = entity.EntityData.icon;
		base.Init(entity);
	}

	public override void OkButtonClick(EntityBase entity)
	{
		Close();
		StartCoroutine(UIMainInterface.MainInterface.ResetObject());
		if (entity.EntityData.Category == EntityCategory.House)
		{
			HouseFenceBuilder.Instance.DeleteFence(entity.ID);
		}
		Player.Current.Entities.SaleEntity(entity, priceItem);
	}

	public override void OnOpen()
	{
		closeButton.onClick.AddListener(delegate
		{
			Close();
		});
		base.OnOpen();
	}

	public override void OnClose()
	{
		closeButton.onClick.RemoveAllListeners();
		base.OnClose();
	}
}
