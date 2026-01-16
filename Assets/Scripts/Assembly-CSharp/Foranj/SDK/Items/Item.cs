using System;
using System.Collections.Generic;
using Candlelight;
using UnityEngine;

namespace Foranj.SDK.Items
{
	[Serializable]
	public class Item : ISerializable<JsonObject>
	{
		private int dataId = -1;

		[Tooltip("Данные ресурса")]
		[SerializeField]
		[PropertyBackingField("Data")]
		private ItemData data;

		[Tooltip("Количество")]
		public ProtectedValue Count;

		public static int CoinID
		{
			get
			{
				return Player.Current.Items.Coins.id;
			}
		}

		public static int GemId
		{
			get
			{
				return Player.Current.Items.Gems.id;
			}
		}

		public ItemData Data
		{
			get
			{
				return data ?? (data = ItemDatabase.instance[dataId]);
			}
			set
			{
				data = value;
				dataId = ((!(value != null)) ? (-1) : data.id);
			}
		}

		public int id
		{
			get
			{
				return (!(Data == null)) ? Data.id : (-1);
			}
		}

		public string name
		{
			get
			{
				return (!(Data == null)) ? Data.name : "NULL";
			}
		}

		public ItemCategory Category
		{
			get
			{
				return (!(Data == null)) ? Data.Category : ItemCategory.None;
			}
		}

		public int maxCapacity
		{
			get
			{
				return Player.Current.Items.GetStorage(id).MaxCapacity;
			}
		}

		public bool IsWeightless
		{
			get
			{
				return Data != null && data.Weightless;
			}
		}

		public string SaveName
		{
			get
			{
				return id.ToString();
			}
		}

		public Item()
		{
			Data = null;
			Count = 1;
		}

		public Item(int id, int pCount)
		{
			dataId = id;
			Count = pCount;
		}

		public Item(Item _item)
		{
			Data = _item.Data;
			Count = _item.Count;
		}

		public Item(ItemData _data, int _count)
		{
			Data = _data;
			Count = _count;
		}

		public Item(JsonObject jData)
		{
			dataId = jData.Get("n", -1);
			Count = jData.Get("c", 0);
		}

		public override bool Equals(object obj)
		{
			if (obj == null && Data == null)
			{
				return true;
			}
			Item item = obj as Item;
			if (item != null)
			{
				return Data == item.Data;
			}
			return false;
		}

		public static bool IsIdentical(Item _first, Item _second)
		{
			return _first.id == _second.id && (int)_first.Count == (int)_second.Count;
		}

		public static bool operator ==(Item f1, Item f2)
		{
			if ((object)f1 == null || (object)f2 == null)
			{
				return (object)f1 == null && (object)f2 == null;
			}
			return f1.Data == f2.Data;
		}

		public static bool operator !=(Item f1, Item f2)
		{
			return !(f1 == f2);
		}

		public static Item operator +(Item _left, Item _right)
		{
			if (_left == _right)
			{
				_left.Count = (int)_left.Count + (int)_right.Count;
				return _left;
			}
			Debug.LogError("Can't add " + _right.SaveName + " to " + _left.SaveName);
			return _left;
		}

		public static Item operator -(Item _left, Item _right)
		{
			if (_left == _right)
			{
				_left.Count = (int)_left.Count - (int)_right.Count;
				return _left;
			}
			Debug.LogError("Can't remove " + _right.SaveName + " from " + _left.SaveName);
			return _left;
		}

		public static Item operator +(Item _i1, int _value)
		{
			_i1.Count = (int)_i1.Count + _value;
			return _i1;
		}

		public static Item operator -(Item _i1, int _value)
		{
			_i1.Count = (int)_i1.Count - _value;
			return _i1;
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		public Item Clone()
		{
			return new Item(this);
		}

		public static int BoostValue(int _value, float _boost)
		{
			if (_boost > 0f)
			{
				return _value + (int)((float)_value * _boost);
			}
			return _value;
		}

		public static Item BoostItem(Item _item, float _boost, bool _clone)
		{
			if (_clone)
			{
				_item = _item.Clone();
			}
			if (_boost <= 0f)
			{
				return _item;
			}
			_item.Count = BoostValue(_item.Count, _boost);
			return _item;
		}

		public static Item[] BoostItems(Item[] _items, float _boost, bool _clone)
		{
			if (_items == null)
			{
				return null;
			}
			Item[] array = ((!_clone) ? _items : new Item[_items.Length]);
			if (_items.Length == 0 || _boost <= 0f)
			{
				return array;
			}
			for (int i = 0; i < _items.Length; i++)
			{
				array[i] = BoostItem(_items[i], _boost, _clone);
			}
			return array;
		}

		public static List<Item> BoostItems(List<Item> _items, float _boost, bool _clone)
		{
			if (_items == null)
			{
				return null;
			}
			List<Item> list = ((!_clone) ? _items : new List<Item>());
			if (_items.Count == 0 || _boost <= 0f)
			{
				return list;
			}
			for (int i = 0; i < _items.Count; i++)
			{
				list[i] = BoostItem(_items[i], _boost, _clone);
			}
			return list;
		}

		public static bool IsJsonDataKeyValid(string jData)
		{
			return jData == "c";
		}

		public virtual JsonObject Serialize()
		{
			JsonObject jsonObject = new JsonObject();
			jsonObject.Add("n", id);
			jsonObject.Add("c", (int)Count);
			return jsonObject;
		}

		public void Deserialize(JsonObject _data)
		{
			dataId = _data.Get("n", -1);
			Count = _data.Get("c", 0);
		}

		public static string SerializeToJsonString(Item[] items)
		{
			if (items == null || items.Length == 0)
			{
				return string.Empty;
			}
			JsonObject jsonObject = new JsonObject();
			for (int i = 0; i < items.Length; i++)
			{
				if (!jsonObject.ContainsKey(items[i].SaveName))
				{
					jsonObject.Add(items[i].SaveName, items[i].Count);
				}
			}
			return (jsonObject.Count <= 0) ? string.Empty : jsonObject.ToString();
		}
	}
}
