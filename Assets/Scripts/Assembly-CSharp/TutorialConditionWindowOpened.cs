using Foranj.SDK.GUI;
using Foranj.SDK.Tutorial;

public class TutorialConditionWindowOpened : TutorialCondition
{
	public new const string Name = "Conditions/WindowOpen";

	public WindowBase Target;

	protected override void Begin()
	{
		if (Target != null && Target.IsOpened)
		{
			Complete();
		}
		else
		{
			GUIManager.OnWindowOpened += Check;
		}
	}

	protected override void End()
	{
		GUIManager.OnWindowOpened -= Check;
	}

	private void Check(WindowBase _windowBase)
	{
		if (_windowBase == Target || Target == null)
		{
			Complete();
		}
	}
}
