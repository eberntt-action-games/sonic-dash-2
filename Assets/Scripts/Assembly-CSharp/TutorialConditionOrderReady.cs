using Foranj.SDK.Entities;
using Foranj.SDK.Quests;
using Foranj.SDK.Tutorial;

public class TutorialConditionOrderReady : TutorialCondition
{
	public new const string Name = "Behaviour/EntityBoard_GotReward";

	private EntityBoard target;

	public bool RequiredAvailable = true;

	protected override void Begin()
	{
		target = (EntityBoard)Owner.Targets.Find((EntityBase t) => t is EntityBoard);
		Check();
		if (!base.IsComplete)
		{
			target.OnAvailable += Check;
			target.OnQuestComplete += Check;
		}
	}

	private void Check(EntityBoard _entityBoard, QuestInfo _questInfo)
	{
		Check();
	}

	private void Check()
	{
		if (target == null || (target.Rewards.Count > 0 && (target.IsAvailable || !RequiredAvailable)))
		{
			Complete();
		}
	}

	protected override void End()
	{
		if (target != null)
		{
			target.OnAvailable -= Check;
			target.OnQuestComplete -= Check;
		}
	}
}
