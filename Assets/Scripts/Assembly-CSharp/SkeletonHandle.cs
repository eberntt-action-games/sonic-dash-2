using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;

public class SkeletonHandle : MonoBehaviour, IEntityView
{
	public SkeletonAnimation Skeleton;

	private void Reset()
	{
		Skeleton = GetComponent<SkeletonAnimation>();
	}

	public void Init(EntityBase _base, EntityData _data)
	{
		Skeleton.skeletonDataAsset = _data.GetValue<SkeletonDataAsset>("skel");
		Skeleton.Reset();
	}
}
