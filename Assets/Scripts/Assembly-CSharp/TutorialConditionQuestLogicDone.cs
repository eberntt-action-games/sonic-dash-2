using Foranj.SDK.Tutorial;

public class TutorialConditionQuestLogicDone : TutorialCondition
{
	public new const string Name = "Conditions/QuestLogicDone";

	public QuestLogic Target;

	protected override void Begin()
	{
		if (Target.GetObjectivesInfo().IsComplete)
		{
			Complete();
		}
		else
		{
			Target.OnProgressUpdate += CheckComplete;
		}
	}

	protected override void End()
	{
		Target.OnProgressUpdate -= CheckComplete;
	}

	private void CheckComplete()
	{
		if (Target.GetObjectivesInfo().IsComplete)
		{
			Complete();
		}
	}
}
