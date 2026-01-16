using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;

public class QuestLogicClearGarbage : QuestLogic<QuestLogicClearGarbage_Objective>
{
	public new const string Name = "Quests/ClearGarbage";

	public new const string Description = "Очистить определенный процент мусора на карте";

	public ItemFloat[] RewardPerClick;

	protected override void OnQuestBegin()
	{
		base.OnQuestBegin();
		EntityCollectable.OnCollected += OnRemoved;
	}

	public override bool ShouldAbandon()
	{
		return base.Obj.GarbageCount < base.Obj.MinAmount;
	}

	protected override void OnStart()
	{
		if (base.Obj.Progress >= base.Obj.GarbageCount)
		{
			Complete();
		}
	}

	protected override void OnEnd()
	{
		EntityCollectable.OnCollected -= OnRemoved;
	}

	private void OnRemoved(EntityCollectable _entityGarbage)
	{
		if (_entityGarbage.Lives <= 0 && (base.Obj.Entities.Length == 0 || base.Obj.Entities.Contains(_entityGarbage.EntityData)))
		{
			base.Obj.Progress++;
			onProgressUpdate.Execute();
			if (base.Obj.Progress >= base.Obj.GarbageCount)
			{
				Complete();
			}
		}
	}

	public override int GetCost()
	{
		return base.Obj.GarbageCount * 2;
	}

	public override Item[] GetBonusReward()
	{
		return RewardPerClick.Convert(GetCost());
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		return new QuestActions.Objective(this, Language.Get("QuestClearGarbage"), Language.Get("QuestClearGarbage_hint"), DefaultIcon, base.Obj.Progress, base.Obj.GarbageCount);
	}

	public override void Show()
	{
		ShowObject(Player.Current.Entities.GetEntities((EntityBase e) => e is EntityGarbage && e.GetData<ComponentMapObjectData>().IsClickable && (base.Obj.Entities.Length == 0 || base.Obj.Entities.Contains(e.EntityData))));
	}
}
