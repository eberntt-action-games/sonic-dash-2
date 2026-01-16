using UnityEngine;

public abstract class BatchAnimatorBase : MonoBehaviour
{
	public abstract Coroutine Show();

	public virtual GameObject[] GetTargets()
	{
		return null;
	}
}
