using System.Collections;
using UnityEngine;

public class Snowcar : FlyingShip
{
	public EntityModeSwitcher Modes;

	public Animator Anims;

	public Transform[] FrontWheels;

	public ParticleSystem[] WheelParticles;

	private Vector3 speedVector;

	private Vector3 lookVector;

	protected override EntityPort Port
	{
		get
		{
			return base.Port;
		}
		set
		{
			if (base.Port != null)
			{
				base.Port.OnRewardTaken -= OnTakeReward;
			}
			base.Port = value;
			if (value != null)
			{
				value.OnRewardTaken += OnTakeReward;
			}
		}
	}

	private void OnTakeReward()
	{
		Anims.CrossFadeInFixedTime("Stay", 0.2f);
		Modes.Mode = 0;
	}

	protected override void PathBegin()
	{
		Anims.CrossFadeInFixedTime("Load", 0.2f);
		Modes.Mode = (IsGoingBack ? 1 : (Port.IsAllCompleted() ? 2 : 0));
		speedVector = Vector3.zero;
		for (int num = FrontWheels.Length - 1; num >= 0; num--)
		{
			FrontWheels[num].localRotation = Quaternion.identity;
		}
		base.PathBegin();
	}

	protected override void PathDone()
	{
		Modes.Mode = (Port.IsAllCompleted() ? 2 : 0);
		Anims.CrossFadeInFixedTime(IsGoingBack ? "Move" : ((!Port.IsAllCompleted()) ? "Stay" : "Ready"), 0.1f);
		if (!IsGoingBack)
		{
			ParticleSystem[] wheelParticles = WheelParticles;
			foreach (ParticleSystem particleSystem in wheelParticles)
			{
				particleSystem.Stop();
			}
		}
		base.PathDone();
	}

	protected override IEnumerator StartPathPrepareRoutine(Transform[] path)
	{
		yield return null;
		AnimatorStateInfo st = Anims.GetCurrentAnimatorStateInfo(0);
		yield return new WaitForSeconds((1f - st.normalizedTime) * st.length);
		lookVector = base.transform.forward;
		speedVector = lookVector * 0.1f;
		ParticleSystem[] wheelParticles = WheelParticles;
		foreach (ParticleSystem particleSystem in wheelParticles)
		{
			particleSystem.Play();
		}
	}

	protected override void OnMove(Transform _trans, Vector3 _positionPrevious, Vector3 _positionCurrent, Quaternion _nodeRotation)
	{
		Vector3 b = _positionCurrent - _positionPrevious;
		Vector3 normalized = b.normalized;
		Vector3 vector = new Vector3(normalized.z, 0f, 0f - normalized.x);
		speedVector = Vector3.Lerp(speedVector, b, 0.05f);
		lookVector = Vector3.Lerp(lookVector, normalized - vector * (Vector3.Dot(vector, speedVector) * 15f), 0.2f);
		Quaternion rotation = Quaternion.LookRotation(speedVector - vector * (Vector3.Dot(vector, speedVector) * 1f));
		for (int num = FrontWheels.Length - 1; num >= 0; num--)
		{
			Transform transform = FrontWheels[num];
			transform.rotation = rotation;
			transform.Rotate(0f, 90f, 0f);
		}
		float emissionRate = 25f * Mathf.Min(1f, 60f * b.magnitude / speed);
		for (int num2 = WheelParticles.Length - 1; num2 >= 0; num2--)
		{
			ParticleSystem particleSystem = WheelParticles[num2];
			particleSystem.emissionRate = emissionRate;
		}
		_trans.localRotation = Quaternion.LookRotation(lookVector, Vector3.up);
	}

	protected override bool UseOrientPath()
	{
		return true;
	}
}
