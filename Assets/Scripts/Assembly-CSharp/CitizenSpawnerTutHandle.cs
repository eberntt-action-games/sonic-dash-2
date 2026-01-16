using Foranj.SDK.Tutorial;

public class CitizenSpawnerTutHandle : TutorialAction
{
	public new const string Name = "CB/CitizenSpawnerStatus";

	public bool IsEnabled = true;

	protected override void Begin()
	{
		CitizenSpawner.Instance.IsEnabled = IsEnabled;
		Complete();
	}
}
