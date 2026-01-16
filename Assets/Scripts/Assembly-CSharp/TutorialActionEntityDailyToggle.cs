using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;

public class TutorialActionEntityDailyToggle : TutorialAction
{
	public new const string Name = "Behaviour/EntityDaily_Toggle";

	public bool IsHidden;

	protected override void Begin()
	{
		foreach (EntityBase target in Owner.Targets)
		{
			EntityDaily entityDaily = target as EntityDaily;
			if (!(entityDaily == null))
			{
				entityDaily.IsForcedHidden = IsHidden;
			}
		}
		Complete();
	}
}
