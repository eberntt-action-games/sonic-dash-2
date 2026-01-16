using Foranj.SDK;
using Foranj.SDK.Tutorial;

public class TutorialConditionShipReturn : TutorialCondition
{
	public new const string Name = "Conditions/ShipReturn";

	protected override void Begin()
	{
		Player.Current.Entities.GetEntity<EntityPort>().OnShipReturn += OnShipReturn;
	}

	private void OnShipReturn()
	{
		Complete();
	}
}
