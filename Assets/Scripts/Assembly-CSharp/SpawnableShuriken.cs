using System.Collections;
using UnityEngine;

public class SpawnableShuriken : SpawnableProp
{
	protected bool alive;

	protected Transform target;

	[SerializeField]
	protected bool constrainSpecificRotation;

	[SerializeField]
	protected Vector3 targetRotationEulers;

	protected Quaternion targetRotation;

	public ParticleSystem particleSystem { get; protected set; }

	protected override void Awake()
	{
		base.Awake();
		particleSystem = ((!GetComponent<ParticleSystem>()) ? transform.GetChild(0).GetComponent<ParticleSystem>() : GetComponent<ParticleSystem>());
		targetRotation = Quaternion.Euler(targetRotationEulers);
	}

	protected override void OnSpawned(SpawnPool spawnPool)
	{
		base.OnSpawned(spawnPool);
		alive = true;
		StartCoroutine(ExpireRoutine());
	}

	protected override void OnDespawned()
	{
		base.OnDespawned();
		if ((bool)particleSystem)
		{
			particleSystem.Clear(true);
		}
		alive = false;
		target = null;
	}

	public void SetTarget(Transform target)
	{
		this.target = target;
		StartCoroutine(FollowTarget());
	}

	protected virtual IEnumerator FollowTarget()
	{
		while (alive && (bool)target && target.gameObject.activeInHierarchy)
		{
			transform.position = target.position;
			transform.rotation = ((!constrainSpecificRotation) ? target.rotation : targetRotation);
			yield return null;
		}
		Despawn();
	}

	protected override IEnumerator DurationRoutine()
	{
		while (particleSystem.IsAlive(true))
		{
			yield return new WaitForSeconds(0.5f);
		}
	}
}
