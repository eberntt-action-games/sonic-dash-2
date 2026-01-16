using Foranj.SDK;
using Foranj.SDK.Quests;
using Foranj.SDK.Tutorial;

public class TutorialActionResetPremades : TutorialAction
{
	public new const string Name = "Misc/ResetPremades";

	public TaskData Data;

	protected override void Begin()
	{
		foreach (PremadeQuest premadeQuest in Data.PremadeQuests)
		{
			Player.Current.Tasks.ResetCompletionFlag(premadeQuest.ComplexID);
		}
		Complete();
	}
}
