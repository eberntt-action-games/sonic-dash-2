using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;

public class TutorialConditionEntityCollected : TutorialCondition
{
	public new const string Name = "Conditions/OnEntityCollected";

	protected override void Begin()
	{
		EntityCollectable.OnCollected += Collected;
	}

	protected override void End()
	{
		EntityCollectable.OnCollected -= Collected;
	}

	private void Collected(EntityCollectable _entityCollectable)
	{
		foreach (EntityBase target in Owner.Targets)
		{
			if (target != _entityCollectable)
			{
				continue;
			}
			Complete();
			break;
		}
	}
}
