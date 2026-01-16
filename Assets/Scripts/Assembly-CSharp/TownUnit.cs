using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(NavAgent))]
public class TownUnit : Unit
{
	private NavAgent navAgent;

	[SerializeField]
	private float speed = 1f;

	public bool MoveAroundWithNavigator;

	public bool IncludeInAvoidanceList = true;

	private static readonly List<Unit> Units = new List<Unit>();

	public float Speed
	{
		get
		{
			return speed;
		}
		set
		{
			speed = value;
		}
	}

	public event Action OnEnabled;

	protected override void Awake()
	{
		base.Awake();
		if (appearance == null && appearancePrefab != null)
		{
			SetupAppearance();
		}
		base.OnStop += delegate
		{
			if (appearance != null)
			{
				appearance.OnStop();
			}
			base.IsMoving = false;
		};
		base.OnMove += delegate(Unit _e, Vector3 position)
		{
			base.IsMoving = true;
			if (appearance != null)
			{
				appearance.OnMove(position);
			}
			if (base.View != null)
			{
				DoLocalAvoidance();
			}
		};
		navAgent = GetComponent<NavAgent>();
		navAgent.onStop = delegate
		{
			onStop.Execute(this);
		};
		NavAgent obj = navAgent;
		obj.onMove = (NavAgent.DirectionEventHandler)Delegate.Combine(obj.onMove, (NavAgent.DirectionEventHandler)delegate(Vector3 _pos)
		{
			onMove.Execute(this, _pos);
			MoveVector = _pos - base.transform.position;
			base.transform.position = Vector3.MoveTowards(base.transform.position, _pos, Time.deltaTime * speed);
		});
	}

	public override bool Move(Vector3 _point)
	{
		if (!MoveAroundWithNavigator)
		{
			return base.Move(_point);
		}
		StopWalking();
		base.IsMoving = true;
		return navAgent.MoveToPoint(_point);
	}

	public override bool Move(params Vector3[] _point)
	{
		if (!MoveAroundWithNavigator)
		{
			return base.Move(_point);
		}
		StopWalking();
		base.IsMoving = true;
		return navAgent.MoveToPoint(_point);
	}

	public void Stop()
	{
		StopWalking();
		if (navAgent.IsMoving())
		{
			navAgent.Stop();
		}
		else if (base.IsMoving)
		{
			onStop.Execute(this);
		}
	}

	public override void StopWalking()
	{
		navAgent.Stop();
		base.StopWalking();
	}

	private void OnEnable()
	{
		if (IncludeInAvoidanceList)
		{
			Units.Add(this);
		}
		this.OnEnabled.Execute();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		if (IncludeInAvoidanceList)
		{
			Units.Remove(this);
		}
	}

	protected override List<Unit> GetOthers()
	{
		return Units;
	}

	protected override float GetSpeed()
	{
		return speed;
	}

	protected override float GetHalfSize()
	{
		return 1f;
	}

	public override void Move(BezierPath _path)
	{
		bool moveAroundWithNavigator = MoveAroundWithNavigator;
		base.Move(_path);
		MoveAroundWithNavigator = moveAroundWithNavigator;
	}

	public override void MoveAround(UnitPath _pathData, UnitPathPosition _firstPoint = null)
	{
		base.IsMoving = true;
		navAgent.MoveToPoint((!(_firstPoint != null)) ? _pathData.GetFirst().GetRandomPoint() : _firstPoint.GetRandomPoint());
		if (_pathData == null || _pathData.IsEmtpy())
		{
			Move(_firstPoint.GetRandomPoint());
		}
		else
		{
			base.MoveAround(_pathData, _firstPoint);
		}
	}

	protected override void MoveStep(Transform _trans, Vector3 _destination, float _speed)
	{
		if (!navAgent.IsMoving())
		{
			base.MoveStep(_trans, _destination, _speed);
		}
	}

	protected override void MoveStart(Vector3 _destination)
	{
		if (MoveAroundWithNavigator)
		{
			navAgent.MoveToPoint(_destination);
		}
		if (Trans.parent != null)
		{
			onMove.Execute(this, Trans.parent.position + _destination);
		}
		else
		{
			onMove.Execute(this, _destination);
		}
	}

	protected override void MoveStop()
	{
		base.MoveStop();
		if (navAgent.IsMoving())
		{
			navAgent.Stop();
		}
	}
}
