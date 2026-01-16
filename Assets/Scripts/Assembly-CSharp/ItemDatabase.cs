using System;
using System.Collections.Generic;
using Foranj.SDK.Items;
using UnityEngine;

[ExecuteInEditMode]
public class ItemDatabase : Database
{
	[Serializable]
	public class CategorySettings
	{
		public ItemCategory category;

		public bool craftProduct;

		public bool craftComponent;

		public DisplayType DropEffect;

		public List<ScriptableObject> Components = new List<ScriptableObject>();
	}

	public string[] Tags = new string[1];

	public List<CategorySettings> categorySettings = new List<CategorySettings>();

	public ItemData basicCurrency;

	public ItemData bankCurrency;

	public ItemData exp;

	public int maxComponents;

	private List<ItemData> nullResult = new List<ItemData>(0);

	private readonly Dictionary<int, List<ItemData>> tag2Items = new Dictionary<int, List<ItemData>>();

	public int basicCurrencyId
	{
		get
		{
			return (!(basicCurrency != null)) ? (-1) : basicCurrency.id;
		}
		private set
		{
			basicCurrency = this[value];
		}
	}

	public int bankCurrencyId
	{
		get
		{
			return (!(bankCurrency != null)) ? (-1) : bankCurrency.id;
		}
		private set
		{
			bankCurrency = this[value];
		}
	}

	public int expId
	{
		get
		{
			return (!(exp != null)) ? (-1) : exp.id;
		}
		private set
		{
			exp = this[value];
		}
	}

	public float SoftToHard
	{
		get
		{
			return 1f / (float)bankCurrency.BasicPrice;
		}
	}

	public int HardToSoft
	{
		get
		{
			return bankCurrency.BasicPrice;
		}
	}

	public new ItemData this[int id]
	{
		get
		{
			return (ItemData)base[id];
		}
	}

	public ItemData this[string _name]
	{
		get
		{
			return (ItemData)entries.Find((DatabaseEntry t) => t.name == _name);
		}
	}

	public static ItemDatabase instance
	{
		get
		{
			return DataManager.items;
		}
	}

	public List<DatabaseEntry> getByCategory(ItemCategory cat)
	{
		return entries.FindAll((DatabaseEntry e) => (e as ItemData).Category == cat);
	}

	public List<DatabaseEntry> getByCategory(List<ItemCategory> cat)
	{
		return entries.FindAll((DatabaseEntry e) => cat.Contains((e as ItemData).Category));
	}

	public List<ItemData> GetByTag(int _tagMask)
	{
		if (_tagMask == 0)
		{
			return nullResult;
		}
		_tagMask &= ~(-1 << Tags.Length);
		List<ItemData> value;
		if (tag2Items.TryGetValue(_tagMask, out value))
		{
			return value;
		}
		value = new List<ItemData>();
		foreach (ItemData entry in entries)
		{
			if ((entry.TagMask & _tagMask) == _tagMask)
			{
				value.Add(entry);
			}
		}
		tag2Items.Add(_tagMask, value);
		return value;
	}

	public List<ItemData> GetByTag(string _tag)
	{
		if (_tag == null)
		{
			return nullResult;
		}
		int tagMask = 1 << instance.Tags.IndexOf(_tag);
		return GetByTag(tagMask);
	}

	public int GetIDByName(string pName)
	{
		DatabaseEntry databaseEntry = entries.Find((DatabaseEntry e) => e.name.Equals(pName));
		return (!(databaseEntry == null)) ? databaseEntry.id : (-1);
	}

	public DatabaseEntry GetItemDataByName(string pName)
	{
		return entries.Find((DatabaseEntry e) => e.name.Equals(pName));
	}

	public ItemData GetByName(string pName)
	{
		foreach (ItemData entry in entries)
		{
			if (entry.name.Equals(pName))
			{
				return entry;
			}
		}
		return null;
	}

	public override string GetCategory(byte _index)
	{
		ItemCategory itemCategory = (ItemCategory)_index;
		return itemCategory.ToString();
	}
}
