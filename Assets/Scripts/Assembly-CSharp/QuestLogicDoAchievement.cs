using Foranj.SDK;
using Foranj.SDK.Quests;

public class QuestLogicDoAchievement : QuestLogic
{
	public new const string Name = "Conditions/AchievementReady";

	protected override void OnQuestBegin()
	{
		base.OnQuestBegin();
		CheckForDone();
	}

	protected override void OnStart()
	{
		CheckForDone();
	}

	protected override void OnEnd()
	{
		Player.Current.Achievements.OnAchievementReady -= CheckForDone;
	}

	private bool IsDone()
	{
		return Player.Current.Achievements.Achivements.Find((Achievement t) => t.done) != null;
	}

	public void CheckForDone()
	{
		Player.Current.Achievements.OnAchievementReady -= CheckForDone;
		if (IsDone())
		{
			Complete();
		}
		else
		{
			Player.Current.Achievements.OnAchievementReady += CheckForDone;
		}
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		return new QuestActions.Objective(this, "QuestDoAchievement".Localize(), Player.Current.Achievements.AchievementBuildingType.icon, IsDone());
	}

	public override void Show()
	{
		EntityView achievementBuilding = Player.Current.Achievements.AchievementBuilding;
		if (achievementBuilding != null)
		{
			ShowObject(achievementBuilding.Entity);
		}
	}
}
