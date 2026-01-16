using System.Collections;
using UnityEngine;

public class BlackoutScreenTransition : ScreenTransition
{
	public static BlackoutScreenTransition instance;

	private CanvasGroup canvasGroup;

	private FloatLinearTweener alphaTweener;

	protected override void Awake()
	{
		base.Awake();
		instance = this;
		canvasGroup = GetComponent<CanvasGroup>();
		alphaTweener = gameObject.AddComponent<FloatLinearTweener>();
		alphaTweener.Set(0f, 0f, 1f, 2.5f, 1.5f, delegate(float value)
		{
			canvasGroup.alpha = value;
		});
		alphaTweener.ResetToBeginning();
		gameObject.SetActive(false);
	}

	private void OnDestroy()
	{
		instance = null;
	}

	protected override IEnumerator TransitionRoutine(EventHandler onSwap)
	{
		base.done = false;
		alphaTweener.PlayForward();
		while (alphaTweener.value < 1f)
		{
			yield return null;
		}
		yield return null;
		if (onSwap != null)
		{
			onSwap();
		}
		yield return null;
		base.done = true;
		alphaTweener.PlayReverse();
		while (alphaTweener.value > 0f)
		{
			yield return null;
		}
		gameObject.SetActive(false);
	}
}
