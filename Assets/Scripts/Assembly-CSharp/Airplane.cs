using System.Collections;
using UnityEngine;

public class Airplane : Vehicle
{
	public static Airplane instance;

	[SerializeField]
	protected GameObject trail;

	[Header("Propeller")]
	[SerializeField]
	private Transform[] propellers;

	[SerializeField]
	private ParticleSystem[] propellersParticles;

	private FloatLinearTweener propellerSpeedTweener;

	public float propellerSpeed = 900f;

	protected override void Awake()
	{
		base.Awake();
		instance = this;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
	}

	protected override void PathBegin()
	{
		base.PathBegin();
		ToggleTilt(true);
		trail.SetActive(true);
		TogglePropeller(true);
		ToggleWiggle(false);
	}

	protected override void PathDone()
	{
		ToggleTilt(false);
		trail.SetActive(false);
		TogglePropeller(false);
		ToggleWiggle(true);
		base.PathDone();
	}

	private void OnTap()
	{
		if (base.available)
		{
		}
	}

	private void SetupTweener()
	{
		propellerSpeedTweener = base.gameObject.AddComponent<FloatLinearTweener>();
		propellerSpeedTweener.Set(0f, 0f, 1f, 1f, 1f, null, delegate(bool direction)
		{
			if (!direction)
			{
				StopCoroutine("PropellerRoutine");
			}
		});
	}

	private void TogglePropeller(bool active)
	{
		if (propellerSpeedTweener == null)
		{
			SetupTweener();
		}
		if (active)
		{
			propellersParticles[0].Play();
			propellersParticles[1].Play();
			StopCoroutine("PropellerRoutine");
			StartCoroutine("PropellerRoutine");
			propellerSpeedTweener.PlayForward();
		}
		else
		{
			propellersParticles[0].Stop();
			propellersParticles[1].Stop();
			propellerSpeedTweener.PlayReverse();
		}
	}

	private IEnumerator PropellerRoutine()
	{
		IEnumerator e = propellers.GetEnumerator();
		while (true)
		{
			if (e.MoveNext())
			{
				(e.Current as Transform).Rotate(0f, 0f, Time.deltaTime * Mathf.Lerp(0f, propellerSpeed, propellerSpeedTweener.value));
				continue;
			}
			e.Reset();
			yield return null;
		}
	}
}
