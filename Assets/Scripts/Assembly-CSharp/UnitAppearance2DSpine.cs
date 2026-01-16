using UnityEngine;

public class UnitAppearance2DSpine : UnitAppearance2D
{
	[HideInInspector]
	public SkeletonAnimation Skeleton;

	protected override void Awake()
	{
		Skeleton = GetComponent<SkeletonAnimation>();
		if (!Skeleton)
		{
			Skeleton = GetComponentInChildren<SkeletonAnimation>(true);
		}
		trans = base.transform;
		if (!ScalingNode)
		{
			ScalingNode = trans;
		}
		Right = Camera.main.transform.right;
	}

	public override void TriggerState(int activeStateID)
	{
		Debug.LogWarning("Can't play animation by hash while using Spine. Object: " + base.name);
	}

	public override void TriggerState(string _animName)
	{
		if ((bool)Skeleton)
		{
			Skeleton.AnimationName = _animName;
		}
	}

	public override void OnMove(Vector3 position, float speed = 1f)
	{
		TurnToward(position);
		Skeleton.AnimationName = "walk";
	}

	public override void OnStop()
	{
		if (base.IdleAnimationStates.Count > 0)
		{
			Skeleton.AnimationName = base.IdleAnimationStates.GetRandom().Value;
		}
	}

	public override void OnPause()
	{
		if (!string.IsNullOrEmpty(OnPauseAnimation.Value))
		{
			Skeleton.AnimationName = OnPauseAnimation.Value;
		}
	}
}
