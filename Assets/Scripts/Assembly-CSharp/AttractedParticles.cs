using System.Collections;
using UnityEngine;

public class AttractedParticles : SpawnableProp
{
	public new delegate void EventHandler();

	[SerializeField]
	private AnimationCurve emissionDelayCurve;

	[SerializeField]
	private AnimationCurve attractionPowerCurve;

	[SerializeField]
	private AnimationCurve amountToParticleCount;

	private EventHandler onParticleHit;

	private EventHandler onLastParticleHit;

	private EventHandler onParticleSpawn;

	private Transform target;

	private Vector3 targetPosition;

	private bool emissionRoutineDone;

	private int intentionAmount;

	private Vector3 position
	{
		get
		{
			return (!(target != null)) ? targetPosition : target.position;
		}
	}

	public float StartSizeDefault { get; private set; }

	public ParticleSystem ParticleSystem { get; private set; }

	protected override void Awake()
	{
		base.Awake();
		ParticleSystem = GetComponent<ParticleSystem>();
		StartSizeDefault = ParticleSystem.startSize;
	}

	public int Set(Transform target = null, Vector3 targetPosition = default(Vector3), int amount = 10, EventHandler onParticleHit = null, EventHandler onLastParticleHit = null, EventHandler onParticleSpawn = null, float sizeMult = 1f, float _particleMultiplier = 1f, bool isExp = false)
	{
		this.target = target;
		this.targetPosition = targetPosition;
		this.onParticleHit = onParticleHit;
		this.onLastParticleHit = onLastParticleHit;
		this.onParticleSpawn = onParticleSpawn;
		ParticleSystem.startSize = StartSizeDefault * sizeMult;
		if (amount < 2)
		{
			ParticleSystem.startLifetime = ((!isExp) ? 2.5f : 0.8f);
		}
		else
		{
			ParticleSystem.startLifetime = 1f;
		}
		if (targetPosition == default(Vector3))
		{
			ParticleSystem.gravityModifier = 1f;
		}
		ParticleSystem.Clear();
		int num = amount;
		if (amount > 10)
		{
			if (amount > 2000)
			{
				amount = 2000;
			}
			float time = Mathf.InverseLerp(0f, 2000f, amount);
			num = Mathf.Max(1, Mathf.CeilToInt(amountToParticleCount.Evaluate(time) * _particleMultiplier));
		}
		StartCoroutine(EmissionRoutine(num));
		if (target != null || targetPosition != default(Vector3))
		{
			StartCoroutine(AttractionRoutine());
		}
		return num;
	}

	private IEnumerator EmissionRoutine(int amount)
	{
		emissionRoutineDone = false;
		intentionAmount = 0;
		yield return new WaitForEndOfFrame();
		ParticleSystem.randomSeed = (uint)(Random.value * 100000f);
		for (int i = 0; i < amount; i++)
		{
			ParticleSystem.Emit(1);
			if (onParticleSpawn != null)
			{
				onParticleSpawn();
			}
			intentionAmount++;
			float delay = Mathf.Lerp(0f, 0.05f, emissionDelayCurve.Evaluate((float)i / (float)amount));
			if (delay > 0.002f)
			{
				yield return new WaitForSeconds(delay);
			}
		}
		emissionRoutineDone = true;
	}

	private IEnumerator AttractionRoutine()
	{
		bool fixedPos = target == null && targetPosition != default(Vector3);
		Vector3 posScreen = Vector3.zero;
		if (!fixedPos)
		{
			posScreen = DropContainer.GetScreenPoint(target);
		}
		while ((ParticleSystem.IsAlive() || !emissionRoutineDone) && (!(target != null) || target.gameObject.activeInHierarchy))
		{
			ParticleSystem.Particle[] particles = new ParticleSystem.Particle[ParticleSystem.particleCount + 1];
			int particlesAmount = ParticleSystem.GetParticles(particles);
			if (emissionRoutineDone)
			{
				bool flag = false;
				for (int i = 0; i < particles.Length; i++)
				{
					if (particles[i].remainingLifetime > 0f)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					break;
				}
			}
			Vector3 pos;
			if (!fixedPos)
			{
				Ray ray = GameCamera.CameraActive.ScreenPointToRay(posScreen);
				pos = transform.InverseTransformPoint(ray.GetPoint(100f));
			}
			else
			{
				pos = transform.InverseTransformPoint(targetPosition);
			}
			for (int j = 0; j < particlesAmount; j++)
			{
				float progress = 1.1f - particles[j].remainingLifetime / particles[j].startLifetime;
				particles[j].position = Vector3.Lerp(particles[j].position, pos, attractionPowerCurve.Evaluate(progress));
			}
			if (onParticleHit != null)
			{
				int hits = intentionAmount - particlesAmount;
				intentionAmount = particlesAmount;
				for (int k = 0; k < hits; k++)
				{
					onParticleHit();
				}
			}
			ParticleSystem.SetParticles(particles, particlesAmount);
			yield return new WaitForEndOfFrame();
		}
		if (onParticleHit != null)
		{
			int hits = intentionAmount - ParticleSystem.GetParticles(new ParticleSystem.Particle[ParticleSystem.particleCount + 1]) - 1;
			for (int l = 0; l < hits; l++)
			{
				onParticleHit();
			}
		}
		if (onLastParticleHit != null)
		{
			onLastParticleHit();
		}
		while (ParticleSystem.IsAlive(true))
		{
			yield return null;
		}
		Despawn();
	}
}
