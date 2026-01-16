using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionPlayAnim : TutorialAction
{
	public enum Mode
	{
		Animation = 0,
		Trigger = 1,
		Bool = 2
	}

	public new const string Name = "Visual/PlayAnim";

	public string AnimationName = "idle";

	public Mode UsageMode;

	[ConditionVisible("UsageMode", "Bool")]
	public bool IsEnabled = true;

	protected override string Autoname()
	{
		return "PlayAnim: " + AnimationName;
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
			int num = Animator.StringToHash(AnimationName);
			switch (UsageMode)
			{
			case Mode.Animation:
				if (componentInChildren.HasState(0, num))
				{
					componentInChildren.Play(num);
				}
				else
				{
					Debug.LogWarning("Object " + _target.name + " does not have animaion with name " + AnimationName);
				}
				break;
			case Mode.Trigger:
				componentInChildren.SetTrigger(num);
				break;
			case Mode.Bool:
				componentInChildren.SetBool(num, IsEnabled);
				break;
			}
		}
		else
		{
			SkeletonAnimation componentInChildren2 = _target.GetComponentInChildren<SkeletonAnimation>();
			if (componentInChildren2 != null)
			{
				componentInChildren2.AnimationName = AnimationName;
			}
			else
			{
				Debug.LogWarning("Object " + _target.name + " does not have MechAnim/Spine animator components!");
			}
		}
	}
}
