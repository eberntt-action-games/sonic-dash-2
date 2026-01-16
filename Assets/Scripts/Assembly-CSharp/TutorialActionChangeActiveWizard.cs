using Foranj.SDK;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionChangeActiveWizard : TutorialAction
{
	public new const string Name = "Visual/ChangeActiveWizard";

	[SerializeField]
	private bool active;

	protected override void Begin()
	{
		EntityTrader entity = Player.Current.Entities.GetEntity<EntityTrader>();
		if (entity == null)
		{
			Debug.LogError("WizardStore not found");
			Complete();
			return;
		}
		EntityTraderView viewComponentInChildren = entity.GetViewComponentInChildren<EntityTraderView>();
		if (viewComponentInChildren == null)
		{
			Debug.LogError("View not found");
			Complete();
		}
		else
		{
			viewComponentInChildren.SetIdle(active);
			Complete();
		}
	}
}
