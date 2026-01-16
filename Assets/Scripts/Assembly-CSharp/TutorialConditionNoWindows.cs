using Foranj.SDK.GUI;
using Foranj.SDK.Tutorial;

public class TutorialConditionNoWindows : TutorialCondition
{
	public new const string Name = "Conditions/NoWindowsOpened";

	public bool IgnoreDrag = true;

	public bool IgnorePopup = true;

	public bool IgnoreRestrictions = true;

	protected override void Begin()
	{
		GUIManager.Instance.CallInQueue(base.Complete, IgnoreDrag, IgnorePopup, IgnoreRestrictions);
	}
}
