using System;
using System.Collections.Generic;
using Foranj.SDK.Items;
using UnityEngine;

namespace Foranj.SDK
{
	[Serializable]
	public class ItemCraftData : ISerializationCallbackReceiver
	{
		public Item Item = new Item(0, 1);

		public List<Item> Components = new List<Item>();

		public int Time;

		public int Level = 1;

		[SerializeField]
		private bool useDefault;

		public bool UseDefault
		{
			get
			{
				return useDefault;
			}
			set
			{
				if (useDefault && !value)
				{
					CopyFrom(Item);
				}
				useDefault = value;
			}
		}

		public ItemCraftData()
		{
		}

		public ItemCraftData(ItemCraftData _data)
		{
			CopyFrom(_data);
		}

		public ItemCraftData(ItemData _item)
		{
			CopyFrom(_item);
		}

		public void CopyFrom(Item _data)
		{
			if (_data != null)
			{
				CopyFrom(_data.Data);
			}
		}

		public void CopyFrom(ItemData _data)
		{
			if (_data != null && _data.Recipe != null)
			{
				CopyFrom(_data.Recipe);
			}
		}

		public void CopyFrom(ItemCraftData _data)
		{
			if (_data == this)
			{
				return;
			}
			Item = new Item(_data.Item);
			Time = _data.Time;
			Level = _data.Level;
			Components = new List<Item>(_data.Components.Count);
			foreach (Item component in _data.Components)
			{
				Components.Add(new Item(component));
			}
		}

		public void Refresh()
		{
			if (UseDefault)
			{
				CopyFrom(Item);
			}
		}

		public void OnBeforeSerialize()
		{
			Refresh();
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
