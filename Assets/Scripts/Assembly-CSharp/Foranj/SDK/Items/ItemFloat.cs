using System;
using UnityEngine;

namespace Foranj.SDK.Items
{
	[Serializable]
	public struct ItemFloat
	{
		[Tooltip("Данные ресурса")]
		public ItemData Data;

		[Tooltip("Количество")]
		public float Count;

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
				return Data != null && Data.Weightless;
			}
		}

		public string SaveName
		{
			get
			{
				return id.ToString();
			}
		}

		public ItemFloat(Item _item)
		{
			Data = _item.Data;
			Count = (int)_item.Count;
		}

		public ItemFloat(ItemFloat _item)
		{
			Data = _item.Data;
			Count = _item.Count;
		}

		public ItemFloat(ItemData _data, float _count)
		{
			Data = _data;
			Count = _count;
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

		public static bool operator ==(ItemFloat f1, ItemFloat f2)
		{
			return f1.Data == f2.Data;
		}

		public static bool operator !=(ItemFloat f1, ItemFloat f2)
		{
			return !(f1 == f2);
		}

		public static ItemFloat operator +(ItemFloat _left, ItemFloat _right)
		{
			if (_left == _right)
			{
				_left.Count += _right.Count;
				return _left;
			}
			Debug.LogError("Can't add " + _right.SaveName + " to " + _left.SaveName);
			return _left;
		}

		public static ItemFloat operator -(ItemFloat _left, ItemFloat _right)
		{
			if (_left == _right)
			{
				_left.Count -= _right.Count;
				return _left;
			}
			Debug.LogError("Can't remove " + _right.SaveName + " from " + _left.SaveName);
			return _left;
		}

		public static ItemFloat operator +(ItemFloat _i1, float _value)
		{
			_i1.Count += _value;
			return _i1;
		}

		public static ItemFloat operator -(ItemFloat _i1, float _value)
		{
			_i1.Count -= _value;
			return _i1;
		}

		public static ItemFloat operator *(ItemFloat _i1, float _value)
		{
			_i1.Count *= _value;
			return _i1;
		}

		public static ItemFloat operator /(ItemFloat _i1, float _value)
		{
			_i1.Count /= _value;
			return _i1;
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		public ItemFloat Clone()
		{
			return new ItemFloat(this);
		}

		public Item Floor()
		{
			return new Item(Data, Mathf.FloorToInt(Count));
		}

		public Item Ceil()
		{
			return new Item(Data, Mathf.CeilToInt(Count));
		}

		public Item Round()
		{
			return new Item(Data, Mathf.RoundToInt(Count));
		}
	}
}
