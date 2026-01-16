using System;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Road;
using Pathfinding;
using UnityEngine;

[RequireComponent(typeof(ComponentJobQueue), typeof(ComponentMapObject))]
public class EntityRoadBuilder : EntityBase
{
	public int EntityID;

	public EntityData Entity
	{
		get
		{
			return EntityDatabase.instance[EntityID];
		}
		set
		{
			EntityID = value.id;
		}
	}

	public EntityBuildData Pack { get; private set; }

	public event Action OnPlaced;

	public static EntityRoadBuilder CreateDraggable(EntityData _entity)
	{
		List<DatabaseEntry> byBehaviour = EntityDatabase.instance.GetByBehaviour<EntityRoadBuilder>();
		if (byBehaviour == null || byBehaviour.Count == 0)
		{
			Debug.LogError("Can't find object with EntityRoadBuilder behaviour in the database!");
			return null;
		}
		DatabaseEntry databaseEntry = null;
		foreach (DatabaseEntry item in byBehaviour)
		{
			if (item.name == _entity.name)
			{
				databaseEntry = item;
			}
		}
		EntityData entityData = (EntityData)databaseEntry;
		Vector3 p = GameCamera.instance.ScreenPointToNavCoord();
		p = Map.SnapToNavGrid(p, entityData.GetSettings<ComponentMapObjectSettings>().Size.Ceil());
		EntityRoadBuilder roadBuilder = (EntityRoadBuilder)EntityBase.Create(entityData, p);
		roadBuilder.ApplyEntity(_entity);
		EntityView entityView = roadBuilder.ViewObjectCreate(_entity);
		MapObject component = entityView.GetComponent<MapObject>();
		component.StartDrag(delegate
		{
			roadBuilder.BuildRoad();
		}, delegate
		{
			roadBuilder.Destroy();
		});
		roadBuilder.OnPlaced.Execute();
		return roadBuilder;
	}

	public void ApplyEntity(EntityData _entity)
	{
		Entity = _entity;
		Pack = _entity.GetPack(base.Player);
		ComponentMapObjectData data = GetData<ComponentMapObjectData>();
		ComponentMapObjectSettings settings = _entity.GetSettings<ComponentMapObjectSettings>();
		data.CustomMapSize = new Vector3(settings.Size.x, settings.TentHeight, settings.Size.z);
		ApplyLogic();
	}

	private void ApplyLogic()
	{
		ComponentMapObjectSettings settings = Entity.GetSettings<ComponentMapObjectSettings>();
		if (!(settings != null))
		{
			return;
		}
		Func<MapObject, EntityData, GraphNode, bool> logic = settings.GetDragLogic();
		if (logic != null)
		{
			GetData<ComponentMapObjectData>().IsNodeAvailable = (MapObject _o, EntityData _data, GraphNode _arg3) => logic(_o, Entity, _arg3);
		}
	}

	public bool TakeMoney(int tileCount, Action payAccepted, Action payDenied)
	{
		if (!base.Player.Items.RemoveItem(Pack.itemType.id, Pack.price * tileCount, base.ViewGameObject, StatisticTag.BUILD))
		{
			ViewObjectDestroy();
			Payment.Pay(new Item(Pack.itemType, Pack.price * tileCount), StatisticTag.BUILD, payAccepted, payDenied, base.ViewGameObject);
			return false;
		}
		return true;
	}

	public void BuildRoad()
	{
		if (EntityID < 0)
		{
			Debug.LogError("Can't start constuction. Entity is not assigned!");
			Destroy();
			return;
		}
		ViewObjectDestroy();
		switch (Entity.name)
		{
		case "Highway":
			TheRoad.Instance.RoadBuilder = this;
			TheRoad.Instance.AddPoint(base.ViewObjectPosition);
			break;
		case "Path":
			Foranj.SDK.Road.Path.Instance.RoadBuilder = this;
			Foranj.SDK.Road.Path.Instance.AddPoint(base.ViewObjectPosition);
			break;
		}
		Destroy();
	}
}
