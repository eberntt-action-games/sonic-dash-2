using System;
using Foranj.SDK.Items;
using UnityEngine;

[Serializable]
public class DropSetting
{
	[Serializable]
	public class ItemDropSetting
	{
		public Item Item;

		public byte Chance = 1;

		[NonSerialized]
		public int ChanceSum;
	}

	public enum DropMode
	{
		Override = 0,
		Merge = 1,
		DropBoth = 2
	}

	[Range(0f, 100f)]
	public byte Chance;

	public ItemDropSetting[] Items;

	public bool UseDefaults = true;

	public bool CustomChance;

	public string Key = string.Empty;

	[Tooltip("Override: Уникальные списки предметов будут замещать собой общий список.Merge: Списки будут совмещены.DropBoth: Выпадение общих и уникальных предметов будут рассчитываться отдельно, и могут выпасть сразу оба.")]
	public DropMode Mode;

	[SerializeField]
	private string name;

	private int chanceSum = -1;

	public string Name
	{
		get
		{
			if (string.IsNullOrEmpty(name))
			{
				return Key;
			}
			return name;
		}
		set
		{
			name = value;
		}
	}

	public int ChanceSum
	{
		get
		{
			if (chanceSum >= 0)
			{
				return chanceSum;
			}
			chanceSum = 0;
			for (int i = 0; i < Items.Length; i++)
			{
				chanceSum += Items[i].Chance;
			}
			return chanceSum;
		}
		private set
		{
			chanceSum = value;
		}
	}

	public DropSetting()
	{
		Chance = 100;
		Items = new ItemDropSetting[0];
	}

	public DropSetting(string _key)
		: this()
	{
		Key = _key;
	}

	public void Init(byte _defaultChance)
	{
		if (!CustomChance)
		{
			Chance = _defaultChance;
		}
		ChanceSum = 0;
		for (int i = 0; i < Items.Length; i++)
		{
			ChanceSum += Items[i].Chance;
			Items[i].ChanceSum = ChanceSum;
		}
	}

	public Item GetRandomItem()
	{
		int num = UnityEngine.Random.Range(0, ChanceSum + 1);
		for (int i = 0; i < Items.Length; i++)
		{
			if (Items[i].ChanceSum >= num)
			{
				return Items[i].Item;
			}
		}
		return null;
	}

	public Item[] GetAllItems()
	{
		Item[] array = new Item[Items.Length];
		for (int i = 0; i < Items.Length; i++)
		{
			array[i] = Items[i].Item;
		}
		return array;
	}

	public bool Contains(ItemData _item)
	{
		ItemDropSetting[] items = Items;
		foreach (ItemDropSetting itemDropSetting in items)
		{
			if (itemDropSetting.Item.Data == _item)
			{
				return true;
			}
		}
		return false;
	}
}
