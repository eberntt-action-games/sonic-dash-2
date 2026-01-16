using Foranj.SDK.Tutorial;

public class TutorialActionAbandon : TutorialAction
{
	public new const string Name = "Quests/Abandon";

	protected override void Begin()
	{
		QuestActions questActions = base.Root as QuestActions;
		if (questActions != null)
		{
			if (questActions.Orders != null)
			{
				questActions.Orders.IsComplete = true;
				questActions.Orders.Stop();
			}
			questActions.Stop();
		}
		Complete();
	}
}
