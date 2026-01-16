using UnityEngine;

public class SpawnableUI : MonoBehaviour
{
	protected SpawnPool pool;

	protected virtual void OnSpawned(SpawnPool pool)
	{
		this.pool = pool;
	}

	protected virtual void OnDespawned()
	{
	}

	public virtual void Despawn()
	{
		pool.Despawn(base.transform, pool.transform);
	}
}
