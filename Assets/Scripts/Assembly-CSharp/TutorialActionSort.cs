using Foranj.SDK.Tutorial;

public class TutorialActionSort : TutorialAction
{
	public new const string Name = "Targets/Sort";

	public TutorialActionSetTarget.OrderType Order = TutorialActionSetTarget.OrderType.CameraDistance;

	protected override void Begin()
	{
		TutorialActionSetTarget.SortTargets(Owner.Targets, Order);
		TutorialActionSetTarget.SortTargets(Owner.UITargets, Order);
		Complete();
	}
}
