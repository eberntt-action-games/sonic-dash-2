using Foranj.SDK.Tutorial;

public class TutorialActionSFX : TutorialAction
{
	public new const string Name = "Misc/SFX";

	public string Sound = string.Empty;

	protected override void Begin()
	{
		AudioController.Play(Sound);
		Complete();
	}
}
