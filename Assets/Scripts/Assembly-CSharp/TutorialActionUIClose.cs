using Foranj.SDK.GUI;
using Foranj.SDK.Tutorial;

public class TutorialActionUIClose : TutorialAction
{
	public new const string Name = "Windows/CloseWindow";

	public WindowBase Target;

	protected override void Begin()
	{
		if (Target == null)
		{
			GUIManager.Instance.CloseAllWindows(true);
		}
		else if (Target.IsOpened)
		{
			Target.Close();
		}
		Complete();
	}
}
