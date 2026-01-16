using System.Collections;
using UnityEngine;

public abstract class Tweener : MonoBehaviour
{
	public delegate void EventHandler(bool direction);

	public delegate bool TweenEventHandler();

	public EventHandler onFinished;

	protected TweenEventHandler tweenFunc;

	public bool done { get; protected set; }

	public bool direction { get; protected set; }

	protected virtual void Awake()
	{
		done = true;
		direction = false;
	}

	public virtual void ResetToBeginning()
	{
		direction = false;
		Stop();
	}

	public virtual void SetToFinished()
	{
		direction = true;
		Stop();
	}

	public virtual void PlayForward()
	{
		direction = true;
		tweenFunc = TweenForward;
		if (done && base.gameObject.activeInHierarchy)
		{
			StartCoroutine(TweenRoutine());
		}
	}

	public virtual void PlayReverse()
	{
		direction = false;
		tweenFunc = TweenReverse;
		if (done && base.gameObject.activeInHierarchy)
		{
			StartCoroutine(TweenRoutine());
		}
	}

	protected virtual IEnumerator TweenRoutine()
	{
		done = false;
		yield return new WaitForEndOfFrame();
		while (!done)
		{
			if (tweenFunc())
			{
				done = true;
				if (onFinished != null)
				{
					onFinished(direction);
				}
				break;
			}
			yield return null;
		}
	}

	public virtual void Stop()
	{
		done = true;
		StopAllCoroutines();
	}

	protected abstract bool TweenForward();

	protected abstract bool TweenReverse();

	public abstract void ApplyValue();
}
