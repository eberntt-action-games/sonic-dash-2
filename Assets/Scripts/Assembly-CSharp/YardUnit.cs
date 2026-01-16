using System.Collections.Generic;
using Foranj.SDK;
using UnityEngine;

public class YardUnit : Unit
{
	public GameObject AutomaticWalkTarget;

	protected Collider collider;

	[SerializeField]
	protected float speed = 1f;

	private MapObject view;

	protected override void Awake()
	{
		base.Awake();
		collider = GetComponent<Collider>();
		if (appearance == null && appearancePrefab != null)
		{
			SetupAppearance();
		}
	}

	private void Start()
	{
		view = GetComponentInParent<MapObject>();
		if (!AutomaticWalkTarget)
		{
			return;
		}
		UnitPathMono component = AutomaticWalkTarget.GetComponent<UnitPathMono>();
		if (component != null)
		{
			MoveAround(component.Path);
			return;
		}
		MapObject component2 = AutomaticWalkTarget.GetComponent<MapObject>();
		BoxCollider component3;
		if (component2 == null)
		{
			component3 = AutomaticWalkTarget.GetComponent<BoxCollider>();
			if (component3 == null)
			{
				return;
			}
		}
		else
		{
			component3 = component2.Collider;
		}
		MoveAroundGlobal(component3.GetPoint(), component3.size.xz());
	}

	public void OnTap()
	{
		Pause(2f);
		appearance.OnPause();
		TweenScaleMulti.Begin(appearance.ScalingNode.gameObject, 0.3f, Vector3.one, Vector3.one, new Vector3(1.1f, 0.8f, 1.1f), new Vector3(0.95f, 1.1f, 0.95f), Vector3.one);
		if (view != null)
		{
			view.OnTap();
		}
	}

	public void Set(Vector3 yardCenter, float yardWidth, float yardHeight)
	{
	}

	protected override float GetHalfSize()
	{
		float num = 0.5f;
		if (base.View != null)
		{
			num = FilterValues.GetValue(base.View.Entity.EntityData, "size", num);
		}
		return num * 0.5f;
	}

	protected override float GetSpeed()
	{
		float num = 0.5f;
		if (base.View != null)
		{
			num = FilterValues.GetValue(base.View.Entity.EntityData, "speed", num);
		}
		return num;
	}

	protected override List<Unit> GetOthers()
	{
		return new List<Unit>();
	}
}
