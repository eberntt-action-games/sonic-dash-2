using System;
using Foranj.SDK;

public class QuestLogicNameCity : QuestLogic
{
	public new const string Name = "Quests/NameCity";

	public new const string Description = "Требуется переименовать город для засчитывания задания";

	protected override void OnStart()
	{
		if (IsConditionsComplete())
		{
			Complete();
		}
		else
		{
			CityBillboard.OnNameChanged = (Action<string>)Delegate.Combine(CityBillboard.OnNameChanged, new Action<string>(CheckNameChanged));
		}
	}

	protected override void OnEnd()
	{
		CityBillboard.OnNameChanged = (Action<string>)Delegate.Remove(CityBillboard.OnNameChanged, new Action<string>(CheckNameChanged));
	}

	private bool IsConditionsComplete()
	{
		return !CityBillboard.IsDefaultName;
	}

	private void CheckNameChanged(string _s)
	{
		onProgressUpdate.Execute();
		if (IsConditionsComplete())
		{
			Complete();
		}
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		return new QuestActions.Objective(this, "QuestNameCity".Localize(), IsConditionsComplete());
	}

	public override void Show()
	{
		ShowObject(Player.Current.Entities.GetEntity("Billboard"), true);
	}
}
