using System;
using System.Collections;
using UnityEngine;

public class FarmBarnAnimator : MonoBehaviour
{
	public const string grow = "grow_{0}_{1}";

	public const string ready = "ready_";

	public const string harwest = "harvest_";

	public const string idle = "idle";

	public bool inProcess;

	private Animator anim;

	public FarmBarnAnimatorsController Owner;

	public FarmBarmAnimState currentState = FarmBarmAnimState.idle;

	[SerializeField]
	private FarmBarnAppearance appearance;

	public Vector3 myPosition
	{
		get
		{
			return base.transform.position;
		}
	}

	private Animator animator
	{
		get
		{
			return anim ?? (anim = ((!(GetComponent<Animator>() == null)) ? GetComponent<Animator>() : GetComponentInChildren<Animator>()));
		}
	}

	public Transform Trans
	{
		get
		{
			return base.transform;
		}
	}

	public bool IsMoving { get; protected set; }

	public static event Action<FarmBarnAnimator> OnClick;

	public void SwitchToState(string _animName)
	{
		if (!(animator.runtimeAnimatorController == null))
		{
			if (animator.HasState(0, Animator.StringToHash(_animName)))
			{
				animator.Play(_animName);
			}
			else
			{
				Debug.LogWarning("Animation with name " + _animName + " is not found");
			}
		}
	}

	public void SetBool(string _name, bool _value)
	{
		if (Owner != null)
		{
			animator.SetBool(_name, _value);
		}
	}

	public void SetTrigger(string _trigger)
	{
		if (Owner != null)
		{
			animator.SetTrigger(_trigger);
		}
	}

	public void StartAnimation(FarmBarmAnimState state, int subState = 1)
	{
		currentState = state;
		inProcess = true;
		if (!(Owner != null))
		{
			return;
		}
		if (!Owner.IsAnimal)
		{
			switch (state)
			{
			case FarmBarmAnimState.grow:
				SwitchToState(string.Format("grow_{0}_{1}", Owner.AnimatorName, subState));
				break;
			case FarmBarmAnimState.harvest:
				SwitchToState("harvest_" + Owner.AnimatorName);
				break;
			case FarmBarmAnimState.ready:
				SwitchToState("ready_" + Owner.AnimatorName);
				break;
			}
			return;
		}
		switch (state)
		{
		case FarmBarmAnimState.grow:
			SetBool("IsHungry", false);
			SetBool("IsReady", false);
			MoveAround(Owner.PathData.Path);
			break;
		case FarmBarmAnimState.harvest:
			SetBool("IsHungry", true);
			SetBool("IsReady", false);
			SetTrigger("Idle" + UnityEngine.Random.Range(1, 4));
			StopWalking();
			break;
		case FarmBarmAnimState.ready:
			SetBool("IsHungry", false);
			SetBool("IsReady", true);
			SetTrigger("Idle" + UnityEngine.Random.Range(1, 4));
			StopWalking();
			break;
		}
	}

	public bool TryStartAnimation(FarmBarmAnimState state, int subState = 1)
	{
		if (currentState == state)
		{
			return false;
		}
		inProcess = true;
		StartAnimation(state, subState);
		return true;
	}

	public void TryStartAnimation(int subState)
	{
		if (inProcess)
		{
			inProcess = true;
			StartAnimation(FarmBarmAnimState.grow, subState);
		}
	}

	public void StopAnimation()
	{
		if (Owner != null && !Owner.IsAnimal && !inProcess)
		{
			SwitchToState("idle");
		}
	}

	public void MouseEnter(bool startJob = true)
	{
		inProcess = true;
		FarmBarmAnimState farmBarmAnimState = ((!startJob) ? FarmBarmAnimState.harvest : FarmBarmAnimState.grow);
		if (currentState != farmBarmAnimState)
		{
			StartAnimation(farmBarmAnimState);
			if (!Owner.IsAnimal)
			{
				Owner.StartGrowAnim(currentState, this);
			}
		}
	}

	public void StopWalking()
	{
		IsMoving = false;
		StopAllCoroutines();
		MoveStop();
	}

	private void MoveStop()
	{
		appearance.OnStop();
	}

	private void MoveAround(UnitPath _pathData, UnitPathPosition _firstPoint = null)
	{
		StopWalking();
		StartCoroutine(WalkingRoutine(_firstPoint, _pathData));
	}

	private float GetSpeed()
	{
		return Owner.speed;
	}

	private float GetSize()
	{
		return 0.5f;
	}

	private void MoveStart(Vector3 targetPosition, Vector3 startPosition)
	{
		appearance.OnMove(targetPosition, startPosition);
	}

	private void MoveStep(Transform _trans, Vector3 _destination, float _speed)
	{
		_trans.localPosition = Vector3.MoveTowards(_trans.localPosition, _destination, Time.deltaTime * _speed);
	}

	private IEnumerator WalkingRoutine(UnitPathPosition currentPoint, UnitPath _pathData)
	{
		Transform trans = base.transform;
		UnitPathPosition previousPoint = null;
		if (currentPoint == null)
		{
			currentPoint = _pathData.GetRandom();
		}
		float speed = GetSpeed();
		float size = GetSize();
		FarmBarnAnimator[] units = Owner.animators;
		while (true)
		{
			int fails = 0;
			bool failed = false;
			Vector3 destination;
			while (true)
			{
				destination = currentPoint.GetRandomPoint(true, trans.parent);
				bool flag = false;
				FarmBarnAnimator[] array = units;
				foreach (FarmBarnAnimator farmBarnAnimator in array)
				{
					if (!(farmBarnAnimator == this) && (destination - farmBarnAnimator.gameObject.transform.localPosition).magnitude < size + 0.75f)
					{
						flag = true;
						break;
					}
				}
				if (!flag || fails >= 5)
				{
					break;
				}
				fails++;
			}
			float failTimeout = 0f;
			float distPrev = float.MaxValue;
			IsMoving = true;
			MoveStart(destination, base.transform.localPosition);
			while (trans.localPosition != destination && IsMoving)
			{
				MoveStep(trans, destination, speed);
				float dstFloat = float.MaxValue;
				bool isCollided = false;
				FarmBarnAnimator[] array2 = units;
				foreach (FarmBarnAnimator farmBarnAnimator2 in array2)
				{
					if (!(farmBarnAnimator2 == this))
					{
						Vector3 vector = trans.localPosition - farmBarnAnimator2.gameObject.transform.position;
						dstFloat = vector.magnitude;
						if (dstFloat < size)
						{
							isCollided = true;
							trans.localPosition += vector * Mathf.Max(0f, size - dstFloat) * Time.deltaTime * 3f;
						}
					}
				}
				if (isCollided && distPrev >= dstFloat)
				{
					failTimeout += Time.deltaTime;
				}
				distPrev = dstFloat;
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
				currentPoint = _pathData.GetNearest(trans.position);
			}
			UnitPathPosition node = _pathData.GetNext(currentPoint, previousPoint);
			yield return new WaitForSeconds(UnityEngine.Random.Range(node.Wait.Left, node.Wait.Right) * ((!failed) ? 1f : 0.05f));
			previousPoint = currentPoint;
			currentPoint = node;
		}
	}
}
