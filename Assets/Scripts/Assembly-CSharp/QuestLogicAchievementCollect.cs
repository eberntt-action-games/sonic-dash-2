using Foranj.SDK;
using Foranj.SDK.Quests;

public class QuestLogicAchievementCollect : QuestLogic
{
	public new const string Name = "Quests/AchievementCollect";

	public bool AbandonIfNoRewardsActive;

	public bool IsTaken { get; private set; }

	protected override void OnQuestBegin()
	{
		Player.Current.Achievements.OnGotReward += RewardTaken;
	}

	protected override void OnEnd()
	{
		Player.Current.Achievements.OnGotReward -= RewardTaken;
	}

	public override bool ShouldAbandon()
	{
		return AbandonIfNoRewardsActive && Player.Current.Achievements.GetDoneAchievementLevel() < 0;
	}

	private void RewardTaken(Achievement _achievement)
	{
		IsTaken = true;
		Complete();
	}

	protected override void OnStart()
	{
		if (IsTaken)
		{
			Complete();
			return;
		}
		Player.Current.Achievements.OnGotReward -= RewardTaken;
		Player.Current.Achievements.OnGotReward += RewardTaken;
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		return new QuestActions.Objective(this, "QuestAchievementCollect".Localize(), Player.Current.Achievements.AchievementBuildingType.icon, IsTaken);
	}

	public override void Show()
	{
		EntityView achievementBuilding = Player.Current.Achievements.AchievementBuilding;
		if (achievementBuilding != null)
		{
			ShowObject(achievementBuilding.gameObject);
		}
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		jsonObject["d"] = IsTaken;
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		IsTaken = _data.Get("d", false);
	}
}
