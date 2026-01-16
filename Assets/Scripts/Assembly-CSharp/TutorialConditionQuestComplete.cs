using Foranj.SDK;
using Foranj.SDK.Tutorial;

public class TutorialConditionQuestComplete : TutorialCondition
{
	public new const string Name = "Conditions/OnQuestComplete";

	public QuestData Quest;

	public bool ExecuteIfAlreadyComplete = true;

	public bool ExecuteAfterComplete = true;

	protected override string Autoname()
	{
		return base.Autoname() + ((!(Quest != null)) ? string.Empty : (": " + Quest.name));
	}

	protected override void Begin()
	{
		if (Quest == null)
		{
			Complete();
		}
		else if (ExecuteIfAlreadyComplete && Player.Current.Quests.IsComplete(Quest))
		{
			Complete();
		}
		else if (ExecuteAfterComplete)
		{
			CBQuestManager.OnQuestComplete += CheckComplete;
		}
	}

	protected override void End()
	{
		CBQuestManager.OnQuestComplete -= CheckComplete;
	}

	private void CheckComplete(QuestActionsOrder _questActionsOrder)
	{
		if (_questActionsOrder.OwnerQuest == Quest)
		{
			Complete();
		}
	}
}
