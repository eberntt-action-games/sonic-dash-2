using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;

public class TutorialActionMermaidResetQuest : TutorialAction
{
	public new const string Name = "Behaviour/MermaidResetQuest";

	protected override void Begin()
	{
		foreach (EntityBase target in Owner.Targets)
		{
			EntityCutsceneMermaid entityCutsceneMermaid = target as EntityCutsceneMermaid;
			if (!(entityCutsceneMermaid == null))
			{
				entityCutsceneMermaid.GiveQuest();
			}
		}
		Complete();
	}
}
