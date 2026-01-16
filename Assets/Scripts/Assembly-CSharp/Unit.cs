using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[SelectionBase]
public class Unit : MonoBehaviour
{
	public float WaitMin = 1.5f;

	public float WaitMax = 4.5f;

	protected Action<Unit> onStop;

	protected Action<Unit, Vector3> onMove;

	public Transform appearanceNode;

	public Transform appearancePrefab;

	public UnitAppearance appearance;

	public Transform bubbleNode;

	public Transform Trans;

	protected Vector3 MoveVector = Vector3.zero;

	private EntityView _view;

	private Coroutine moveCoroutine;

	private Coroutine pauseRoutine;

	public bool IsPaused;

	public bool IsMoving { get; protected set; }

	protected EntityView View
	{
		get
		{
			return _view ?? (_view = GetComponent<EntityView>());
		}
	}

	public event Action<Unit> OnStop
	{
		add
		{
			onStop = (Action<Unit>)Delegate.Combine(onStop, value);
		}
		remove
		{
			onStop = (Action<Unit>)Delegate.Remove(onStop, value);
		}
	}

	public event Action<Unit, Vector3> OnMove
	{
		add
		{
			onMove = (Action<Unit, Vector3>)Delegate.Combine(onMove, value);
		}
		remove
		{
			onMove = (Action<Unit, Vector3>)Delegate.Remove(onMove, value);
		}
	}

	protected void SetupAppearance()
	{
		UnitAppearance.Despawn(appearance);
		appearance = ((!(appearancePrefab != null)) ? GetComponent<UnitAppearance>() : UnitAppearance.Spawn(appearanceNode, appearancePrefab));
	}

	protected virtual void Awake()
	{
		if (Trans == null)
		{
			Trans = base.transform;
		}
		if (appearance == null && appearancePrefab != null)
		{
			SetupAppearance();
		}
	}

	protected void SetupAppearance(Transform prefab)
	{
		appearancePrefab = prefab;
		UnitAppearance.Despawn(appearance);
		if (appearancePrefab != null)
		{
			appearance = UnitAppearance.Spawn(appearanceNode, appearancePrefab);
		}
	}

	public static TUnit Create<TUnit>(GameObject _prefab) where TUnit : Unit
	{
		GameObject gameObject = new GameObject();
		GameObject gameObject2 = new GameObject("appearence");
		gameObject2.transform.SetParent(gameObject.transform, false);
		gameObject2.transform.localPosition = default(Vector3);
		TUnit val = gameObject.AddComponent<TUnit>();
		val.appearanceNode = gameObject2.transform;
		val.appearancePrefab = _prefab.transform;
		val.SetupAppearance();
		GameObject gameObject3 = val.gameObject.FindChildGameObject("bubble node");
		Transform transform;
		if (gameObject3 == null)
		{
			gameObject3 = new GameObject("bubble node");
			transform = gameObject3.transform;
			transform.localScale = Vector3.one;
			transform.localPosition = new Vector3(0f, 2f, 0f);
			Billboard.ApplyBillboardRotation(transform, Camera.main);
		}
		else
		{
			transform = gameObject3.transform;
		}
		val.bubbleNode = transform;
		transform.SetParent(gameObject.transform, false);
		val.enabled = false;
		return val;
	}

	public void InitManual()
	{
		if (!(appearance != null))
		{
			appearanceNode = base.transform;
			appearancePrefab = base.transform;
			appearance = GetComponent<UnitAppearance>() ?? base.gameObject.AddComponent<UnitAppearance>();
		}
	}

	protected virtual float GetSpeed()
	{
		return 1f;
	}

	protected virtual float GetHalfSize()
	{
		return 0.25f;
	}

	protected virtual List<Unit> GetOthers()
	{
		return null;
	}

	public bool IsWalking()
	{
		return moveCoroutine != null;
	}

	public virtual void StopWalking()
	{
		if (moveCoroutine != null)
		{
			IsMoving = false;
			MoveStop();
			if (moveCoroutine != null)
			{
				StopCoroutine(moveCoroutine);
				moveCoroutine = null;
			}
		}
	}

	public void Pause(float _time)
	{
		if (pauseRoutine != null)
		{
			StopCoroutine(pauseRoutine);
			pauseRoutine = null;
		}
		IsPaused = true;
		pauseRoutine = this.CallTimeout(delegate
		{
			IsPaused = false;
		}, _time);
	}

	public virtual bool Move(Vector3 _point)
	{
		StopWalking();
		IsMoving = true;
		if (base.gameObject.activeSelf)
		{
			moveCoroutine = StartCoroutine(MovingRoutine(_point));
		}
		return true;
	}

	public virtual bool Move(params Vector3[] _points)
	{
		StopWalking();
		IsMoving = true;
		if (base.gameObject.activeSelf)
		{
			moveCoroutine = StartCoroutine(MovingRoutine(_points));
		}
		return true;
	}

	public virtual void Move(BezierPath _path)
	{
		StopWalking();
		IsMoving = true;
		if (base.gameObject.activeSelf)
		{
			moveCoroutine = StartCoroutine(MovingRoutine(_path));
		}
	}

	public virtual void MoveAround(Vector3 _center, Vector2 _area)
	{
		StopWalking();
		if (base.gameObject.activeSelf)
		{
			moveCoroutine = StartCoroutine(WalkingRoutine(_center, _area));
		}
	}

	public virtual void MoveAroundGlobal(Vector3 _center, Vector2 _area)
	{
		StopWalking();
		if (base.gameObject.activeSelf)
		{
			moveCoroutine = StartCoroutine(WalkingRoutineGlobal(_center, _area));
		}
	}

	public virtual void MoveAround(UnitPath _pathData, UnitPathPosition _firstPoint = null)
	{
		StopWalking();
		if (base.gameObject.activeSelf)
		{
			moveCoroutine = StartCoroutine((_pathData == null) ? WalkingRoutine(Trans.position, new Vector3(1f, 0f, 1f)) : WalkingRoutine(_firstPoint, _pathData));
		}
	}

	private IEnumerator MovingRoutine(BezierPath _path)
	{
		if (_path.count == 0)
		{
			StopWalking();
			yield break;
		}
		float speed = GetSpeed();
		float length = 0f;
		for (int i = 1; i < _path.count - 1; i++)
		{
			length += Vector3.Distance(_path[i], _path[i - 1]);
		}
		Vector3 pos = _path.nodes.First().position;
		Trans.position = pos;
		MoveStart(pos);
		Vector3 posPrev = Trans.localPosition;
		iTween.MoveTo(base.gameObject, iTween.Hash("path", _path.nodes, "time", length / speed, "looktime", 0.5f, "easetype", "linear", "oncomplete", "StopWalking"));
		yield return null;
		while (true)
		{
			pos = Trans.localPosition;
			MoveStep(Trans, pos + pos - posPrev, 0f);
			posPrev = pos;
			yield return null;
		}
	}

	private IEnumerator MovingRoutine(params Vector3[] _path)
	{
		if (_path.Length == 0)
		{
			StopWalking();
			yield break;
		}
		float speed = GetSpeed();
		int pnt = 0;
		yield return null;
		while (pnt < _path.Length)
		{
			IsMoving = true;
			Vector3 destination = _path[pnt];
			if (pnt == 0)
			{
				MoveStart(destination);
			}
			while ((Trans.localPosition - destination).sqrMagnitude >= 0.3f && IsMoving)
			{
				if (!IsPaused)
				{
					MoveStep(Trans, destination, speed);
				}
				yield return null;
			}
			int num;
			pnt = (num = pnt + 1);
			if (num < _path.Length)
			{
				yield return new WaitForSeconds(UnityEngine.Random.Range(WaitMin, WaitMax));
			}
			while (IsPaused)
			{
				yield return null;
			}
		}
		StopWalking();
	}

	private IEnumerator WalkingRoutine(Vector3 _center, Vector2 _area)
	{
		float speed = GetSpeed();
		while (true)
		{
			float halfYardWidth = _area.x * 0.5f;
			float halfYardHeight = _area.y * 0.5f;
			IsMoving = true;
			Vector3 destination = _center + new Vector3(UnityEngine.Random.Range(0f - halfYardWidth, halfYardWidth), 0f, UnityEngine.Random.Range(0f - halfYardHeight, halfYardHeight));
			MoveStart(destination);
			while ((Trans.localPosition - destination).sqrMagnitude >= 0.3f && IsMoving)
			{
				if (!IsPaused)
				{
					MoveStep(Trans, destination, speed);
				}
				yield return null;
			}
			MoveStop();
			yield return new WaitForSeconds(UnityEngine.Random.Range(WaitMin, WaitMax));
			while (IsPaused)
			{
				yield return null;
			}
		}
	}

	private IEnumerator WalkingRoutineGlobal(Vector3 _center, Vector2 _area)
	{
		Transform parent = Trans.parent;
		float speed = GetSpeed();
		float halfYardWidth = _area.x * 0.5f;
		float halfYardHeight = _area.y * 0.5f;
		while (true)
		{
			IsMoving = true;
			Vector3 destination = _center + new Vector3(UnityEngine.Random.Range(0f - halfYardWidth, halfYardWidth), 0f, UnityEngine.Random.Range(0f - halfYardHeight, halfYardHeight));
			if (parent != null)
			{
				destination = parent.InverseTransformPoint(destination);
			}
			MoveStart(destination);
			while ((Trans.localPosition - destination).sqrMagnitude >= 0.3f && IsMoving)
			{
				if (!IsPaused)
				{
					MoveStep(Trans, destination, speed);
				}
				yield return null;
			}
			MoveStop();
			yield return new WaitForSeconds(UnityEngine.Random.Range(WaitMin, WaitMax));
			while (IsPaused)
			{
				yield return null;
			}
		}
	}

	protected bool CheckFree(Vector3 _destination)
	{
		return CheckFree(_destination, GetOthers(), GetHalfSize());
	}

	protected float? DoLocalAvoidance()
	{
		return DoLocalAvoidance(GetOthers(), GetHalfSize());
	}

	protected bool CheckFree(Vector3 _destination, List<Unit> _others, float _size)
	{
		foreach (Unit _other in _others)
		{
			if (_other == null || _other == View.Entity || !((_destination - _other.Trans.localPosition).magnitude < _size * 0.75f))
			{
				continue;
			}
			return true;
		}
		return false;
	}

	protected float? DoLocalAvoidance(List<Unit> _others, float _size)
	{
		float num = float.MaxValue;
		bool flag = false;
		float num2 = _size * 2f;
		float num3 = Time.deltaTime * 3f;
		foreach (Unit _other in _others)
		{
			if (_other == null || _other == View.Entity)
			{
				continue;
			}
			Vector3 vector = Trans.localPosition - _other.Trans.localPosition;
			num = vector.magnitude;
			if (num < num2)
			{
				flag = true;
				float num4 = Mathf.Max(-0.35f, Vector3.Dot(MoveVector, _other.MoveVector));
				float num5 = Mathf.Max(0f, _size - num) * num3;
				float num6 = Mathf.Max(0f, num2 - num) * num3 * 0.5f;
				if (num4 < 0f)
				{
					Trans.localPosition += vector * num5 * 0.5f;
					Trans.localPosition -= (num4 - 0.1f) * new Vector3(vector.z, 0f, 0f - vector.x) * num6;
				}
				else if (Math.Abs(num4) < 0.01f)
				{
					Trans.localPosition += vector * num5 * 0.5f;
					Trans.localPosition += new Vector3(vector.z, 0f, 0f - vector.x) * num6 * 0.25f;
				}
				else
				{
					Trans.localPosition += vector * num5;
				}
			}
		}
		return (!flag) ? ((float?)null) : new float?(num);
	}

	private IEnumerator WalkingRoutine(UnitPathPosition currentPoint, UnitPath _pathData)
	{
		UnitPathPosition previousPoint = null;
		if (currentPoint == null)
		{
			currentPoint = _pathData.GetNearest(Trans.position);
		}
		float speed = GetSpeed();
		float size = GetHalfSize();
		List<Unit> units = GetOthers();
		while (true)
		{
			int fails = 0;
			bool failed = false;
			Vector3 destination;
			while (true)
			{
				destination = currentPoint.GetRandomPoint(true, Trans.parent);
				if (CheckFree(destination, units, size) || fails >= 5)
				{
					break;
				}
				fails++;
			}
			float failTimeout = 0f;
			float distPrev = float.MaxValue;
			IsMoving = true;
			MoveStart(destination);
			while (Trans.localPosition != destination && IsMoving)
			{
				if (IsPaused)
				{
					yield return null;
					continue;
				}
				MoveStep(Trans, destination, speed);
				float? dstFloat = DoLocalAvoidance(units, size);
				if (dstFloat.HasValue && dstFloat.HasValue && distPrev >= dstFloat.GetValueOrDefault())
				{
					failTimeout += Time.deltaTime;
				}
				distPrev = ((!dstFloat.HasValue) ? float.MaxValue : dstFloat.Value);
				if (failTimeout >= 1f)
				{
					failed = true;
					break;
				}
				yield return null;
			}
			IsMoving = false;
			MoveStop();
			if (failed)
			{
				previousPoint = currentPoint;
				currentPoint = _pathData.GetNearest(Trans.position);
			}
			UnitPathPosition node = _pathData.GetNext(currentPoint, previousPoint);
			yield return new WaitForSeconds(UnityEngine.Random.Range(node.Wait.Left, node.Wait.Right) * ((!failed) ? 1f : 0.05f));
			while (IsPaused)
			{
				yield return null;
			}
			previousPoint = currentPoint;
			currentPoint = node;
		}
	}

	protected virtual void MoveStart(Vector3 _destination)
	{
		MoveVector = Vector3.zero;
		appearance.OnMove(((!(Trans.parent != null)) ? Vector3.zero : Trans.parent.position) + _destination);
	}

	protected virtual void MoveStep(Transform _trans, Vector3 _destination, float _speed)
	{
		appearance.OnMove(((!(Trans.parent != null)) ? Vector3.zero : Trans.parent.position) + _destination);
		MoveVector = _destination - _trans.localPosition;
		_trans.localPosition = Vector3.MoveTowards(_trans.localPosition, _destination, Time.deltaTime * _speed);
		onMove.Execute(this, _destination);
	}

	protected virtual void MoveStop()
	{
		MoveVector = Vector3.zero;
		appearance.OnStop();
		Action<Unit> action = onStop;
		onStop = null;
		action.Execute(this);
		onStop = action;
	}

	protected virtual void OnDisable()
	{
		IsMoving = false;
	}
}
