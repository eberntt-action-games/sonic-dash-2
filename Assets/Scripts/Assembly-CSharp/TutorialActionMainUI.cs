using Foranj.SDK.Tutorial;

public class TutorialActionMainUI : TutorialAction
{
	public new const string Name = "Windows/ShowHideMainUI";

	public bool Show;

	protected override void Begin()
	{
		UIEventManager.SetUIHidden(!Show);
		if (!Show)
		{
		}
		Complete();
	}
}
