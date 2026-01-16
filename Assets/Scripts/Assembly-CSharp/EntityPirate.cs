using Foranj.SDK.Entities;

public class EntityPirate : EntityCitizen
{
	private readonly int level = 9;

	protected override void Init()
	{
		base.Init();
		base.map.OnSelectFirst += OnSelectFirst;
	}

	private bool OnSelectFirst(bool isCurrent)
	{
		if (base.Player.level < level)
		{
			SoaringText.instance.Init(level, 0f);
			return true;
		}
		return false;
	}

	protected override void OnViewEnable()
	{
		base.OnViewEnable();
		base.ViewObjectPosition = base.Player.Entities.GetEntities<EntityPirateZone>().GetRandom().ViewObjectPosition;
	}

	protected override bool CanTakeQuest()
	{
		return base.Quest == null && MainGenerator != null && base.Player.Tasks.GotPremade(MainGenerator);
	}

	protected override void GetTarget(EntityBase prevTarget)
	{
		base.Target = base.Player.Entities.GetEntities<EntityPirateZone>().Except(new EntityPirateZone[1] { prevTarget as EntityPirateZone }).GetRandom();
	}

	protected override void OnStop(Unit _unit)
	{
		if (!_unit.IsMoving)
		{
			if (isMoving)
			{
				isMoving = false;
				base.map.IsClickableReset(this);
				EntityNPC.onGlobalArrived.Execute(this);
				onArrived.Execute(this);
			}
			base.Target = null;
			PlayHello(_unit.appearance.IdleAnimationStates.GetRandom());
		}
	}
}
