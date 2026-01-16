using Foranj.SDK.Tutorial;

public class TutorialActionDropSecondaryTargets : TutorialAction
{
	public new const string Name = "Targets/DropSecondary";

	protected override void Begin()
	{
		for (int num = Owner.Targets.Count - 1; num > 0; num--)
		{
			Owner.Targets.RemoveAt(num);
		}
		GameCamera.UpdateRestrictions();
		Complete();
	}
}
