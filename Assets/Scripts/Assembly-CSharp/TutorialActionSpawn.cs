using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionSpawn : TutorialAction
{
	public enum Option
	{
		Entity = 0,
		GameObject = 1
	}

	public new const string Name = "Entities/Spawn";

	public Option SpawnType;

	public bool SetTarget;

	public bool CheckExisting = true;

	[DatabaseEntryFilter]
	public EntityData Entity;

	public GameObject Object;

	[Tooltip("Количество сущностей, которые должны быть на карте.")]
	public byte Count = 1;

	[VectorPositioner]
	public Vector3 Position;

	private static Dictionary<ITutorialStageController, List<GameObject>> SpawnPool = new Dictionary<ITutorialStageController, List<GameObject>>();

	protected override void Begin()
	{
		Vector3 position = Position;
		if (SetTarget)
		{
			Owner.Targets.Clear();
			Owner.UITargets.Clear();
		}
		switch (SpawnType)
		{
		case Option.Entity:
		{
			List<EntityBase> entities = Player.Current.Entities.GetEntities(Entity);
			for (int num2 = Count - 1; num2 >= (CheckExisting ? entities.Count : 0); num2--)
			{
				EntityBase entityBase = EntityBase.Create(Entity, position);
				if (SetTarget)
				{
					Owner.Targets.Add(entityBase);
				}
				entityBase.ViewObjectCreate();
			}
			if (!CheckExisting)
			{
				break;
			}
			foreach (EntityBase item in entities)
			{
				item.ViewObjectCreate(position);
				if (SetTarget)
				{
					Owner.Targets.Add(item);
				}
			}
			break;
		}
		case Option.GameObject:
		{
			base.Root.OnStopEvent -= RootOnStop;
			base.Root.OnStopEvent += RootOnStop;
			List<GameObject> orNew = SpawnPool.GetOrNew(base.Root);
			for (int num = Count - 1; num >= 0; num--)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(Object);
				gameObject.transform.position = position;
				orNew.Add(gameObject);
				if (SetTarget)
				{
					Owner.UITargets.Add(gameObject);
				}
			}
			break;
		}
		}
		if (SetTarget)
		{
			GameCamera.UpdateRestrictions();
		}
		Complete();
	}

	private static void RootOnStop(ITutorialStageController _tutorialStageController)
	{
		_tutorialStageController.OnStopEvent -= RootOnStop;
		List<GameObject> orDefault = SpawnPool.GetOrDefault(_tutorialStageController);
		if (orDefault == null)
		{
			return;
		}
		foreach (GameObject item in orDefault)
		{
			if (item != null)
			{
				UnityEngine.Object.Destroy(item);
			}
		}
		SpawnPool.Remove(_tutorialStageController);
	}
}
