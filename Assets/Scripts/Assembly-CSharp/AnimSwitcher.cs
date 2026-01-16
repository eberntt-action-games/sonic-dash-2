using UnityEngine;

public class AnimSwitcher : BatchAnimatorBase
{
	public Animator[] Targets;

	public string OffAnim;

	public string OnAnim;

	private void OnEnable()
	{
		Animator[] targets = Targets;
		foreach (Animator animator in targets)
		{
			animator.Play(OffAnim);
		}
	}

	public override Coroutine Show()
	{
		Animator[] targets = Targets;
		foreach (Animator animator in targets)
		{
			animator.Play(OnAnim);
		}
		return null;
	}
}
