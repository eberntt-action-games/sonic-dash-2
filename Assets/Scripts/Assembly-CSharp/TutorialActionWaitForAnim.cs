using System.Collections;
using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionWaitForAnim : TutorialAction
{
	public new const string Name = "Visual/WaitForAnim";

	protected override void Begin()
	{
		foreach (EntityBase target in Owner.Targets)
		{
			Animator viewComponentInChildren = target.GetViewComponentInChildren<Animator>();
			if (viewComponentInChildren != null)
			{
				StartCoroutine(WaitForAnim(viewComponentInChildren));
				return;
			}
		}
		foreach (GameObject uITarget in Owner.UITargets)
		{
			Animator componentInChildren = uITarget.GetComponentInChildren<Animator>();
			if (componentInChildren != null)
			{
				StartCoroutine(WaitForAnim(componentInChildren));
				return;
			}
		}
		Complete();
	}

	private IEnumerator WaitForAnim(Animator _anim)
	{
		yield return null;
		AnimatorStateInfo state = _anim.GetCurrentAnimatorStateInfo(0);
		yield return new WaitForSeconds(state.length * (1f - state.normalizedTime));
		Complete();
	}
}
