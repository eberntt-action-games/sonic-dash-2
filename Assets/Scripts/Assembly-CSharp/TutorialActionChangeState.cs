using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;

public class TutorialActionChangeState : TutorialAction
{
	public new const string Name = "Entities/ChangeState";

	public EntityState NewState;

	protected override void Begin()
	{
		foreach (EntityBase target in Owner.Targets)
		{
			target.CurrentEntityState = NewState;
		}
		Complete();
	}
}
