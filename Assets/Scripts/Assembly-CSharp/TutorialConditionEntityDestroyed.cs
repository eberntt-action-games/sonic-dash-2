using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;

public class TutorialConditionEntityDestroyed : TutorialCondition
{
	public new const string Name = "Conditions/EntityDestroyed";

	protected override void Begin()
	{
		EntityBase.OnEntityDestroy += Destroyed;
	}

	private void Destroyed(EntityBase _entityBase, bool _b)
	{
		if (Owner.Targets.Contains(_entityBase))
		{
			Complete();
		}
	}

	protected override void End()
	{
		EntityBase.OnEntityDestroy -= Destroyed;
	}
}
