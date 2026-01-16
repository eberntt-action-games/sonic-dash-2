using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionPlayEffect : TutorialAction
{
	public new const string Name = "Visual/PlayEffect";

	public string EffectName = "Puff";

	protected override string Autoname()
	{
		return "PlayEffect: " + EffectName;
	}

	protected override void Begin()
	{
		PlayEffect(Owner.Targets.First().ViewObjectPosition);
		Complete();
	}

	private void PlayEffect(Vector3 _position)
	{
		SpawnPool spawnPool = PoolManager.Pools["particles"];
		Transform transform = spawnPool.Spawn(EffectName);
		transform.transform.position = _position;
		ParticleSystem[] componentsInChildren = transform.GetComponentsInChildren<ParticleSystem>(true);
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			particleSystem.Play();
		}
		spawnPool.Despawn(transform, 4f);
	}
}
