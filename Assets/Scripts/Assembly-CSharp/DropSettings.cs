using System;
using System.Collections.Generic;
using Foranj.SDK.Items;
using JetBrains.Annotations;
using UnityEngine;

[Serializable]
public class DropSettings : ISerializationCallbackReceiver
{
	public DropSetting DropChanceDefault = new DropSetting();

	public List<DropSetting> DropChance = new List<DropSetting>();

	private Dictionary<string, DropSetting> _elems;

	private Dictionary<string, DropSetting> elems
	{
		get
		{
			if (_elems == null)
			{
				_elems = new Dictionary<string, DropSetting>(DropChance.Count);
				foreach (DropSetting item in DropChance)
				{
					_elems.Add(item.Key, item);
				}
			}
			return _elems;
		}
	}

	[CanBeNull]
	public Item[] GetItem(DropSetting _info)
	{
		float num = (int)((!_info.CustomChance) ? DropChanceDefault.Chance : _info.Chance);
		switch (DropChanceDefault.Mode)
		{
		case DropSetting.DropMode.Override:
			if (100f * UnityEngine.Random.value > num)
			{
				return null;
			}
			return new Item[1] { (!_info.UseDefaults) ? _info.GetRandomItem() : DropChanceDefault.GetRandomItem() };
		case DropSetting.DropMode.DropBoth:
		{
			Item item = ((!(100f * UnityEngine.Random.value <= (float)(int)DropChanceDefault.Chance)) ? null : DropChanceDefault.GetRandomItem());
			Item item2 = ((_info.UseDefaults || !(100f * UnityEngine.Random.value <= num)) ? null : _info.GetRandomItem());
			if (item != null && item2 != null)
			{
				return new Item[2] { item, item2 };
			}
			if (item != null)
			{
				return new Item[1] { item };
			}
			if (item2 != null)
			{
				return new Item[1] { item2 };
			}
			return null;
		}
		case DropSetting.DropMode.Merge:
		{
			if (_info.UseDefaults)
			{
				if (100f * UnityEngine.Random.value > num)
				{
					return null;
				}
				return new Item[1] { DropChanceDefault.GetRandomItem() };
			}
			int num2 = UnityEngine.Random.Range(0, DropChanceDefault.ChanceSum + _info.ChanceSum);
			if (num2 <= DropChanceDefault.ChanceSum)
			{
				return (!(100f * UnityEngine.Random.value <= (float)(int)DropChanceDefault.Chance)) ? null : new Item[1] { DropChanceDefault.GetRandomItem() };
			}
			return (!(100f * UnityEngine.Random.value <= num)) ? null : new Item[1] { _info.GetRandomItem() };
		}
		default:
			return null;
		}
	}

	[CanBeNull]
	public Item[] GetItem(string _key)
	{
		DropSetting value;
		if (elems.TryGetValue(_key, out value))
		{
			return GetItem(value);
		}
		return null;
	}

	public Item[] GetAllItem(string _key)
	{
		DropSetting value;
		if (elems.TryGetValue(_key, out value))
		{
			return GetAllItems(value);
		}
		return null;
	}

	public Item[] GetAllItems(DropSetting _info)
	{
		return (!_info.UseDefaults) ? _info.GetAllItems() : DropChanceDefault.GetAllItems();
	}

	private static float CalculateChance(DropSetting _settings, DropSetting _settingsChance, ItemData _item)
	{
		float num = 0f;
		float num2 = ((_settings.Items.Length <= 0) ? 0f : ((float)(int)_settingsChance.Chance * 0.01f / (float)_settings.Items[_settings.Items.Length - 1].ChanceSum));
		DropSetting.ItemDropSetting[] items = _settings.Items;
		foreach (DropSetting.ItemDropSetting itemDropSetting in items)
		{
			if (!(itemDropSetting.Item.Data != _item))
			{
				num += (float)(int)itemDropSetting.Chance * num2;
			}
		}
		return num;
	}

	private static ToolsDropper.KeyInfo MakeInfo(DropSetting _set, DropSetting _setDefaults, ItemData _item)
	{
		float num = 0f;
		DropSetting dropSetting = ((!_set.CustomChance) ? _setDefaults : _set);
		switch (_setDefaults.Mode)
		{
		case DropSetting.DropMode.Override:
			num = CalculateChance((!_set.UseDefaults) ? _set : _setDefaults, dropSetting, _item);
			break;
		case DropSetting.DropMode.DropBoth:
			num = CalculateChance(_setDefaults, _setDefaults, _item);
			if (!_set.UseDefaults)
			{
				num = 1f - (1f - num) * (1f - CalculateChance(_set, dropSetting, _item));
			}
			break;
		case DropSetting.DropMode.Merge:
		{
			if (_set.UseDefaults)
			{
				num = CalculateChance(_setDefaults, dropSetting, _item);
				break;
			}
			float num2 = _setDefaults.ChanceSum + _set.ChanceSum;
			num = CalculateChance(_setDefaults, _setDefaults, _item) * (float)_setDefaults.ChanceSum / num2;
			num += CalculateChance((!_set.UseDefaults) ? _set : _setDefaults, dropSetting, _item) * (float)dropSetting.ChanceSum / num2;
			break;
		}
		}
		if (num <= 0f)
		{
			return null;
		}
		return new ToolsDropper.KeyInfo(_set.Key, num);
	}

	public List<ToolsDropper.KeyInfo> GetAllKeys(ItemData _item)
	{
		List<ToolsDropper.KeyInfo> list = new List<ToolsDropper.KeyInfo>(DropChance.Count + 1);
		foreach (DropSetting item in DropChance)
		{
			ToolsDropper.KeyInfo info = MakeInfo(item, DropChanceDefault, _item);
			if (info != null)
			{
				ToolsDropper.KeyInfo keyInfo = list.Find((ToolsDropper.KeyInfo t) => t.Key == info.Key);
				if (keyInfo == null)
				{
					list.Add(info);
				}
				else
				{
					keyInfo.Chance = 1f - (1f - keyInfo.Chance) * (1f - info.Chance);
				}
			}
		}
		return list;
	}

	public void Init(IList<string> _keys, IList<string> _displayNames = null)
	{
		List<string> list = new List<string>(_keys);
		for (int num = DropChance.Count - 1; num >= 0; num--)
		{
			if (!list.Contains(DropChance[num].Key))
			{
				DropChance.RemoveAt(num);
			}
			else
			{
				list.Remove(DropChance[num].Key);
			}
		}
		foreach (string key in _keys)
		{
			if (DropChance.Find((DropSetting _setting) => _setting.Key == key) == null)
			{
				DropChance.Add(new DropSetting(key));
			}
		}
		DropChance.Sort((DropSetting s1, DropSetting s2) => _keys.IndexOf(s1.Key) - _keys.IndexOf(s2.Key));
		OnAfterDeserialize();
		if (_displayNames != null && _displayNames.Count == _keys.Count)
		{
			for (int num2 = 0; num2 < DropChance.Count; num2++)
			{
				DropChance[num2].Name = _displayNames[num2];
			}
			return;
		}
		foreach (DropSetting item in DropChance)
		{
			item.Name = null;
		}
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
		DropChanceDefault.Init(DropChanceDefault.Chance);
		for (int num = DropChance.Count - 1; num >= 0; num--)
		{
			DropChance[num].Init(DropChanceDefault.Chance);
		}
	}
}
