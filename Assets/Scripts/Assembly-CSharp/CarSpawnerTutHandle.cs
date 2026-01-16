using Foranj.SDK.Tutorial;

public class CarSpawnerTutHandle : TutorialAction
{
	public new const string Name = "CB/CarSpawnerStatus";

	public bool IsEnabled = true;

	protected override void Begin()
	{
		CarSpawner.Instance.IsEnabled = IsEnabled;
		Complete();
	}
}
