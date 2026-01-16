using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionUnitSpeed : TutorialAction
{
	public new const string Name = "Misc/UnitSetSpeed";

	public float Speed = 1f;

	protected override void Begin()
	{
		foreach (EntityBase target in Owner.Targets)
		{
			Apply(target.ViewGameObject);
		}
		foreach (GameObject uITarget in Owner.UITargets)
		{
			Apply(uITarget);
		}
		Complete();
	}

	private void Apply(GameObject _object)
	{
		TownUnit townUnit = ((!(_object != null)) ? null : _object.GetComponent<TownUnit>());
		if (!(townUnit == null))
		{
			townUnit.Speed = Speed;
		}
	}
}
