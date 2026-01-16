using System.Collections;
using UnityEngine;

public abstract class ScreenTransition : MonoBehaviour
{
	public delegate void EventHandler();

	protected new GameObject gameObject;

	public bool done { get; protected set; }

	protected virtual void Awake()
	{
		gameObject = base.gameObject;
		gameObject.SetActive(false);
	}

	public void StartTransition(EventHandler onSwap)
	{
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(true);
		}
		StopCoroutine(TransitionRoutine(onSwap));
		StartCoroutine(TransitionRoutine(onSwap));
	}

	protected abstract IEnumerator TransitionRoutine(EventHandler onSwap);
}
