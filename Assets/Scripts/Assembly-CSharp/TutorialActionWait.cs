using System.Collections;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionWait : TutorialAction
{
	public new const string Name = "Misc/Wait";

	public float Seconds = 1f;

	protected override string Autoname()
	{
		return base.Autoname() + " for " + Seconds + " seconds";
	}

	protected override void Begin()
	{
		StartCoroutine(WaitForComplete());
	}

	protected override void End()
	{
		StopAllCoroutines();
	}

	private IEnumerator WaitForComplete()
	{
		yield return (!(Seconds > 0f)) ? null : new WaitForSeconds(Seconds);
		Complete();
	}
}
