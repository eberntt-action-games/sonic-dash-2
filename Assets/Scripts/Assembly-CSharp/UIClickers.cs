using System.Collections.Generic;
using Foranj.SDK;
using UnityEngine;

public class UIClickers : UIProduceInterface
{
	protected override void InitReciept(List<ItemCraftData> _reciept)
	{
		base.getRecieptItems.Clear();
		SetAxis(_reciept.Count > 2);
		int num = -1;
		foreach (ItemCraftData item in _reciept)
		{
			DragItemPrefab component = RecieptItems.getElement(++num, true).GetComponent<DragItemPrefab>();
			Sprite sawingIcon = GetSawingIcon(base.target);
			if (item.Components.Count > 0 && _reciept.Count == 1)
			{
				Sprite sprite = ((item.Components.Count <= 0) ? item.Item.Data.icon : item.Components[0].Data.icon);
				int num2 = ((item.Components.Count <= 0) ? item.Item.id : item.Components[0].id);
				component.Init(sawingIcon ?? sprite, base.target.EntityData.Category, item.Components[0].Count, Player.Current.Items.ItemCount(num2), num2, true);
			}
			else
			{
				Sprite icon = item.Item.Data.icon;
				int id = item.Item.id;
				component.Init(sawingIcon ?? icon, base.target.EntityData.Category, Player.Current.Items.ItemCount(id), id);
			}
		}
	}
}
