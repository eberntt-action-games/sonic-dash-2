using Foranj.SDK;
using Foranj.SDK.Tutorial;

public class TutorialActionSave : TutorialAction
{
	public new const string Name = "Misc/SaveGame";

	protected override void Begin()
	{
		Player.Current.Save(true);
		Complete();
	}
}
