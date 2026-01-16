using System;
using System.Collections.Generic;
using Foranj.SDK.Items;
using UnityEngine;

[Serializable]
public class EntityBuildData
{
	public int level = 1;

	[SerializeField]
	[DatabaseEntryFilter("currency")]
	private ItemData _itemType;

	public List<Item> FinalizePrice;

	public int price;

	public int expOnBuild;

	public int time;

	public int maxSelfCount = -1;

	public EntityData Parent;

	public int minParentCount;

	public int PopulationRequired;

	public ItemData itemType
	{
		get
		{
			if (_itemType == null)
			{
				List<DatabaseEntry> byCategory = ItemDatabase.instance.GetByCategory(1);
				if (byCategory.Count > 0)
				{
					_itemType = (ItemData)byCategory[0];
				}
			}
			return _itemType;
		}
		set
		{
			_itemType = value;
		}
	}

	public Item Item
	{
		get
		{
			return new Item(itemType, price);
		}
	}

	public EntityBuildData Clone()
	{
		return (EntityBuildData)MemberwiseClone();
	}
}
