using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class NavAgent : MonoBehaviour
{
	public delegate void EventHandler();

	public delegate void DirectionEventHandler(Vector3 point);

	private Queue<Vector3> waypoints;

	private bool moving;

	private bool constructingPath;

	public EventHandler onStop;

	public DirectionEventHandler onMove;

	private Vector3[] path;

	[NonSerialized]
	public bool WaitForGateCheck;

	private Seeker seek;

	private void Awake()
	{
		seek = base.gameObject.GetComponent<Seeker>() ?? base.gameObject.AddComponent<Seeker>();
		MonoModifier component = base.gameObject.GetComponent<MonoModifier>();
		if (component != null)
		{
			seek.RegisterModifier(component);
		}
	}

	public bool IsMoving()
	{
		return moving || constructingPath;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
		moving = false;
		constructingPath = false;
	}

	private void Refresh(EntityBuilder _entityBuilder, bool _b)
	{
		if (_b && moving)
		{
			ConstructPath();
		}
	}

	public bool MoveToPoint(params Vector3[] _points)
	{
		if (_points.Length == 0)
		{
			return false;
		}
		if (_points.Length <= 1 && (_points.Last() - base.transform.position).sqrMagnitude < 0.5f)
		{
			Stop();
			return false;
		}
		waypoints = new Queue<Vector3>(_points);
		if (constructingPath)
		{
			Stop();
			return false;
		}
		StopCoroutine("ConstructPathRoutine");
		if (base.gameObject.activeInHierarchy)
		{
			StartCoroutine("ConstructPathRoutine");
		}
		return true;
	}

	private IEnumerator ConstructPathRoutine()
	{
		constructingPath = true;
		while (!Map.a)
		{
			yield return null;
		}
		ConstructPath();
	}

	private void ConstructPath()
	{
		if (waypoints.Count == 0)
		{
			Stop();
			return;
		}
		constructingPath = true;
		seek.StartPath(base.transform.position, waypoints.Dequeue(), delegate(Path p)
		{
			if (constructingPath && !(this == null))
			{
				if (moving)
				{
					Stop();
				}
				path = p.vectorPath.ToArray();
				for (int num = path.Length - 1; num >= 0; num--)
				{
					path[num] = path[num].SetY(0f);
				}
				constructingPath = false;
				OnPathCalculated();
				if (base.gameObject.activeSelf)
				{
					StartCoroutine(MoveRoutine(path));
				}
			}
		});
	}

	public void OnPathCalculated()
	{
	}

	protected IEnumerator MoveRoutine(Vector3[] _path)
	{
		if (_path.Length == 0)
		{
			yield return null;
			Stop();
			yield break;
		}
		moving = true;
		int lastIndex = _path.Length - 1;
		Transform trans = base.transform;
		int currentPathIndex = 0;
		Vector3 nextNode = _path[Mathf.Min(lastIndex, currentPathIndex + 1)];
		while (moving)
		{
			if (currentPathIndex == lastIndex)
			{
				yield return null;
				if (waypoints.Count > 0)
				{
					moving = false;
					ConstructPath();
				}
				else
				{
					Stop();
				}
				break;
			}
			if (onMove != null)
			{
				onMove(nextNode);
			}
			if ((trans.position - nextNode).sqrMagnitude < 0.001f)
			{
				currentPathIndex++;
				nextNode = _path[Mathf.Min(lastIndex, currentPathIndex + 1)];
			}
			yield return null;
		}
	}

	public void Stop()
	{
		seek.ReleaseClaimedPath();
		StopAllCoroutines();
		constructingPath = false;
		if (moving)
		{
			moving = false;
			if (onStop != null)
			{
				onStop();
			}
		}
	}

	private void OnDrawGizmos()
	{
		if (path != null && path.Length != 0)
		{
			Gizmos.color = Color.white;
			for (int i = 0; i < path.Length - 1; i++)
			{
				Gizmos.DrawLine(path[i], path[i + 1]);
			}
			Gizmos.color = Color.red;
			Gizmos.DrawSphere(base.transform.position, 0.1f);
			Gizmos.DrawCube(path[Mathf.Max(path.Length - 1, 0)], new Vector3(0.1f, 1f, 0.1f));
		}
	}
}
