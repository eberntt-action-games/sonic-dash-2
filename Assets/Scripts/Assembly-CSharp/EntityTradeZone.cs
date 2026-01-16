using System;
using System.Collections;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Quests;
using UnityEngine;

public class EntityTradeZone : EntityBase, ITouristTarget
{
	private TaskData generator;

	private Vector3 size;

	public event Action OnTaskChanged;

	protected override void Init()
	{
		base.Init();
		generator = FilterValues.GetValue<TaskData>(EntityData, "tasks");
		if (generator == null)
		{
			Debug.LogError(string.Concat("Generator item for ", EntityData, " is not specified as filter with key 'tasks'."));
		}
		ComponentMapObjectData data = GetData<ComponentMapObjectData>();
		if (data != null)
		{
			data.ObjectType = MapObject.Type.Normal;
			data.IsDraggable = false;
			data.IsClickableSet(this, false, 100);
			size = data.MapSize;
		}
	}

	public virtual bool CanGetTask(EntityNPC entityNpc)
	{
		return EntityTourist.GetTourist(this) == null;
	}

	public QuestInfo GetTask(ItemData _preferedItem = null)
	{
		return base.Player.Tasks.AddQuest(generator);
	}

	public Vector3 GetTargetPosition()
	{
		return base.ViewObjectPosition + size.RandomXZ(-0.25f, 0.25f);
	}

	public Vector3 GetTargetNearPosition()
	{
		if (UnityEngine.Random.value >= 0.5f)
		{
			return base.ViewObjectWorldPosition + new Vector3((!(UnityEngine.Random.value >= 0.5f)) ? (0f - size.x) : size.x, 0f, (-0.5f + UnityEngine.Random.value) * size.z);
		}
		return base.ViewObjectWorldPosition + new Vector3((-0.5f + UnityEngine.Random.value) * size.x, 0f, (!(UnityEngine.Random.value >= 0.5f)) ? (0f - size.z) : size.z);
	}

	public IEnumerator TaskComplete(EntityTourist _target)
	{
		_target.CurrentEntityState = EntityState.IDLE;
		ComponentAnimatorData targetAnimData = _target.GetData<ComponentAnimatorData>();
		targetAnimData.SwitchToState((!(UnityEngine.Random.value < 0.5f)) ? "Joy2" : "Joy1");
		yield return null;
		yield return new WaitForSeconds(targetAnimData.TimeTillAnimationEnd + targetAnimData.AnimationLength * 2f);
		_target.CurrentEntityState = EntityState.NONE;
		yield return new WaitForSeconds(3f);
	}
}
