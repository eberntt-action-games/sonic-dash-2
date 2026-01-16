using Foranj.SDK.Tutorial;

public class QuestActionsArrowsEnable : TutorialAction
{
	public new const string Name = "Misc/ArrowsEnable";

	public bool IsVisible = true;

	protected override void Begin()
	{
		FloatingGUI.SetVisible(base.Root, IsVisible);
		Complete();
	}
}
