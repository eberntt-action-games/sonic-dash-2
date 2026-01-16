using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class RandomAnimator : MonoBehaviour
{
	[SerializeField]
	private float triggerInterval = 2f;

	private Animator animator;

	private bool gotSwitch;

	public float TriggerInterval
	{
		get
		{
			return triggerInterval;
		}
		set
		{
			triggerInterval = ((!(value < 2f)) ? value : 2f);
		}
	}

	private void Awake()
	{
		animator = GetComponent<Animator>();
		gotSwitch = false;
		AnimatorControllerParameter[] parameters = animator.parameters;
		foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
		{
			if (animatorControllerParameter.name == "switch")
			{
				gotSwitch = true;
				break;
			}
		}
		StartCoroutine(switcher());
	}

	private IEnumerator switcher()
	{
		animator.SetFloat("random", Random.value);
		yield return new WaitForSeconds(triggerInterval * (1f + Random.value));
		while (true)
		{
			animator.SetFloat("random", Random.value);
			if (gotSwitch)
			{
				animator.SetTrigger("switch");
			}
			yield return new WaitForSeconds(triggerInterval * (0.85f + 0.3f * Random.value));
		}
	}
}
