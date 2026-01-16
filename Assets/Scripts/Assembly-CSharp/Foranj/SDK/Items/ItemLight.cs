using System;
using System.Collections.Generic;

namespace Foranj.SDK.Items
{
	[Serializable]
	public class ItemLight
	{
		private Item asItem;

		public int id;

		public int Count;

		public Item AsItem
		{
			get
			{
				return asItem ?? (asItem = new Item(id, Count));
			}
		}

		public ItemData Data
		{
			get
			{
				return (!(AsItem != null)) ? null : AsItem.Data;
			}
		}

		public static implicit operator Item(ItemLight _item)
		{
			if (_item == null)
			{
				return null;
			}
			return _item.AsItem;
		}

		public static Item[] AsItems(IList<ItemLight> _items)
		{
			Item[] array = new Item[_items.Count];
			for (int num = _items.Count - 1; num >= 0; num--)
			{
				array[num] = _items[num].AsItem;
			}
			return array;
		}
	}
}
