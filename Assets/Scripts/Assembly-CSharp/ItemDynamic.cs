using System;
using System.Collections.Generic;
using Foranj.SDK.Items;

[Serializable]
public class ItemDynamic
{
	private Item asItem;

	public int id;

	public Expression Count = new Expression("1");

	public ItemData Data
	{
		get
		{
			return ItemDatabase.instance[id];
		}
	}

	public Item AsItem(params Expression.Arg[] _arguments)
	{
		return new Item(id, Count.EvaluateToInt(_arguments));
	}

	public static Item[] AsItems(IList<ItemDynamic> _items, params Expression.Arg[] _arguments)
	{
		Item[] array = new Item[_items.Count];
		for (int num = _items.Count - 1; num >= 0; num--)
		{
			array[num] = _items[num].AsItem(_arguments);
		}
		return array;
	}
}
