using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using UnityEngine;

public class QuestLogicIncreasePopulation : QuestLogic<QuestLogicIncreasePopulation_Objective>
{
	public new const string Name = "Quests/IncreasePopulation";

	public new const string Description = "Поднять население на определенный уровень относительно текущих значений";

	[Tooltip("Если население тербуется поднять ниже, чем на данное значение - квест отменяется")]
	public int AbandonTreshold = 10;

	[Tooltip("Награда за квест за каждого нового жителя")]
	public ItemFloat[] RewardPerMan;

	public override int GetCost()
	{
		return base.Obj.TargetPopulation - base.Obj.StartPopulation;
	}

	public override Item[] GetBonusReward()
	{
		return RewardPerMan.Convert(GetCost());
	}

	public override bool ShouldAbandon()
	{
		return base.Obj.TargetPopulation - base.Obj.StartPopulation < AbandonTreshold;
	}

	protected override void OnStart()
	{
		Player.Current.Population.OnValuesChanged += Check;
	}

	protected override void OnOwnerEnd()
	{
		Player.Current.Population.OnValuesChanged -= Check;
	}

	private void Check()
	{
		onProgressUpdate.Execute();
		if (Player.Current.Population.Value >= base.Obj.TargetPopulation)
		{
			Complete();
		}
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		return new QuestActions.Objective(this, Language.Get("QuestIncreasePopulation", base.Obj.TargetPopulation.ToString()), Language.Get("QuestIncreasePopulation_hint"), Icons.people.GetSprite(), Mathf.Max(0, Player.Current.Population.Value - base.Obj.StartPopulation), base.Obj.TargetPopulation - base.Obj.StartPopulation);
	}

	public override void Show()
	{
		ShopWindow.Show(EntityCategory.House);
	}
}
