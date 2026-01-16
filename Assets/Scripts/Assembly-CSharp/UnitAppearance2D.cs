using UnityEngine;

public class UnitAppearance2D : UnitAppearance
{
	protected Vector3 Right;

	public override bool Reverted
	{
		get
		{
			return trans.localScale.x < 0f;
		}
		set
		{
			Vector3 localScale = trans.localScale;
			localScale.x = Mathf.Abs(localScale.x) * ((!value) ? 1f : (-1f));
			trans.localScale = localScale;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		Right = Camera.main.transform.right;
	}

	public override void TurnToward(Vector3 _position)
	{
		float num = Vector3.Dot(Right, (_position - trans.position).normalized);
		if (Mathf.Abs(num) >= 0.001f)
		{
			Reverted = num > 0f;
		}
	}

	public override void OnMove(Vector3 position, float speed = 1f)
	{
		IsMoving = true;
		TurnToward(position);
		TriggerState(Hash.idMove);
	}
}
