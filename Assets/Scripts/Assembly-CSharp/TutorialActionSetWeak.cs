using Foranj.SDK.Tutorial;

public class TutorialActionSetWeak : TutorialAction
{
	public new const string Name = "Misc/SetWeak";

	public new const string Description = "Слабые туториалы не препятствуют сохранению игры.";

	public bool IsWeak = true;

	protected override void Begin()
	{
		Owner.IsWeak = IsWeak;
		Complete();
	}
}
