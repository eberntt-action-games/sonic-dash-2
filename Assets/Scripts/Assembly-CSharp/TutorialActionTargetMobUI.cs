using Foranj.SDK.GUI;
using Foranj.SDK.Tutorial;

public class TutorialActionTargetMobUI : TutorialAction
{
	public new const string Name = "CB/TargetUIMobs";

	public bool Needs = true;

	public bool Mobs = true;

	public bool ShowButton;

	protected override void Begin()
	{
		UIMobsInterface window = GUIManager.Instance.GetWindow<UIMobsInterface>();
		if (window == null)
		{
			Complete();
			return;
		}
		if (Needs)
		{
			Owner.UITargets.Add(window.needs);
		}
		if (Mobs)
		{
			Owner.UITargets.Add(window.mobParent);
		}
		GameCamera.UpdateRestrictions();
		Complete();
	}
}
