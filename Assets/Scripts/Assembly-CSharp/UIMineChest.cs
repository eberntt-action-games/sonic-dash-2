using System.Collections;
using UnityEngine;

public class UIMineChest : UIMineItem
{
	public Animator Anim;

	public UIMineItem InsidesPrefab;

	protected override IEnumerator PlayGatherAnimator(ResourceIndicator _target)
	{
		Anim.Play("open");
		yield return null;
		AnimatorStateInfo state = Anim.GetCurrentAnimatorStateInfo(0);
		yield return new WaitForSeconds(state.length * (1f - state.normalizedTime));
		UIMineItem obj = Object.Instantiate(InsidesPrefab.gameObject).GetComponent<UIMineItem>();
		obj.transform.SetParent(base.transform.parent, true);
		obj.transform.position = base.transform.position;
		obj.Init(base.Target);
		yield return obj.PlayGather(_target);
		float time = 0f;
		while (time < 1f)
		{
			time = Mathf.Min(1f, time + Time.deltaTime);
			base.transform.localScale = Vector3.one * Easing.easeInOutCirc(1f, 0f, time);
			yield return null;
		}
		Object.Destroy(base.gameObject);
	}
}
