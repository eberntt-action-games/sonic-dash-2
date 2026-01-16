using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using JetBrains.Annotations;
using UnityEngine;

[Serializable]
public class EntityData : DatabaseEntry
{
	public struct CanBuyInfo
	{
		public CanBuyResult Type;

		public string Message;

		public CanBuyInfo(CanBuyResult _type, string _msg)
		{
			Type = _type;
			Message = _msg;
		}

		public CanBuyInfo(CanBuyResult _type)
		{
			Type = _type;
			Message = _type.ToString();
		}

		public static implicit operator CanBuyInfo(CanBuyResult _result)
		{
			return new CanBuyInfo(_result);
		}

		public static implicit operator CanBuyResult(CanBuyInfo _result)
		{
			return _result.Type;
		}
	}

	[Flags]
	public enum CanBuyResult : byte
	{
		FailNotBuyable = 1,
		FailInsufficientLevel = 2,
		FailLimitReached = 4,
		FailNeedParent = 8,
		FailPoplulationLimit = 0x10,
		FailCustom = 0x20,
		Success = 0
	}

	public delegate void CanBuyDelegate(EntityData _entity, ref bool _canBuy, ref string _message);

	[SerializeField]
	private EntityCategory category;

	public Sprite IconGUI;

	public TypeSerialized IndividualBehaviour;

	public int levelCount;

	public GameObject prefab;

	public EntityBuildData[] shopPacks = new EntityBuildData[1]
	{
		new EntityBuildData()
	};

	public EntityCategory Category
	{
		get
		{
			return category;
		}
		set
		{
			if (category != value)
			{
				SettingsFree();
				category = value;
				SetChanged();
			}
		}
	}

	public static event CanBuyDelegate OnCanBuy;

	public Type GetBehaviour()
	{
		EntityDatabase.CategorySettings categorySettings = EntityDatabase.instance.categorySettings.Find((EntityDatabase.CategorySettings _c) => _c.category == category);
		if (IndividualBehaviour != null)
		{
			return IndividualBehaviour;
		}
		return (!(categorySettings.CustomBehaviour == null)) ? categorySettings.CustomBehaviour : EntityDatabase.instance.DefaultBehaviour;
	}

	public int GetMaximum(Player _player = null)
	{
		EntityBuildData packLast = GetPackLast(_player);
		return (packLast != null) ? packLast.maxSelfCount : 0;
	}

	public int GetMinLevel()
	{
		int num = -1;
		EntityBuildData[] array = shopPacks;
		foreach (EntityBuildData entityBuildData in array)
		{
			if (num > entityBuildData.level || num < 0)
			{
				num = entityBuildData.level;
			}
		}
		return num;
	}

	public Item GetPrice(Player _player = null)
	{
		EntityBuildData pack = GetPack(_player);
		return (pack == null) ? new Item(ItemDatabase.instance.basicCurrency, 0) : new Item(pack.itemType, pack.price);
	}

	public Item SellPrice(Player _player = null)
	{
		if (_player == null)
		{
			_player = Player.Current;
		}
		EntityBuildData pack = GetPack(_player.level, _player.Entities.GetEntities(this).Count - 1, _player.Population.Value);
		return (pack == null) ? new Item(ItemDatabase.instance.basicCurrency, 0) : new Item(pack.itemType, pack.price);
	}

	public int GetBuildTime(Player _player = null)
	{
		EntityBuildData pack = GetPack(_player);
		return (pack != null) ? pack.time : 0;
	}

	public int GetBuildReward(Player _player = null)
	{
		EntityBuildData pack = GetPack(_player);
		return (pack != null) ? pack.expOnBuild : 0;
	}

	public EntityData GetParent(Player _player = null)
	{
		EntityBuildData pack = GetPack(_player);
		return (pack == null) ? null : pack.Parent;
	}

	public int GetParentsRequired(Player _player = null)
	{
		EntityBuildData pack = GetPack(_player);
		return (pack != null) ? pack.minParentCount : 0;
	}

	public CanBuyInfo CanBuy(Player _player = null)
	{
		if (shopPacks.Length == 0)
		{
			return CanBuyResult.FailNotBuyable;
		}
		if (_player == null)
		{
			_player = Player.Current;
		}
		CanBuyResult _result = CanBuyResult.Success;
		EntityBuildData packLast = GetPackLast(ref _result, _player);
		if (packLast == null)
		{
			return _result;
		}
		EntityBuildData pack = GetPack(_player);
		if (pack != null && _player.Population.Value < pack.PopulationRequired)
		{
			_result |= CanBuyResult.FailPoplulationLimit;
		}
		if (packLast.maxSelfCount > 0 && _player.Entities.GetEntities(this).Count >= packLast.maxSelfCount)
		{
			_result |= CanBuyResult.FailLimitReached;
		}
		if (EntityData.OnCanBuy != null)
		{
			bool _canBuy = true;
			string _message = CanBuyResult.FailCustom.ToString();
			EntityData.OnCanBuy(this, ref _canBuy, ref _message);
			if (!_canBuy)
			{
				return new CanBuyInfo(_result | CanBuyResult.FailCustom, _message);
			}
		}
		if (packLast.Parent == null)
		{
			return _result;
		}
		return (pack == null || _player.Entities.GetEntities(pack.Parent).Count < pack.minParentCount) ? (_result | CanBuyResult.FailNeedParent) : _result;
	}

	[CanBeNull]
	public EntityBuildData GetPackLast(Player _player = null)
	{
		if (_player == null)
		{
			_player = Player.Current;
		}
		return GetPackLast(_player.level, _player.Population.Value, _player.Entities.GetEntities(this).Count);
	}

	[CanBeNull]
	public EntityBuildData GetPackLast(int _level, int _population, int _count)
	{
		CanBuyResult _result = CanBuyResult.Success;
		return GetPackLast(ref _result, _level, _population, _count);
	}

	[CanBeNull]
	public EntityBuildData GetPackLast(ref CanBuyResult _result, Player _player = null)
	{
		if (_player == null)
		{
			_player = Player.Current;
		}
		return GetPackLast(ref _result, _player.level, _player.Population.Value, _player.Entities.GetEntities(this).Count);
	}

	[CanBeNull]
	public EntityBuildData GetPackLast(ref CanBuyResult _result, int _level, int _population, int _count)
	{
		for (int num = shopPacks.Length - 1; num >= 0; num--)
		{
			EntityBuildData entityBuildData = shopPacks[num];
			if (_level >= entityBuildData.level && (_count < entityBuildData.maxSelfCount || entityBuildData.maxSelfCount <= 0))
			{
				return entityBuildData;
			}
		}
		_result |= CanBuyResult.FailInsufficientLevel;
		for (int i = 0; i < shopPacks.Length; i++)
		{
			if (_level < shopPacks[i].level)
			{
				return shopPacks[i];
			}
		}
		return null;
	}

	[CanBeNull]
	public EntityBuildData GetPack(Player _player = null)
	{
		if (_player == null)
		{
			_player = Player.Current;
		}
		return GetPack(_player.level, _player.Entities.GetEntities(this).Count, _player.Population.Value);
	}

	[CanBeNull]
	public EntityBuildData GetPack(int _level, int _count, int _population)
	{
		EntityBuildData entityBuildData = null;
		for (int i = 0; i < shopPacks.Length; i++)
		{
			EntityBuildData entityBuildData2 = shopPacks[i];
			if (_level < entityBuildData2.level)
			{
				break;
			}
			if ((_count < entityBuildData2.maxSelfCount || entityBuildData2.maxSelfCount < 0) && (entityBuildData == null || (entityBuildData2.PopulationRequired < _population && entityBuildData2.maxSelfCount < entityBuildData.maxSelfCount)))
			{
				entityBuildData = entityBuildData2;
			}
		}
		return entityBuildData ?? GetPackLast(_level, _population, _count);
	}

	public override List<ScriptableObject> ComponentList()
	{
		return EntityConnections.CategoryComponentList(Category);
	}

	public override DatabaseEntry Duplicate(int _id)
	{
		DatabaseEntry databaseEntry = base.Duplicate(_id);
		((EntityData)databaseEntry).Category = Category;
		return databaseEntry;
	}

	public override string GetCategoryKey()
	{
		return Category.ToString();
	}

	public override byte GetCategoryID()
	{
		return (byte)Category;
	}

	public override void SetCategory(byte _categoryID)
	{
		Category = (EntityCategory)_categoryID;
	}
}
