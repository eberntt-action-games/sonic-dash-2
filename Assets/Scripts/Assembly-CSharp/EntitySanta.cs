using Foranj.SDK.Entities;

public class EntitySanta : EntityCitizen
{
	protected override void Init()
	{
		base.Init();
		base.IsTemporary = false;
	}

	protected override bool CanTakeQuest()
	{
		return base.Quest == null && base.Player.Tasks.GotPremade(MainGenerator);
	}

	protected override void CompleteQuest()
	{
		base.CompleteQuest();
		TakeQuest();
	}

	protected override void OnStop(Unit _unit)
	{
		if (isMoving)
		{
			isMoving = false;
			base.map.IsClickableReset(this);
			EntityNPC.onGlobalArrived.Execute(this);
			onArrived.Execute(this);
		}
		base.Target = null;
		PlayHello(unit.appearance.IdleAnimationStates.GetRandom());
		if (base.Quest != null && EntityNPC.onQuestRemind != null && _unit != null)
		{
			EntityNPC.onQuestRemind(this, base.Quest, true);
		}
	}

	protected override void OnAfterStateChanged(EntityState _newState)
	{
		if (base.ViewObject == null || base.IsInitializing)
		{
			return;
		}
		if (_newState == EntityState.IDLE)
		{
			DisapplyOnStop();
			MoveStop();
			if (base.Player.Loaded)
			{
				TakeQuest();
			}
		}
		else
		{
			StartMoving();
			if (base.Player.Loaded)
			{
				TakeQuest();
			}
		}
	}
}
