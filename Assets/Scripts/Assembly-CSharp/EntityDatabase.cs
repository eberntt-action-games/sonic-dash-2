using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using JetBrains.Annotations;
using UnityEngine;

public class EntityDatabase : Database
{
	[Serializable]
	public class CategorySettings
	{
		public Sprite Icon;

		public TypeSerialized CustomBehaviour;

		public EntityCategory category;

		public EntityCategory parentCategory;

		public List<ScriptableObject> Components = new List<ScriptableObject>();

		public static void CheckRequiredComponents(Type _script, List<ScriptableObject> _components)
		{
			if (_script == null || !_script.IsDefined(typeof(RequireComponent), true))
			{
				return;
			}
			object[] customAttributes = _script.GetCustomAttributes(typeof(RequireComponent), true);
			object[] array = customAttributes;
			for (int i = 0; i < array.Length; i++)
			{
				RequireComponent requireComponent = (RequireComponent)array[i];
				Type[] array2 = new Type[3] { requireComponent.m_Type0, requireComponent.m_Type1, requireComponent.m_Type2 };
				Type[] array3 = array2;
				foreach (Type type in array3)
				{
					if (type != null)
					{
						iComponent iComponent2 = instance.Components.RequestComponent(type);
						if (_components.IndexOf((ScriptableObject)iComponent2) < 0)
						{
							_components.Add((ScriptableObject)iComponent2);
						}
					}
				}
			}
		}
	}

	public interface IUnlockable
	{
		bool IsRepaired { get; }

		event Action<IUnlockable> OnRepaired;

		int GetUnlockLevel();
	}

	public interface IStation
	{
		int Cooldown { get; }

		long NextArriveTime { get; }

		string GetTitleTag { get; }

		string GetArriveTag { get; }

		string GetButtonTag { get; }

		EntityPort.Request[] GetRequests();

		bool SpeedUp();

		GameObject GetViewObject();
	}

	public class NewsReport
	{
		public struct EntityCapacity
		{
			public EntityData Entity;

			public int Count;

			public EntityCapacity(EntityData _entity, int _count)
			{
				Entity = _entity;
				Count = _count;
			}
		}

		public List<EntityData> NewEntities = new List<EntityData>();

		public List<ItemData> NewReceipes = new List<ItemData>();

		public List<EntityCapacity> IncreasedCapacity = new List<EntityCapacity>();

		public List<EntityData> Unlocked = new List<EntityData>();
	}

	[Serializable]
	private class ProducerInfo
	{
		public List<EntityData> List = new List<EntityData>();

		public static implicit operator ProducerInfo(List<EntityData> _list)
		{
			ProducerInfo producerInfo = new ProducerInfo();
			producerInfo.List = _list;
			return producerInfo;
		}

		public static implicit operator EntityData(ProducerInfo _info)
		{
			return (_info == null) ? null : _info.List.First();
		}

		public static implicit operator List<EntityData>(ProducerInfo _info)
		{
			return (_info == null) ? null : _info.List;
		}
	}

	[Serializable]
	private class ProducedInfo
	{
		public List<ItemData> List = new List<ItemData>();

		public static implicit operator ProducedInfo(List<ItemData> _list)
		{
			ProducedInfo producedInfo = new ProducedInfo();
			producedInfo.List = _list;
			return producedInfo;
		}

		public static implicit operator ItemData(ProducedInfo _info)
		{
			return (_info == null) ? null : _info.List.First();
		}

		public static implicit operator List<ItemData>(ProducedInfo _info)
		{
			return (_info == null) ? null : _info.List;
		}
	}

	public TypeSerialized DefaultBehaviour;

	[SerializeField]
	private ProducerInfo[] producers = new ProducerInfo[0];

	[SerializeField]
	private ProducedInfo[] produced = new ProducedInfo[0];

	public List<CategorySettings> categorySettings = new List<CategorySettings>();

	public int maxRecepies;

	public int storeId = 1;

	public new EntityData this[int id]
	{
		get
		{
			return (EntityData)base[id];
		}
	}

	public EntityData this[string _name]
	{
		get
		{
			return (EntityData)entries.Find((DatabaseEntry e) => e.name == _name);
		}
	}

	public static EntityDatabase instance
	{
		get
		{
			return DataManager.entities;
		}
	}

	public CategorySettings GetSettings(EntityCategory _category)
	{
		return categorySettings.Find((CategorySettings t) => t.category == _category);
	}

	public static NewsReport GetNews(int _level)
	{
		NewsReport newsReport = new NewsReport();
		foreach (EntityData entry in instance.entries)
		{
			EntityData.CanBuyResult _result = EntityData.CanBuyResult.Success;
			EntityBuildData packLast = entry.GetPackLast(ref _result, _level, int.MaxValue, 0);
			if (packLast == null || _result.CheckFlag(EntityData.CanBuyResult.FailInsufficientLevel))
			{
				continue;
			}
			EntityBuildData packLast2 = entry.GetPackLast(ref _result, _level - 1, int.MaxValue, 0);
			if (packLast != packLast2 || _result.CheckFlag(EntityData.CanBuyResult.FailInsufficientLevel))
			{
				if (packLast2 == null || _result.CheckFlag(EntityData.CanBuyResult.FailInsufficientLevel))
				{
					newsReport.NewEntities.Add(entry);
				}
				else
				{
					newsReport.IncreasedCapacity.Add(new NewsReport.EntityCapacity(entry, packLast.maxSelfCount - packLast2.maxSelfCount));
				}
			}
			ComponentJobQueueSettings settings = entry.GetSettings<ComponentJobQueueSettings>();
			if (!(settings != null))
			{
				continue;
			}
			foreach (ItemCraftData recipe in settings.RecipeList)
			{
				if (recipe.Level == _level)
				{
					newsReport.NewReceipes.Add(recipe.Item.Data);
				}
			}
		}
		List<IUnlockable> entities = Player.Current.Entities.GetEntities<IUnlockable>();
		foreach (IUnlockable item in entities)
		{
			if (item.GetUnlockLevel() == _level)
			{
				newsReport.Unlocked.AddOnce(((EntityBase)item).EntityData);
			}
		}
		return newsReport;
	}

	[CanBeNull]
	public EntityData GetProducer(int _itemId)
	{
		if (producers.IsInRange(_itemId))
		{
			return producers[_itemId];
		}
		return FindProducer(_itemId);
	}

	[CanBeNull]
	public List<EntityData> GetProducers(int _itemId)
	{
		if (producers.IsInRange(_itemId))
		{
			return producers[_itemId];
		}
		return FindProducer(_itemId);
	}

	private ProducerInfo FindProducer(int _itemId)
	{
		if (_itemId < 0)
		{
			return null;
		}
		ProducerInfo producerInfo = null;
		foreach (EntityData entry in entries)
		{
			ComponentJobQueueSettings settings = entry.GetSettings<ComponentJobQueueSettings>();
			if (!(settings != null))
			{
				continue;
			}
			ItemCraftData recipe = settings.GetRecipe(_itemId);
			if (recipe != null && recipe.Time >= 0)
			{
				if (producerInfo == null)
				{
					producerInfo = new ProducerInfo();
				}
				producerInfo.List.Add(entry);
			}
		}
		return producerInfo;
	}

	public List<ItemData> GetProduced(int _entityId)
	{
		if (produced.IsInRange(_entityId))
		{
			return produced[_entityId];
		}
		return FindProduced(_entityId);
	}

	private ProducedInfo FindProduced(int _entityId)
	{
		EntityData entityData = this[_entityId];
		if (entityData == null)
		{
			return null;
		}
		ProducedInfo producedInfo = new ProducedInfo();
		ComponentJobQueueSettings settings = entityData.GetSettings<ComponentJobQueueSettings>();
		if (settings != null)
		{
			foreach (ItemCraftData recipe in settings.RecipeList)
			{
				if (recipe.Time >= 0)
				{
					producedInfo.List.AddOnce(recipe.Item.Data);
				}
			}
		}
		return producedInfo;
	}

	public List<EntityData> GetUsers(int itemID)
	{
		List<EntityData> list = new List<EntityData>();
		foreach (EntityData entry in entries)
		{
			ComponentJobQueueSettings settings = entry.GetSettings<ComponentJobQueueSettings>();
			if (settings != null && settings.GotRecipe(itemID))
			{
				list.Add(entry);
			}
		}
		return list;
	}

	public DatabaseEntry GetByName(string pName)
	{
		return entries.Find((DatabaseEntry e) => ((EntityData)e).name.Equals(pName));
	}

	public List<DatabaseEntry> GetByCategory(EntityCategory cat)
	{
		return entries.FindAll((DatabaseEntry e) => ((EntityData)e).Category == cat);
	}

	public List<DatabaseEntry> GetByCategory(params EntityCategory[] cat)
	{
		return entries.FindAll((DatabaseEntry e) => cat.Contains(((EntityData)e).Category));
	}

	public List<DatabaseEntry> GetByBehaviour<TBehaviour>() where TBehaviour : EntityBase
	{
		return entries.FindAll((DatabaseEntry e) => typeof(TBehaviour).IsAssignableFrom(((EntityData)e).GetBehaviour()));
	}

	public override string GetCategory(byte _index)
	{
		EntityCategory entityCategory = (EntityCategory)_index;
		return entityCategory.ToString();
	}
}
