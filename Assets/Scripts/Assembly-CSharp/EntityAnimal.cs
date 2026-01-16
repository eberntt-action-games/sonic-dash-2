using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;

[RequireComponent(typeof(ComponentJobQueue), typeof(ComponentAnimator), typeof(ComponentMapObject))]
public class EntityAnimal : EntityBase
{
	private EntityYard yard;

	private YardUnit _unit;

	private ComponentJobQueueData jobs;

	private ComponentAnimatorData anims;

	private Coroutine animRoutine;

	private static int IsHungry = Animator.StringToHash("IsHungry");

	private static int IsReady = Animator.StringToHash("IsReady");

	private static int Collect = Animator.StringToHash("Collect");

	private static int Click = Animator.StringToHash("Click");

	public bool PassAllClicksToYard;

	public EntityYard Yard
	{
		get
		{
			return yard;
		}
		set
		{
			yard = value;
			OnStateChanged(base.CurrentEntityState);
		}
	}

	public YardUnit unit
	{
		get
		{
			return _unit;
		}
		private set
		{
			_unit = value;
		}
	}

	public UnitPathPosition idlePosition { get; set; }

	protected override void Init()
	{
		base.Init();
		jobs = GetData<ComponentJobQueueData>();
		anims = GetData<ComponentAnimatorData>();
		jobs.OnProduceBegin += delegate
		{
			OnStateChanged(EntityState.PRODUCE);
		};
		jobs.OnProduceFinish += delegate
		{
			OnStateChanged(EntityState.IDLE);
		};
		jobs.OnDropClaimed += delegate
		{
			anims.SetBool(IsHungry, true);
			anims.SetBool(IsReady, false);
			anims.SetTrigger(Collect);
		};
		ComponentMapObjectData data = GetData<ComponentMapObjectData>();
		data.OnSelectSecond += delegate
		{
			if (animRoutine == null)
			{
				animRoutine = unit.StartCoroutine(clickAnim());
			}
		};
		data.IsDynamic = true;
	}

	private IEnumerator clickAnim()
	{
		unit.StopWalking();
		anims.SetTrigger(Click);
		yield return null;
		yield return new WaitForSeconds(unit.appearance.CurrentAnimationTime());
		animRoutine = null;
		base.CurrentEntityState = base.CurrentEntityState;
	}

	public override void Start()
	{
		base.Start();
		if (Yard == null)
		{
			EntityYard entityYard = FindYard();
			if (entityYard != null)
			{
				entityYard.UnitAdd(this);
			}
		}
	}

	private EntityYard FindYard()
	{
		List<EntityYard> list = Controller.GetEntities<EntityYard>().FindAll((EntityYard t) => t.UnitType == EntityData && t.Units.Count < t.MaxUnits);
		if (list.Count == 0)
		{
			list = Controller.GetEntities<EntityYard>().FindAll((EntityYard t) => t.UnitType == EntityData);
		}
		float num = float.MaxValue;
		EntityYard result = null;
		foreach (EntityYard item in list)
		{
			float sqrMagnitude = (item.ViewObjectWorldPosition - base.ViewObjectWorldPosition).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				result = item;
				num = sqrMagnitude;
			}
		}
		return result;
	}

	public static EntityYard FindYard(EntityData entityData, Vector3 worldPosition)
	{
		List<EntityYard> list = Player.Current.Entities.GetEntities<EntityYard>().FindAll((EntityYard t) => t.UnitType == entityData && t.Units.Count < t.MaxUnits);
		if (list.Count == 0)
		{
			return null;
		}
		float num = float.MaxValue;
		EntityYard result = null;
		foreach (EntityYard item in list)
		{
			float sqrMagnitude = (item.ViewObjectWorldPosition - worldPosition).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				result = item;
				num = sqrMagnitude;
			}
		}
		return result;
	}

	protected override EntityState OnStateChanged(EntityState _newState)
	{
		if (base.ViewObject == null)
		{
			return _newState;
		}
		if (animRoutine != null)
		{
			unit.StopCoroutine(animRoutine);
			animRoutine = null;
		}
		switch (_newState)
		{
		case EntityState.STATIC:
			unit.StopWalking();
			anims.SetBool(IsHungry, false);
			anims.SetBool(IsReady, false);
			break;
		case EntityState.PRODUCE:
			if (idlePosition != null)
			{
				idlePosition.IsOccupied = false;
				idlePosition = null;
			}
			anims.SetBool(IsHungry, false);
			anims.SetBool(IsReady, false);
			if (Yard != null && Yard.GetPath() != null)
			{
				unit.Set(Vector3.zero, Yard.YardSize.x - 0.25f, Yard.YardSize.y - 0.25f);
				unit.MoveAround(Yard.GetPath());
			}
			break;
		case EntityState.NONE:
		case EntityState.IDLE:
			unit.StopWalking();
			if (jobs.GotDrop())
			{
				anims.SetBool(IsHungry, false);
				anims.SetBool(IsReady, true);
			}
			else
			{
				anims.SetBool(IsHungry, true);
				anims.SetBool(IsReady, false);
			}
			if (Yard != null && Yard.PathData != null && Yard.PathData.DefaultPositions != null && Yard.PathData.DefaultPositions.Count != 0)
			{
				if (idlePosition != null)
				{
					idlePosition.IsOccupied = false;
					idlePosition = null;
				}
				base.ViewObjectWorldPosition = Yard.GetYardPosition(this);
			}
			anims.SetTrigger("Idle" + Random.Range(1, 4));
			break;
		}
		return _newState;
	}

	protected override GameObject ViewObjectInstantiate(EntityData _entity)
	{
		GameObject gameObject = Object.Instantiate(_entity.prefab);
		unit = gameObject.GetComponent<YardUnit>() ?? gameObject.gameObject.AddComponent<YardUnit>();
		unit.InitManual();
		return unit.gameObject;
	}

	protected override void OnViewEnable()
	{
		base.OnViewEnable();
		GameCamera.OnClickEntity += PassToYard;
	}

	protected override void OnViewDisable()
	{
		base.OnViewDisable();
		GameCamera.OnClickEntity -= PassToYard;
		animRoutine = null;
	}

	protected virtual Transform PassToYard(Transform _transform, bool _isLongPress)
	{
		if (!_isLongPress && !PassAllClicksToYard)
		{
			return _transform;
		}
		if (_transform != base.ViewObjectTransform)
		{
			return _transform;
		}
		return (!(Yard != null)) ? _transform : Yard.ViewObjectTransform;
	}
}
