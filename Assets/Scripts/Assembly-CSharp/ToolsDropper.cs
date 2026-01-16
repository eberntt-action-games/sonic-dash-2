using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using JetBrains.Annotations;
using UnityEngine;

[ExecuteInEditMode]
public class ToolsDropper : MonoBehaviour
{
	[Serializable]
	public class KeyInfo
	{
		public string Key;

		public EntityData Entity;

		public float Chance;

		public KeyInfo(string _key, EntityData _entiy, float _chance)
		{
			Key = _key;
			Entity = _entiy;
			Chance = _chance;
		}

		public KeyInfo(string _key, float _chance)
		{
			Key = _key;
			Entity = EntityDatabase.instance[Key];
			Chance = _chance;
		}
	}

	[Serializable]
	public class ItemKeys
	{
		public KeyInfo[] Info = new KeyInfo[0];

		public string[] Keys = new string[0];

		public EntityData[] Entities = new EntityData[0];

		public float TotalChance;

		public ItemKeys()
		{
		}

		public ItemKeys(KeyInfo[] _names)
		{
			Info = _names;
			Keys = new string[_names.Length];
			List<EntityData> list = new List<EntityData>(_names.Length);
			for (int i = 0; i < Info.Length; i++)
			{
				Keys[i] = Info[i].Key;
				TotalChance = Info[i].Chance;
				EntityData entityData = EntityDatabase.instance[Info[i].Key];
				if (entityData != null)
				{
					list.Add(entityData);
				}
			}
			Entities = list.ToArray();
		}
	}

	[SerializeField]
	[Tooltip("Выпадение предметов при клике на дома")]
	private DropSettings HouseDrops = new DropSettings();

	[SerializeField]
	[Tooltip("Выпадение предметов при сборе мусора")]
	private DropSettings GarbageDrops = new DropSettings();

	[SerializeField]
	[Tooltip("Выпадение предметов при сборе c ферм")]
	private DropSettings FarmDrops = new DropSettings();

	[SerializeField]
	[Tooltip("Выпадение предметов при сборе c бизнесов")]
	private DropSettings FactoryDrops = new DropSettings();

	[SerializeField]
	[Tooltip("Выпадение предметов при сборе c покупаемых кликеров")]
	private DropSettings BuyableClickersDrops = new DropSettings();

	[Range(0f, 1f)]
	[Tooltip("Процент заполненности склада, после которого кликеры перестают давать предметы.")]
	public float ClickerStorageRate = 1f;

	[Tooltip("Количество выпадаемого с кликера опыта")]
	public int ClickerExperienceGain = 1;

	[SerializeField]
	[Tooltip("Получения предметов при клике на кликеры.")]
	private DropSettings ClickerDrops = new DropSettings();

	private static ToolsDropper _instance;

	private bool subscribed;

	[SerializeField]
	private ItemKeys[] item2Keys = new ItemKeys[0];

	private DropSettings[] All
	{
		get
		{
			return new DropSettings[6] { HouseDrops, GarbageDrops, FactoryDrops, FarmDrops, ClickerDrops, BuyableClickersDrops };
		}
	}

	public static ToolsDropper Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = UnityEngine.Object.FindObjectOfType<ToolsDropper>();
			}
			return _instance;
		}
		set
		{
			_instance = value;
		}
	}

	private void InitDrop()
	{
		if (EntityDatabase.instance == null || ItemDatabase.instance == null)
		{
			return;
		}
		List<DatabaseEntry> byCategory = EntityDatabase.instance.GetByCategory(EntityCategory.House);
		HouseDrops.Init(ToStrings(byCategory));
		byCategory = EntityDatabase.instance.GetByBehaviour<EntityCollectable>();
		GarbageDrops.Init(ToStrings(byCategory));
		byCategory = EntityDatabase.instance.GetByCategory(EntityCategory.Farm);
		FarmDrops.Init(ToStrings(byCategory));
		byCategory = EntityDatabase.instance.GetByCategory(EntityCategory.Factory);
		FactoryDrops.Init(ToStrings(byCategory));
		byCategory = EntityDatabase.instance.GetByCategory(EntityCategory.Clicker);
		BuyableClickersDrops.Init(ToStrings(byCategory));
		if (ClickerManager.Instance == null)
		{
			Debug.LogWarning("Clicker manager is not assigned!");
			return;
		}
		List<string> list = new List<string>((ClickerManager.Instance.groups.Count + ClickerManager.Instance.temps.Count) * 3);
		List<string> list2 = new List<string>(list.Capacity);
		foreach (ClickerManager.EntityGroup group in ClickerManager.Instance.groups)
		{
			list.Add(group.Index.ToString());
			list2.Add(group.Name);
		}
		foreach (ClickerManager.PrefabGroup temp in ClickerManager.Instance.temps)
		{
			list.Add(temp.Index.ToString());
			list2.Add(temp.Name);
			foreach (ClickerManager.ClickerObjectInfo clicker in temp.Clickers)
			{
				if (!string.IsNullOrEmpty(clicker.Postfix) && clicker.ObjectMode != ClickerManager.ClickerObjectInfo.Mode.Item)
				{
					list.Add(temp.Index + "_" + clicker.Postfix);
					list2.Add(temp.Name + ": " + clicker.Postfix);
				}
			}
		}
		ClickerDrops.Init(list, list2);
		foreach (ClickerManager.PrefabGroup temp2 in ClickerManager.Instance.temps)
		{
			foreach (ClickerManager.ClickerObjectInfo clicker2 in temp2.Clickers)
			{
				if (clicker2.ObjectMode != ClickerManager.ClickerObjectInfo.Mode.Item || !(clicker2.Object is ItemData))
				{
					continue;
				}
				string text = temp2.Index + "_" + clicker2.Postfix;
				foreach (DropSetting item in ClickerDrops.DropChance)
				{
					if (item.Key != text)
					{
						continue;
					}
					bool flag = false;
					DropSetting.ItemDropSetting[] items = item.Items;
					foreach (DropSetting.ItemDropSetting itemDropSetting in items)
					{
						if (!(itemDropSetting.Item.Data != (ItemData)clicker2.Object))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						List<DropSetting.ItemDropSetting> list3 = new List<DropSetting.ItemDropSetting>(item.Items);
						list3.Add(new DropSetting.ItemDropSetting
						{
							Chance = 1,
							Item = new Item((ItemData)clicker2.Object, 1)
						});
						item.Items = list3.ToArray();
						item.UseDefaults = false;
					}
				}
			}
		}
	}

	public void ForceAddDrop(EntityCategory category, string entityName, Item drop)
	{
		DropSettings dropSettings = null;
		switch (category)
		{
		case EntityCategory.Factory:
			dropSettings = FactoryDrops;
			break;
		case EntityCategory.Farm:
			dropSettings = FarmDrops;
			break;
		}
		if (dropSettings != null)
		{
			DropSetting dropSetting = dropSettings.DropChance.Find((DropSetting x) => x.Key == entityName);
			if (dropSetting == null)
			{
				dropSetting = new DropSetting(entityName);
				dropSettings.DropChance.Add(dropSetting);
			}
			dropSetting.UseDefaults = false;
			dropSetting.CustomChance = true;
			dropSetting.Items = new DropSetting.ItemDropSetting[1]
			{
				new DropSetting.ItemDropSetting
				{
					Item = drop
				}
			};
		}
	}

	public static Item[] GetEntityDrop(EntityData entityData)
	{
		Item[] result = null;
		DropSettings dropSettings;
		switch (entityData.Category)
		{
		case EntityCategory.House:
			dropSettings = Instance.HouseDrops;
			break;
		case EntityCategory.Factory:
			dropSettings = Instance.FactoryDrops;
			break;
		case EntityCategory.Farm:
			dropSettings = Instance.FarmDrops;
			break;
		case EntityCategory.Clicker:
			dropSettings = Instance.BuyableClickersDrops;
			break;
		default:
			dropSettings = null;
			break;
		}
		if (dropSettings != null)
		{
			result = dropSettings.GetAllItem(entityData.name);
		}
		return result;
	}

	private void Subscribe()
	{
		EntityCollectable.OnCollect += (EntityCollectable _collectable, bool _b) => Drop(_collectable, Instance.GarbageDrops, _b);
		EntityProducer.OnCollect += delegate(EntityProducer _collectable)
		{
			switch (_collectable.EntityData.Category)
			{
			case EntityCategory.House:
				Drop(_collectable, Instance.HouseDrops);
				break;
			case EntityCategory.Factory:
				Drop(_collectable, Instance.FactoryDrops, false, false, DisplayType.Popup);
				break;
			case EntityCategory.Farm:
				Drop(_collectable, Instance.FarmDrops, false, false, DisplayType.Popup);
				break;
			case EntityCategory.Clicker:
				Drop(_collectable, Instance.HouseDrops);
				break;
			case EntityCategory.Customer:
			case EntityCategory.Garbage:
				break;
			}
		};
		ClickerManager.OnClicked += delegate(ClickerManager.ClickerGroup _group, object _element, GameObject _go)
		{
			if (_group != null)
			{
				string text = _group.Index.ToString();
				ClickerManager.ClickerObjectInfo clickerObjectInfo = _element as ClickerManager.ClickerObjectInfo;
				if (clickerObjectInfo != null && !string.IsNullOrEmpty(clickerObjectInfo.Postfix))
				{
					text = text + "_" + clickerObjectInfo.Postfix;
				}
				Drop(Player.Current, Instance.ClickerDrops, text, _go);
			}
			Player.Current.Items.AddItem(Player.Current.Items.Experience.id, ClickerExperienceGain, _go, StatisticTag.DESTROY, ProcessMethod.NoCheck);
			return true;
		};
	}

	public List<int> GetAllItems()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < item2Keys.Length; i++)
		{
			if (item2Keys[i].TotalChance > 0f && ItemDatabase.instance[i].GetProducers().Count > 0)
			{
				list.Add(i);
			}
		}
		return list;
	}

	public static List<int> GetAllDropItems()
	{
		return Instance.GetAllItems();
	}

	public static Item[] GetAllDropItems(int _index)
	{
		return Instance.ClickerDrops.GetAllItem(_index.ToString());
	}

	[NotNull]
	public static ItemKeys GetDropperInfo(int _itemId)
	{
		if (Instance == null)
		{
			return new ItemKeys();
		}
		if (Instance.item2Keys.IsInRange(_itemId))
		{
			return Instance.item2Keys[_itemId];
		}
		return new ItemKeys(Instance.FindKeys(ItemDatabase.instance[_itemId]).ToArray());
	}

	public static string[] GetDropperKeys(ItemData _item)
	{
		return GetDropperInfo((!(_item != null)) ? (-1) : _item.id).Keys;
	}

	public static EntityData[] GetDroppers(ItemData _item)
	{
		return GetDropperInfo((!(_item != null)) ? (-1) : _item.id).Entities;
	}

	private static bool Drop(Player _player, DropSettings _setting, string _key, GameObject _object = null, bool _forced = false, bool _noStorageDialogue = false, DisplayType displayType = DisplayType.Normal)
	{
		if (!_player.IsCurrent())
		{
			return true;
		}
		Item[] item = _setting.GetItem(_key);
		if (item != null)
		{
			if (_noStorageDialogue && !_player.Items.CanAddItems(item, (!_forced) ? ProcessMethod.Reject : ProcessMethod.NoCheck))
			{
				return false;
			}
			return _player.Items.AddItems(item, _object, StatisticTag.DROP, (!_forced) ? ProcessMethod.Reject : ProcessMethod.NoCheck, displayType);
		}
		return true;
	}

	private static bool Drop(EntityBase _entity, DropSettings _settings, bool _forced = false, bool _noStorageDialogue = false, DisplayType displayType = DisplayType.Normal)
	{
		return Drop(_entity.Player, _settings, _entity.EntityData.name, _entity.ViewGameObject, _forced, _noStorageDialogue, displayType);
	}

	private static bool Drop(iComponentData _cmp, DropSettings _settings, bool _forced = false, bool _noStorageDialogue = false)
	{
		return Drop(_cmp.Entity, _settings, _forced, _noStorageDialogue);
	}

	private void OnEnable()
	{
		if (Application.isPlaying)
		{
			Instance = this;
			if (!subscribed)
			{
				Subscribe();
				subscribed = true;
			}
		}
		else
		{
			InitDrop();
			CacheData();
		}
	}

	private void CacheData()
	{
		item2Keys = new ItemKeys[ItemDatabase.instance.maxID + 1];
		for (int num = item2Keys.Length - 1; num >= 0; num--)
		{
			item2Keys[num] = new ItemKeys(FindKeys(ItemDatabase.instance[num]).ToArray());
		}
	}

	private List<KeyInfo> FindKeys(ItemData _item)
	{
		List<KeyInfo> list = new List<KeyInfo>();
		if (_item == null)
		{
			return list;
		}
		DropSettings[] all = All;
		foreach (DropSettings dropSettings in all)
		{
			list.AddRange(dropSettings.GetAllKeys(_item));
		}
		return list;
	}

	private string[] ToStrings(List<DatabaseEntry> _entries)
	{
		string[] array = new string[_entries.Count];
		for (int num = array.Length - 1; num >= 0; num--)
		{
			array[num] = _entries[num].name;
		}
		return array;
	}
}
