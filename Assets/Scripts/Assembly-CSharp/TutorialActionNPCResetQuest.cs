using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;

public class TutorialActionNPCResetQuest : TutorialAction
{
	public new const string Name = "Misc/NPCResetQuest";

	protected override void Begin()
	{
		foreach (EntityBase target in Owner.Targets)
		{
			EntityCitizen entityCitizen = target as EntityCitizen;
			if (entityCitizen != null)
			{
				entityCitizen.GiveQuest();
			}
		}
		Complete();
	}
}
