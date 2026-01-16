using Foranj.SDK.GUI;
using UnityEngine;

public class DropTargetSample : MonoBehaviour, IDropTarget
{
	public GameObject GetTarget()
	{
		return base.gameObject;
	}

	public Animator GetAnimator()
	{
		return null;
	}

	public string GetAnimatorDropTriggerName()
	{
		return null;
	}
}
