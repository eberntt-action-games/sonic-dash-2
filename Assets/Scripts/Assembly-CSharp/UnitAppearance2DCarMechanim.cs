using UnityEngine;

[ExecuteInEditMode]
public class UnitAppearance2DCarMechanim : UnitAppearance2DCar
{
	public override void TriggerState(int _animNameHash)
	{
		Animator.speed = 1f;
		base.TriggerState(_animNameHash);
	}

	public override void TriggerState(string _stateName)
	{
		Animator.speed = 1f;
		base.TriggerState(_stateName);
	}

	public override void OnMove(Vector3 position, float speed = 1f)
	{
		if (base.IsAnimatorReady)
		{
			Vector3 vector = position - trans.position;
			Animator.speed = Mathf.Min(1f, 60f * vector.magnitude / ((!(speed > 0f)) ? 3f : speed));
			TurnToward(position);
			Animator.Play((!IsDown) ? AnimBackMove.Hash : AnimFwdMove.Hash);
		}
	}

	public override void OnStop()
	{
		if (base.IsAnimatorReady)
		{
			Animator.speed = 1f;
			Animator.Play((!IsDown) ? AnimBackIdle.Hash : AnimFwdIdle.Hash);
		}
	}
}
