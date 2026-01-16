using Foranj.SDK.Tutorial;

public class TutorialActionClearTarget : TutorialAction
{
	public new const string Name = "Targets/Clear";

	public new const string Description = "Сбрасывает список целей.";

	public bool ClearEntities = true;

	public bool ClearUIs = true;

	protected override void Begin()
	{
		if (ClearEntities)
		{
			Owner.Targets.Clear();
		}
		if (ClearUIs)
		{
			Owner.UITargets.Clear();
		}
		GameCamera.UpdateRestrictions();
		Complete();
	}
}
