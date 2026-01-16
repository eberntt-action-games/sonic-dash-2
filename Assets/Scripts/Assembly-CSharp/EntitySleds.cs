using Foranj.SDK.Entities;
using Foranj.SDK.Quests;
using UnityEngine;

public class EntitySleds : EntityBoard
{
	private EntitySanta santa;

	protected override void Init()
	{
		base.Init();
		base.OnQuestComplete += SendSanta;
		if (DoPendRewards)
		{
			base.OnCollectReward += SummonSanta;
		}
		else
		{
			base.OnAvailable += SummonSanta;
		}
	}

	private void SummonSanta()
	{
		if (santa == null)
		{
			EntityBase.Create((EntityData)EntityDatabase.instance.GetByBehaviour<EntitySanta>().First(), Vector3.zero, null, Controller);
		}
		if (santa != null && santa.ViewObject == null)
		{
			if (santa.CurrentEntityState != EntityState.IDLE)
			{
				santa.ViewObjectCreate(GetData<ComponentMapObjectData>().PreEntrancePosition());
			}
			else
			{
				santa.ViewObjectCreate();
			}
		}
	}

	private void SummonSanta(bool _isSuccess)
	{
		if (!_isSuccess)
		{
			return;
		}
		base.ViewObject.CallTimeout(delegate
		{
			if (base.Vehicle == null || base.Vehicle.available)
			{
				SummonSanta();
			}
		}, 2f);
	}

	private void SendSanta(EntityBoard _entityBoard, QuestInfo _questInfo)
	{
		if (santa != null)
		{
			ClickerObjectBase.PlayPuff(santa.ViewObjectWorldPosition);
			santa.ViewObjectDestroy();
		}
	}

	public override void Start()
	{
		base.Start();
		santa = base.Player.Entities.GetEntity<EntitySanta>();
		if (DoPendRewards)
		{
			if (santa != null)
			{
				santa.OnThisEntityVisibility += DisableSanta;
			}
			else
			{
				EntityBase.OnEntityCreate += FindSanta;
			}
		}
	}

	private void FindSanta(EntityBase _entityBase)
	{
		EntitySanta entitySanta = _entityBase as EntitySanta;
		if (entitySanta != null)
		{
			santa = entitySanta;
			santa.OnThisEntityVisibility += DisableSanta;
			EntityBase.OnEntityCreate -= FindSanta;
		}
	}

	private void DisableSanta(EntityView _entityView, bool _b)
	{
		if (_b && Rewards.Count > 0)
		{
			santa.ViewObjectDestroy();
		}
	}

	public override void Destroy(bool _isClearing = false, bool _removeViewObject = true)
	{
		if (DoPendRewards && santa != null)
		{
			santa.OnThisEntityVisibility -= DisableSanta;
		}
		EntityBase.OnEntityCreate -= FindSanta;
		santa = null;
		base.Destroy(_isClearing, _removeViewObject);
	}
}
