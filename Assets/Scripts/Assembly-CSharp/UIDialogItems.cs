using System;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine.UI;

public class UIDialogItems : UIDialogPart
{
	public Text Message;

	public GUIList Items;

	public override void Init(UIDialog _owmer, UIDialog.Data _data, ref Action _onClosed)
	{
		UIDialog.ItemList itemList = (UIDialog.ItemList)_data;
		UIDialog.ItemListBuy itemListBuy = itemList as UIDialog.ItemListBuy;
		Message.gameObject.SetActive(!string.IsNullOrEmpty(itemList.Message));
		Message.text = itemList.Message;
		Items.Clear();
		if (itemList.Items == null)
		{
			return;
		}
		foreach (Item item in itemList.Items)
		{
			if (itemListBuy != null)
			{
				BuyItemPrefab elem = Items.GetItem<BuyItemPrefab>();
				elem.Init(item, delegate
				{
					elem.Init(item, null, StatisticTag.RECIPE, AreaManager.instance.gameObject);
				}, StatisticTag.RECIPE, AreaManager.instance.gameObject);
			}
			else
			{
				Items.GetItem<ItemPrefab>().Init(item.id, item.Count.ToString());
			}
		}
	}
}
