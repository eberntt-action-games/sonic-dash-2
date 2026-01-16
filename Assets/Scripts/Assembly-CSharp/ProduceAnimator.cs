using UnityEngine;

public class ProduceAnimator : MonoBehaviour
{
	[SerializeField]
	private Animator personage;

	public void StartAnimate()
	{
		personage.Play("start");
	}

	public void StopAnimate()
	{
		personage.Play("end");
	}
}
