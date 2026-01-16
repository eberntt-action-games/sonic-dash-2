using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FestivalSellBoxItem : GUIItem, IPointerClickHandler, IEventSystemHandler
{
	[SerializeField]
	private Text priceText;

	[SerializeField]
	private Text itemCountText;

	[SerializeField]
	private Image itemIcon;

	[SerializeField]
	private Image okIcon;

	private EntityTrader.ItemFlagged _myItem;

	public UINewFestivalInterface Owner;

	public void ShowEmpty(Sprite itemSprite)
	{
		priceText.transform.parent.gameObject.SetActive(false);
		itemIcon.sprite = itemSprite;
		itemIcon.material = Materials.Get(MaterialType.Grayscale);
		okIcon.enabled = true;
		itemCountText.enabled = false;
		_myItem = null;
	}

	public void ShowItem(EntityTrader.ItemFlagged item)
	{
		if (item.IsBought)
		{
			ShowEmpty(item.Data.icon);
			return;
		}
		priceText.transform.parent.gameObject.SetActive(true);
		priceText.text = Owner.Trader.GetBuyPrice(item).Count.ToString();
		itemIcon.material = null;
		itemIcon.sprite = item.Data.icon;
		okIcon.enabled = false;
		_myItem = item;
		itemCountText.enabled = true;
		itemCountText.text = "x" + item.Count;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!(_myItem == null) && Owner.Trader.Buy(_myItem))
		{
			ShowEmpty(_myItem.Data.icon);
		}
	}
}
