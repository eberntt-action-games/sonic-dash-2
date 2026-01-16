using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;

[RequireComponent(typeof(ComponentMapObject), typeof(ComponentFilter))]
public class EntityYard : EntityBase
{
	[NonSerialized]
	public List<EntityAnimal> Units = new List<EntityAnimal>();

	[NonSerialized]
	public EntityData UnitType;

	[NonSerialized]
	public Vector2 YardSize;

	[NonSerialized]
	public int MinUnits;

	[NonSerialized]
	public int MaxUnits;

	protected ComponentMapObjectData Map;

	protected ComponentAnimatorData Anim;

	public UnitPathMono PathData { get; set; }

	public event Action<EntityAnimal> OnFed;

	public event Action<EntityAnimal, EntityJob> OnProduce;

	protected override void Init()
	{
		base.Init();
		UnitType = FilterValues.GetValue<EntityData>(EntityData, "animal");
		if (UnitType == null)
		{
			Debug.LogError("EntityYard lacks FilterValues with 'animal' param");
		}
		MinUnits = FilterValues.GetValue(EntityData, "min", 0);
		MaxUnits = FilterValues.GetValue(EntityData, "max", 0);
		Map = GetData<ComponentMapObjectData>();
		YardSize = new Vector2(Map.MapSize.x, Map.MapSize.z);
		Anim = GetData<ComponentAnimatorData>();
	}

	public override void Start()
	{
		base.Start();
		for (int i = Units.Count; i < MinUnits; i++)
		{
			EntityAnimal entityAnimal = (EntityAnimal)EntityBase.Create(UnitType, base.ViewObjectPosition, null, Controller);
			entityAnimal.ViewObjectCreate();
			UnitAdd(entityAnimal);
		}
	}

	public bool UnitExist(EntityAnimal _unit)
	{
		return Units.Contains(_unit);
	}

	public virtual void UnitAdd(EntityAnimal _unit, bool _asNewUnit = true)
	{
		if (!(_unit == null) && !UnitExist(_unit) && Units.Count < MaxUnits)
		{
			if (_unit.Yard != null)
			{
				_unit.Yard.UnitRemove(_unit);
			}
			Units.Add(_unit);
			_unit.Parent = this;
			_unit.Yard = this;
			_unit.ViewObjectWorldPosition = GetYardPosition(_unit);
			ComponentJobQueueData data = _unit.GetData<ComponentJobQueueData>();
			data.OnProduceBegin += DidFed;
			data.OnProduceFinish += DidProduce;
			if (Anim != null)
			{
				data.OnProduceEnqueue += UpdateAnimation;
				data.OnProduceFinish += UpdateAnimation;
			}
		}
	}

	private void UpdateAnimation(ComponentJobQueueData _data, EntityJob _job)
	{
		Anim.SetBool("on", Units.Find((EntityAnimal t) => t.GetData<ComponentJobQueueData>().GotJob()) != null);
	}

	public virtual void UnitRemove(EntityAnimal _unit)
	{
		ComponentJobQueueData data = _unit.GetData<ComponentJobQueueData>();
		data.OnProduceBegin -= DidFed;
		data.OnProduceFinish -= DidProduce;
		Units.Remove(_unit);
		if (Anim != null)
		{
			data.OnProduceEnqueue -= UpdateAnimation;
			data.OnProduceFinish -= UpdateAnimation;
		}
	}

	private void DidFed(ComponentJobQueueData _componentJobQueueData, EntityJob _entityJob)
	{
		UpdateAnimation(null, null);
		this.OnFed.Execute((EntityAnimal)_componentJobQueueData.Entity);
	}

	private void DidProduce(ComponentJobQueueData _componentJobQueueData, EntityJob _entityJob)
	{
		this.OnProduce.Execute((EntityAnimal)_componentJobQueueData.Entity, _entityJob);
	}

	public UnitPath GetPath()
	{
		if (base.ViewObject == null)
		{
			return null;
		}
		PathData = base.ViewObject.GetComponentInChildren<UnitPathMono>();
		return (!(PathData != null)) ? null : PathData.Path;
	}

	public Vector3 GetYardPosition(EntityAnimal _except = null)
	{
		int num = 0;
		Vector3 vector = YardSize.RandomXZ(-0.4f, 0.4f);
		bool flag = false;
		while (num++ < 5)
		{
			UnitPath path = GetPath();
			if (path == null)
			{
				if (base.ViewObject != null)
				{
					List<UnitPathPosition> list = base.ViewObject.GetComponentsInChildren<UnitPathPosition>().ToList();
					if (list != null && list.Count > 0)
					{
						List<UnitPathPosition> list2 = list.FindAll((UnitPathPosition x) => !x.IsOccupied);
						if (list2.Count > 0)
						{
							UnitPathPosition random = list2.GetRandom();
							random.IsOccupied = true;
							if (_except != null)
							{
								_except.ViewObjectTransform.localRotation = random.transform.localRotation;
								_except.ViewObjectTransform.localScale = Vector3.Scale(_except.ViewObjectTransform.localScale, random.transform.localScale);
							}
							return random.Center;
						}
					}
				}
				flag = true;
			}
			else
			{
				UnitPathPosition random2 = PathData.DefaultPositions.FindAll((UnitPathPosition x) => !x.IsOccupied || (_except != null && x == _except.idlePosition)).GetRandom();
				if (random2 != null)
				{
					if (_except != null)
					{
						if (_except.idlePosition != null)
						{
							_except.idlePosition.IsOccupied = false;
						}
						random2.IsOccupied = true;
						_except.idlePosition = random2;
						_except.ViewObjectTransform.localScale = random2.transform.localScale;
					}
					return random2.Center;
				}
				UnitPathPosition random3 = path.GetRandom();
				vector = random3.GetRandomPoint();
				foreach (EntityAnimal unit in Units)
				{
					if (_except == unit || !((unit.ViewObjectWorldPosition - vector).sqrMagnitude < 0.8f))
					{
						continue;
					}
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				break;
			}
		}
		return vector;
	}

	protected override void OnViewEnable()
	{
		base.OnViewEnable();
		foreach (EntityAnimal unit in Units)
		{
			unit.ViewObjectCreate();
		}
		foreach (EntityAnimal unit2 in Units)
		{
			unit2.ViewObjectWorldPosition = GetYardPosition(unit2);
		}
		base.ViewObject.ChildNode.gameObject.AddComponent<SortingGroupSorter>();
		UpdateAnimation(null, null);
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		JsonArray jsonArray = new JsonArray(Units.Count);
		foreach (EntityAnimal unit in Units)
		{
			if (unit.Yard == this)
			{
				jsonArray.Add(unit.ID);
			}
		}
		jsonObject["un"] = jsonArray;
		return jsonObject;
	}

	public override void AfterDeserialize(JsonObject _data)
	{
		base.AfterDeserialize(_data);
		JsonArray jsonArray = _data.Get<JsonArray>("un");
		if (jsonArray == null)
		{
			return;
		}
		foreach (object item in jsonArray)
		{
			UnitAdd(Controller.GetEntityByID(item.Cast((ushort)0)) as EntityAnimal, false);
		}
	}
}
