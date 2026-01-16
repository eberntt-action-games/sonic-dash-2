using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionUnitNavigation : TutorialAction
{
	public new const string Name = "Misc/UnitNavigationMode";

	public bool UseNavigator = true;

	protected override void Begin()
	{
		foreach (EntityBase target in Owner.Targets)
		{
			if (!(target.ViewObject == null))
			{
				TownUnit component = target.ViewObject.GetComponent<TownUnit>();
				if (component != null)
				{
					component.MoveAroundWithNavigator = UseNavigator;
				}
			}
		}
		foreach (GameObject uITarget in Owner.UITargets)
		{
			TownUnit component2 = uITarget.GetComponent<TownUnit>();
			if (component2 != null)
			{
				component2.MoveAroundWithNavigator = UseNavigator;
			}
		}
		Complete();
	}
}
