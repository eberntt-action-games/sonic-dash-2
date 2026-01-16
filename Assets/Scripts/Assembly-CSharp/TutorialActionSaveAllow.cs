using Foranj.SDK;
using Foranj.SDK.Tutorial;

public class TutorialActionSaveAllow : TutorialAction
{
	public new const string Name = "Misc/SaveAllow";

	public bool IsAllowed;

	protected override void Begin()
	{
		Player.CanSave -= BlockSave;
		if (!IsAllowed)
		{
			Player.CanSave += BlockSave;
		}
		base.Root.OnStopEvent += OnRootComplete;
		Complete();
	}

	private void OnRootComplete(ITutorialStageController _tutorialStageController)
	{
		Player.CanSave -= BlockSave;
		base.Root.OnStopEvent -= OnRootComplete;
	}

	private static void BlockSave(ref bool _canSave)
	{
		_canSave = false;
	}
}
