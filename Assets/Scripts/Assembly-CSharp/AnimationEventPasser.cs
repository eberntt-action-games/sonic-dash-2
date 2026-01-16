using System;
using UnityEngine;

public class AnimationEventPasser : MonoBehaviour
{
	[SerializeField]
	protected bool singleUse;

	public Action OnAnimationEvent;

	public void SendAnimationEvent()
	{
		OnAnimationEvent.Execute();
		if (singleUse)
		{
			OnAnimationEvent = null;
		}
	}
}
