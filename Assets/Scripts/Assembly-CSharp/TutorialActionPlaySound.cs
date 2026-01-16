using Foranj.SDK.Tutorial;

public class TutorialActionPlaySound : TutorialAction
{
	public new const string Name = "Visual/PlaySound";

	public string SoundName = "Exp";

	protected override string Autoname()
	{
		return "PlaySound: " + SoundName;
	}

	protected override void Begin()
	{
		AudioController.Play(SoundName);
		Complete();
	}
}
