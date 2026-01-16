using UnityEngine;

namespace Foranj.SDK.GUI
{
	public interface IDropTarget
	{
		GameObject GetTarget();

		Animator GetAnimator();

		string GetAnimatorDropTriggerName();
	}
}
