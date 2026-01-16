using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionBlockAnim : TutorialAction
{
	public new const string Name = "Visual/AllowAnim";

	public bool IsEnabled = true;

	protected override string Autoname()
	{
		return "AllowAnim: " + IsEnabled;
	}

	protected override void Begin()
	{
		foreach (EntityBase target in Owner.Targets)
		{
			PlayOn(target.ViewGameObject);
		}
		foreach (GameObject uITarget in Owner.UITargets)
		{
			PlayOn(uITarget);
		}
		Complete();
	}

	private void PlayOn(GameObject _target)
	{
		if (_target == null)
		{
			return;
		}
		Animator componentInChildren = _target.GetComponentInChildren<Animator>();
		if (componentInChildren != null)
		{
			componentInChildren.enabled = IsEnabled;
			return;
		}
		SkeletonAnimation componentInChildren2 = _target.GetComponentInChildren<SkeletonAnimation>();
		if (componentInChildren2 != null)
		{
			componentInChildren2.enabled = IsEnabled;
		}
		else
		{
			Debug.LogWarning("Object " + _target.name + " does not have MechAnim/Spine animator components!");
		}
	}
}
