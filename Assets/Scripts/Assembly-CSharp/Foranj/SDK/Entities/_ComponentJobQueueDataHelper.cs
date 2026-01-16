using System.Collections.Generic;
using JetBrains.Annotations;

namespace Foranj.SDK.Entities
{
	internal static class _ComponentJobQueueDataHelper
	{
		[CanBeNull]
		public static EntityBase GetNextByCategory(this EntityBase _entity, bool _mustHaveJob)
		{
			List<EntityBase> entities = _entity.Player.Entities.GetEntities(_entity.EntityData.Category);
			entities.Remove(_entity);
			return GetNext(entities, _mustHaveJob);
		}

		[CanBeNull]
		public static EntityBase GetNextByCategory(this EntityBase _entity, bool _mustHaveJob, int productId)
		{
			if (_entity is EntityBuilder)
			{
				List<EntityBuilder> entities = _entity.Player.Entities.GetEntities<EntityBuilder>();
				entities.Remove((EntityBuilder)_entity);
				return GetNext(entities, _mustHaveJob);
			}
			List<EntityBase> entities2 = _entity.Player.Entities.GetEntities(_entity.EntityData.Category);
			entities2.Remove(_entity);
			return GetNext(entities2, _mustHaveJob, productId);
		}

		[CanBeNull]
		public static EntityBase GetNextByKind(this EntityBase _entity, bool _mustHaveJob)
		{
			List<EntityBase> entities = _entity.Player.Entities.GetEntities(_entity.EntityData);
			entities.Remove(_entity);
			return GetNext(entities, _mustHaveJob);
		}

		[CanBeNull]
		private static EntityBase GetNext(List<EntityBase> _list, bool _mustHaveJob)
		{
			foreach (EntityBase item in _list)
			{
				ComponentJobQueueData data = item.GetData<ComponentJobQueueData>();
				if (data != null && data.GotJob() == _mustHaveJob)
				{
					return item;
				}
			}
			return null;
		}

		[CanBeNull]
		private static EntityBase GetNext(List<EntityBuilder> _list, bool _mustHaveJob)
		{
			foreach (EntityBuilder item in _list)
			{
				ComponentJobQueueData data = item.GetData<ComponentJobQueueData>();
				if (data != null && data.GotJob() == _mustHaveJob)
				{
					return item;
				}
			}
			return null;
		}

		[CanBeNull]
		private static EntityBase GetNext(List<EntityBase> _list, bool _mustHaveJob, int productId)
		{
			SortedDictionary<int, EntityBase> sortedDictionary = new SortedDictionary<int, EntityBase>();
			EntityBase result = null;
			foreach (EntityBase item in _list)
			{
				ComponentJobQueueData data = item.GetData<ComponentJobQueueData>();
				if (data != null && data.GotJob() == _mustHaveJob)
				{
					if (data.GetCurrentJob().ID == productId)
					{
						return item;
					}
					if (!sortedDictionary.ContainsKey(data.GetCurrentJob().ID))
					{
						sortedDictionary.Add(data.GetCurrentJob().ID, item);
					}
				}
			}
			int num = productId;
			foreach (KeyValuePair<int, EntityBase> item2 in sortedDictionary)
			{
				if (item2.Key > productId)
				{
					return item2.Value;
				}
				if (item2.Key < num)
				{
					num = item2.Key;
				}
			}
			if (num != productId)
			{
				result = sortedDictionary[num];
			}
			return result;
		}
	}
}
