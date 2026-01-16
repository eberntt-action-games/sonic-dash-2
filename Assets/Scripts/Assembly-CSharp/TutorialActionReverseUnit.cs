using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionReverseUnit : TutorialAction
{
	public new const string Name = "Visual/ReverseUnit";

	public bool IsReversed = true;

	protected override void Begin()
	{
		foreach (EntityBase target in Owner.Targets)
		{
			UnitAppearance viewComponent = target.GetViewComponent<UnitAppearance>();
			if (viewComponent != null)
			{
				viewComponent.Reverted = IsReversed;
			}
		}
		foreach (GameObject uITarget in Owner.UITargets)
		{
			UnitAppearance component = uITarget.GetComponent<UnitAppearance>();
			if (component != null)
			{
				component.Reverted = IsReversed;
			}
		}
		Complete();
	}
}
