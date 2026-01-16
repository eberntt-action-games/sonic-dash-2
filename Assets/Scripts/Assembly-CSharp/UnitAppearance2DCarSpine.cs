using UnityEngine;

[RequireComponent(typeof(Billboard))]
[ExecuteInEditMode]
public class UnitAppearance2DCarSpine : UnitAppearance2DCar
{
	public SkeletonAnimation Skeleton;

	private void Reset()
	{
		Skeleton = GetComponentInChildren<SkeletonAnimation>(true);
	}

	protected override void Awake()
	{
		if (Skeleton == null)
		{
			Skeleton = GetComponentInChildren<SkeletonAnimation>(true);
		}
		trans = base.transform;
		if (!ScalingNode)
		{
			ScalingNode = trans;
		}
		Right = Camera.main.transform.right;
		Up = Camera.main.transform.up;
	}

	public override void TriggerState(int activeStateID)
	{
		Debug.LogWarning("Can't play animation by hash while using Spine. Object: " + base.name);
	}

	public override void TriggerState(string _animName)
	{
		if (Skeleton != null)
		{
			Skeleton.AnimationName = _animName;
		}
	}

	public override void OnMove(Vector3 position, float speed = 1f)
	{
		TurnToward(position);
		Skeleton.AnimationName = ((!IsDown) ? AnimBackMove.Value : AnimFwdMove.Value);
	}

	public override void OnStop()
	{
		Skeleton.AnimationName = ((!IsDown) ? AnimBackIdle.Value : AnimFwdIdle.Value);
	}
}
