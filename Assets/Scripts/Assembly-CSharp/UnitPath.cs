using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

[Serializable]
public class UnitPath
{
	private enum TransitionType
	{
		Normal = 0,
		MoveAlong = 1,
		OneWay = 2
	}

	[Serializable]
	private class Transition
	{
		public TransitionType Type;

		public UnitPathPosition Start;

		public UnitPathPosition End;

		[SerializeField]
		[Obsolete]
		private BoxCollider From;

		[SerializeField]
		[Obsolete]
		private BoxCollider To;

		[SerializeField]
		[Obsolete]
		private float WaitMin = 2f;

		[SerializeField]
		[Obsolete]
		private float WaitMax = 4.5f;

		public void Convert()
		{
			if (From != null)
			{
				Start = GetPosition(From, WaitMin, WaitMax);
				From = null;
			}
			if (To != null)
			{
				End = GetPosition(To, WaitMin, WaitMax);
				To = null;
			}
			WaitMin = 0f;
			WaitMax = 0f;
		}

		private static UnitPathPosition GetPosition(BoxCollider _collider, float _waitMin, float _waitMax)
		{
			GameObject gameObject = _collider.gameObject;
			UnitPathPosition component = gameObject.GetComponent<UnitPathPosition>();
			if (component != null)
			{
				return component;
			}
			gameObject.transform.position = _collider.GetPoint();
			_collider.center = Vector3.zero;
			component = gameObject.AddComponent<UnitPathPosition>();
			component.Size = new Vector2(_collider.size.x, _collider.size.z);
			component.Wait = new FloatPair(_waitMin, _waitMax);
			return component;
		}
	}

	[SerializeField]
	private List<Transition> WalkPath = new List<Transition>();

	public void Convert()
	{
		foreach (Transition item in WalkPath)
		{
			item.Convert();
		}
	}

	private List<UnitPathPosition> GetConnections([NotNull] UnitPathPosition _currentNode, [CanBeNull] UnitPathPosition _previousNode)
	{
		List<UnitPathPosition> list = new List<UnitPathPosition>();
		foreach (Transition item in WalkPath)
		{
			switch (item.Type)
			{
			case TransitionType.Normal:
				if (item.Start == _currentNode)
				{
					list.AddOnce(item.End);
				}
				if (item.End == _currentNode)
				{
					list.AddOnce(item.Start);
				}
				break;
			case TransitionType.MoveAlong:
				if (item.Start == _currentNode && item.End != _previousNode)
				{
					list.AddOnce(item.End);
				}
				if (item.End == _currentNode && item.Start != _previousNode)
				{
					list.AddOnce(item.Start);
				}
				break;
			default:
				if (item.Start == _currentNode)
				{
					list.AddOnce(item.End);
				}
				break;
			}
		}
		return list;
	}

	public UnitPathPosition GetNext(UnitPathPosition _currentNode, [CanBeNull] UnitPathPosition _previousNode)
	{
		if (_currentNode == null)
		{
			Transition transition = WalkPath.First();
			return (transition == null) ? _previousNode : transition.Start;
		}
		return GetConnections(_currentNode, _previousNode).GetRandom();
	}

	public UnitPathPosition GetRandom()
	{
		Transition random = WalkPath.GetRandom();
		if (random == null)
		{
			return null;
		}
		return (!(UnityEngine.Random.value < 0.5f)) ? random.End : random.Start;
	}

	public UnitPathPosition GetFirst()
	{
		return (WalkPath.Count != 0) ? WalkPath[0].Start : null;
	}

	public UnitPathPosition GetNearest(Vector3 _position)
	{
		float num = float.MaxValue;
		UnitPathPosition result = null;
		foreach (Transition item in WalkPath)
		{
			float magnitude;
			if (item.Start != null)
			{
				magnitude = (item.Start.Center - _position).magnitude;
				if (magnitude < num)
				{
					num = magnitude;
					result = item.Start;
				}
			}
			magnitude = (item.End.Center - _position).magnitude;
			if (magnitude < num)
			{
				num = magnitude;
				result = item.End;
			}
		}
		return result;
	}

	public UnitPathPosition GetOverlapping(Vector3 _position)
	{
		foreach (Transition item in WalkPath)
		{
			if (item.Start != null && IsInside(item.Start.Center, item.Start.Size, _position))
			{
				return item.Start;
			}
			if (IsInside(item.End.Center, item.End.Size, _position))
			{
				return item.End;
			}
		}
		return null;
	}

	private bool IsInside(Vector3 _boxPos, Vector2 _boxSize, Vector3 _position)
	{
		if (Mathf.Abs(_boxPos.x - _position.x) > _boxSize.x * 0.5f)
		{
			return false;
		}
		if (Mathf.Abs(_boxPos.z - _position.z) > _boxSize.y * 0.5f)
		{
			return false;
		}
		return true;
	}

	public bool IsEmtpy()
	{
		return WalkPath.Count == 0;
	}

	public void DrawGizmos()
	{
		foreach (Transition item in WalkPath)
		{
			switch (item.Type)
			{
			case TransitionType.Normal:
				Gizmos.color = Color.blue;
				break;
			case TransitionType.MoveAlong:
				Gizmos.color = Color.yellow;
				break;
			case TransitionType.OneWay:
				Gizmos.color = Color.red;
				break;
			}
			if (item.Start != null && item.End != null)
			{
				Gizmos.DrawLine(item.Start.Center, item.End.Center);
			}
		}
		Gizmos.color = Color.white;
	}
}
