using System.Collections;
using UnityEngine;

public class SpawnableProp : MonoBehaviour
{
	public delegate void EventHandler();

	protected SpawnPool pool;

	protected new Transform transform;

	protected new GameObject gameObject;

	public EventHandler onDespawn;

	protected virtual void Awake()
	{
		transform = base.transform;
		gameObject = base.gameObject;
	}

	protected virtual void OnSpawned(SpawnPool pool)
	{
		this.pool = pool;
	}

	protected virtual void OnDespawned()
	{
	}

	public virtual void Despawn()
	{
		if (onDespawn != null)
		{
			onDespawn();
			onDespawn = null;
		}
		pool.Despawn(transform, pool.transform);
	}

	protected virtual IEnumerator ExpireRoutine()
	{
		yield return StartCoroutine(DurationRoutine());
		Despawn();
	}

	protected virtual IEnumerator DurationRoutine()
	{
		yield return null;
	}
}
