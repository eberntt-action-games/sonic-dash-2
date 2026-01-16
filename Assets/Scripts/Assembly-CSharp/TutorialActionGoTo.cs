using Foranj.SDK.Tutorial;

public class TutorialActionGoTo : TutorialAction
{
	public new const string Name = "Misc/GoTo";

	public TutorialStage Target;

	protected override void Begin()
	{
		Target.Owner.StateChange(Target);
	}
}
