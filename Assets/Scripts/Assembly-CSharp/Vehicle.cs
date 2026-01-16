using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK.Tools;
using UnityEngine;

public class Vehicle : MonoBehaviour
{
	public delegate void EventHandler();

	[SerializeField]
	protected BezierPath path;

	[SerializeField]
	protected BezierPath reversePath;

	[SerializeField]
	protected float speed = 5f;

	public string locale_key = "vehicle";

	public static Action<Vehicle> OnVehicleSent;

	protected Collider collider;

	public long ReturnTime = -1L;

	protected Easing.EaseFunction PathEasing = Easing.easeInOutSine;

	public static Dictionary<Type, Vehicle> Vehicles = new Dictionary<Type, Vehicle>();

	protected bool IsGoingBack;

	protected bool IsPathReversed;

	protected EventHandler onReturnOnce;

	[Header("Tilt")]
	[SerializeField]
	protected float tiltPower = 15f;

	[SerializeField]
	protected Transform tiltPivot;

	private float mAngle;

	protected bool tiltRoutineDone = true;

	[Header("Wiggle")]
	[SerializeField]
	protected AnimationCurve wigglePositionCurve;

	[SerializeField]
	protected AnimationCurve wiggleRotationCurve;

	[SerializeField]
	protected Transform wigglePivot;

	[SerializeField]
	protected float wigglePower = 0.15f;

	protected FloatLinearTweener wiggleTweener;

	protected Vector3 originalWigglePosition;

	public bool available { get; protected set; }

	public virtual bool unlocked
	{
		get
		{
			return true;
		}
	}

	public event EventHandler onReturn;

	private int TimeInWay(Transform[] path, int mult = 2)
	{
		float num = 0f;
		for (int i = 1; i < path.Length - 1; i++)
		{
			num += Vector3.Distance(path[i].position, path[i - 1].position);
		}
		float f = num / speed;
		return mult * (Mathf.RoundToInt(f) + 15);
	}

	protected virtual bool UseOrientPath()
	{
		return true;
	}

	public virtual void OnReturn()
	{
		ReturnTime = -1L;
		if (this.onReturn != null)
		{
			this.onReturn();
		}
		if (onReturnOnce != null)
		{
			onReturnOnce();
			onReturnOnce = null;
		}
	}

	protected virtual void Awake()
	{
		Vehicles.AddOnce(GetType(), this);
		collider = GetComponent<Collider>();
		if (path != null)
		{
			base.transform.position = path[0];
		}
		else
		{
			Debug.LogError("Path is null");
		}
		originalWigglePosition = wigglePivot.transform.localPosition;
	}

	private void OnDestroy()
	{
		Type type = GetType();
		if (Vehicles[type] == this)
		{
			Vehicles.Remove(type);
		}
	}

	protected virtual void Start()
	{
	}

	protected virtual void OnDisable()
	{
		tiltRoutineDone = true;
	}

	public virtual void Send(EventHandler _onReturn = null)
	{
		if (available && unlocked)
		{
			if (ReturnTime < 0)
			{
				ReturnTime = Clocks.time + TimeInWay(path.reverseNodes);
			}
			IsGoingBack = true;
			OnVehicleSent.Execute(this);
			onReturnOnce = _onReturn;
			IsPathReversed = reversePath == null;
			Set((!(reversePath != null)) ? path.reverseNodes : reversePath.nodes);
		}
	}

	public void Summon(EventHandler onReturn = null, int skipPoints = 0)
	{
		if (available || !unlocked)
		{
			return;
		}
		if (ReturnTime < 0)
		{
			ReturnTime = Clocks.time + TimeInWay(path.nodes, 1);
		}
		IsPathReversed = false;
		IsGoingBack = false;
		onReturnOnce = onReturn;
		if (skipPoints > 0)
		{
			List<Transform> list = new List<Transform>();
			list.AddRange(path.nodes);
			int num = Mathf.Max(path.nodes.Length - skipPoints, 2);
			while (list.Count > num)
			{
				list.RemoveAt(0);
			}
			if (Vector3.Distance(base.transform.position, path.nodes[path.nodes.Length - 1].position) > Vector3.Distance(list[0].position, path.nodes[path.nodes.Length - 1].position))
			{
				base.transform.position = list[0].position;
			}
			if (UseOrientPath())
			{
				base.transform.rotation = Quaternion.LookRotation(list[1].position - list[0].position);
			}
			Set(list.ToArray());
		}
		Set(path.nodes);
	}

	protected virtual void Set(Transform[] path)
	{
		iTween.Stop(base.gameObject);
		StopCoroutine("StartPathRoutine");
		if (unlocked)
		{
			StartCoroutine("StartPathRoutine", path);
		}
	}

	protected virtual IEnumerator StartPathPrepareRoutine(Transform[] path)
	{
		yield break;
	}

	protected IEnumerator StartPathRoutine(Transform[] path)
	{
		PathBegin();
		Vector3 p = path[1].position;
		Quaternion targetRotation = Quaternion.LookRotation(new Vector3(p.x, base.transform.position.y, p.z) - base.transform.position);
		Quaternion startRotation = base.transform.rotation;
		float w = 0f;
		bool tiltEnabled = !tiltRoutineDone;
		ToggleTilt(false);
		if (UseOrientPath())
		{
			while (w < 1f)
			{
				yield return null;
				w += Time.deltaTime;
				base.transform.rotation = Quaternion.Euler(0f, Mathf.LerpAngle(startRotation.eulerAngles.y, targetRotation.eulerAngles.y, Mathf.Clamp01(w)), 0f);
			}
		}
		yield return null;
		if (tiltEnabled)
		{
			ToggleTilt(true);
		}
		yield return StartCoroutine(StartPathPrepareRoutine(path));
		float length = 0f;
		for (int i = 1; i < path.Length - 1; i++)
		{
			length += Vector3.Distance(path[i].position, path[i - 1].position);
		}
		Transform trans = base.transform;
		float time = length / speed;
		float pos = 0f;
		float timestep = 1f / time;
		Vector3[] prePath = iTween.PreparePath(path);
		int numSections = path.Length;
		while (pos < 1f)
		{
			Vector3 prev = trans.position;
			float posEased = PathEasing(0f, 1f, pos);
			Vector3 pnt = iTween.Interp(prePath, posEased);
			int target = Mathf.Min(Mathf.FloorToInt(posEased * (float)numSections), numSections - 1);
			float u = posEased * (float)numSections - (float)target;
			trans.position = pnt;
			OnMove(trans, prev, pnt, Interp(path[target], path.GetClamped(target + 1), u));
			pos += Time.deltaTime * timestep;
			yield return null;
		}
		PathDone();
	}

	private Vector4 Q2V4(Quaternion _q)
	{
		return new Vector4(_q.x, _q.y, _q.z, _q.w);
	}

	private Quaternion Interp(Transform _a, Transform _b, float _amount)
	{
		_amount = Mathf.Clamp01(_amount);
		return Quaternion.SlerpUnclamped(_a.rotation, _b.rotation, Easing.easeInOutCubic(0f, 1f, _amount));
	}

	protected virtual void OnMove(Transform _trans, Vector3 _positionPrevious, Vector3 _positionCurrent, Quaternion _nodeRotation)
	{
	}

	protected virtual void PathBegin()
	{
		available = false;
		collider.enabled = false;
	}

	protected virtual void PathDone()
	{
		available = !IsGoingBack;
		if (!available)
		{
			IsGoingBack = false;
			IsPathReversed = false;
			Set(path.nodes);
		}
		else
		{
			OnReturn();
			collider.enabled = true;
		}
	}

	private static float SpringLerp(float from, float to, float strength, float deltaTime)
	{
		if (deltaTime > 1f)
		{
			deltaTime = 1f;
		}
		int num = Mathf.RoundToInt(deltaTime * 1000f);
		deltaTime = 0.001f * strength;
		for (int i = 0; i < num; i++)
		{
			from = Mathf.Lerp(from, to, deltaTime);
		}
		return from;
	}

	public void ToggleTilt(bool active)
	{
		if (active != !tiltRoutineDone)
		{
			if (active)
			{
				StartCoroutine("TiltRoutine");
				return;
			}
			StopCoroutine("TiltRoutine");
			tiltRoutineDone = true;
			tiltPivot.localRotation = Quaternion.identity;
		}
	}

	private IEnumerator TiltRoutine()
	{
		tiltRoutineDone = false;
		float yRotation = base.transform.localRotation.eulerAngles.y;
		while (true)
		{
			float y = Mathf.DeltaAngle(base.transform.localRotation.eulerAngles.y, yRotation);
			yRotation = base.transform.localRotation.eulerAngles.y;
			mAngle += y * tiltPower;
			mAngle = SpringLerp(mAngle, 0f, 5f, Time.deltaTime);
			tiltPivot.localRotation = Quaternion.Euler(0f, 0f, 0f - mAngle);
			yield return null;
		}
	}

	protected void ToggleWiggle(bool active)
	{
		wiggleTweener = base.gameObject.GetComponent<FloatLinearTweener>();
		if (!wiggleTweener)
		{
			wiggleTweener = base.gameObject.AddComponent<FloatLinearTweener>();
			wiggleTweener.Set(0f, 0f, 1f, 0.5f, 0.5f, delegate(float value)
			{
				wigglePivot.localPosition = originalWigglePosition + new Vector3(0f, wigglePositionCurve.Evaluate(value) * wigglePower, 0f);
				wigglePivot.localRotation = Quaternion.Euler(0f, 0f, wiggleRotationCurve.Evaluate(value) * wigglePower);
			});
		}
		if (active)
		{
			wiggleTweener.to = 1f;
			wiggleTweener.onFinished = delegate(bool direction)
			{
				if (direction)
				{
					wiggleTweener.PlayReverse();
				}
				else
				{
					wiggleTweener.PlayForward();
				}
			};
			wiggleTweener.PlayForward();
		}
		else
		{
			wiggleTweener.to = 0.5f;
			wiggleTweener.onFinished = null;
			wiggleTweener.PlayForward();
		}
	}
}
