using System.Collections;
using UnityEngine;

public class RandomAnimatorController : MonoBehaviour
{
	[SerializeField]
	private Animator myAnimator;

	public float timeDelay = 8f;

	public int maxAnimCount = 5;

	private void StartRandomAnimation()
	{
		int num = Random.Range(1, maxAnimCount);
		myAnimator.CrossFade(num.ToString(), 0f);
	}

	private IEnumerator UpdateAnimation()
	{
		while (true)
		{
			StartRandomAnimation();
			yield return new WaitForSeconds(timeDelay);
		}
	}

	private void Start()
	{
		StartCoroutine(UpdateAnimation());
	}
}
