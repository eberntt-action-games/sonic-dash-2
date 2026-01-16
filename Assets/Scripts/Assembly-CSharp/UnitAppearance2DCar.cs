using UnityEngine;

public class UnitAppearance2DCar : UnitAppearance2D
{
	public StringHashed AnimFwdMove = "edet_levo";

	public StringHashed AnimBackMove = "edet_pravo";

	public StringHashed AnimFwdIdle = "stoit_levo";

	public StringHashed AnimBackIdle = "stoit_pravo";

	protected Vector3 Up;

	protected bool IsDown = true;

	protected override void Awake()
	{
		base.Awake();
		Up = Camera.main.transform.up;
	}

	public override void TurnToward(Vector3 targetPosition)
	{
		Vector3 rhs = targetPosition - trans.position;
		float num = Vector3.Dot(Right, rhs);
		float num2 = Vector3.Dot(Up, rhs);
		if (Mathf.Abs(num) >= 0.001f || Mathf.Abs(num2) >= 0.001f)
		{
			IsDown = num2 < 0f;
			Reverted = (num > 0f) ^ !IsDown;
		}
	}
}
