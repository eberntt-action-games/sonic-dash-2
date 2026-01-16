using Foranj.SDK.Tutorial;

public class TouristSpawnerTutHandle : TutorialAction
{
	public new const string Name = "NY/TouristSpawnerStatus";

	public bool IsEnabled = true;

	protected override void Begin()
	{
		TouristSpawner.Instance.IsEnabled = IsEnabled;
		Complete();
	}
}
