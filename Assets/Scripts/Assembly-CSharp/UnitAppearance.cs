using System;
using System.Collections;
using System.Collections.Generic;
using Spine;
using UnityEngine;

public abstract class UnitAppearance : MonoBehaviour, ISerializationCallbackReceiver
{
	public enum FlipState : byte
	{
		Unchanged = 0,
		Right = 1,
		Left = 2
	}

	[Serializable]
	public class AnimationState
	{
		[Tooltip("Имя анимации")]
		public StringHashed AnimationName = "Idle";

		[Tooltip("Фиксированый поворот для указанной анимации")]
		public FlipState FlipState;

		[Tooltip("Дополнительное время в секундах до смены на следующую анимацию/передвижение")]
		public float DurationOffset;

		public string Value
		{
			get
			{
				return AnimationName.Value;
			}
		}

		public int Hash
		{
			get
			{
				return AnimationName.Hash;
			}
		}

		public AnimationState()
		{
		}

		public AnimationState(StringHashed _name, FlipState _state = FlipState.Unchanged, float _durationOffset = 0f)
		{
			AnimationName = _name;
			DurationOffset = _durationOffset;
		}

		public static implicit operator string(AnimationState _value)
		{
			return _value.AnimationName.Value;
		}

		public static implicit operator int(AnimationState _value)
		{
			return _value.AnimationName.Hash;
		}

		public static explicit operator AnimationState(string _value)
		{
			return new AnimationState(_value);
		}

		public override string ToString()
		{
			return AnimationName;
		}
	}

	public Animator Animator;

	public Transform ScalingNode;

	public bool CallWithTriggers;

	[SerializeField]
	private List<AnimationState> _idleAnimationStates = new List<AnimationState>();

	public StringHashed OnPauseAnimation;

	protected Transform trans;

	public bool IsMoving;

	private Coroutine randomUpdater;

	private float _speed;

	[SerializeField]
	[HideInInspector]
	private List<StringHashed> idleAnimationStates = new List<StringHashed>();

	public List<AnimationState> IdleAnimationStates
	{
		get
		{
			return _idleAnimationStates;
		}
	}

	public bool IsAnimatorReady
	{
		get
		{
			return Animator != null && Animator.isInitialized;
		}
	}

	public abstract bool Reverted { get; set; }

	public float speed
	{
		get
		{
			return _speed;
		}
		set
		{
			_speed = value;
			Animator.SetFloat(Hash.idSpeed, _speed);
		}
	}

	protected virtual void Awake()
	{
		Animator = GetComponent<Animator>();
		if (!Animator)
		{
			Animator = GetComponentInChildren<Animator>(true);
		}
		trans = base.transform;
		if (!ScalingNode)
		{
			ScalingNode = trans;
		}
	}

	public abstract void TurnToward(Vector3 _position);

	public virtual void TurnToPlayer()
	{
		TurnToward(trans.position + Vector3.one);
	}

	public virtual void TriggerState(int _animNameHash)
	{
		if (IsAnimatorReady)
		{
			if (CallWithTriggers)
			{
				Animator.SetTrigger(_animNameHash);
			}
			else if (Animator.HasState(0, _animNameHash))
			{
				Animator.Play(_animNameHash);
			}
		}
	}

	public virtual void TriggerState(string _animName)
	{
		TriggerState(Animator.StringToHash(_animName));
	}

	public static UnitAppearance Spawn(Transform _appearanceNode, Transform _appearancePrefab)
	{
		Transform transform = UnityEngine.Object.Instantiate(_appearancePrefab);
		transform.parent = _appearanceNode;
		transform.localPosition = Vector3.zero;
		TweenScaleMulti.Begin(transform.gameObject, 0.75f, transform.transform.localScale, Vector3.one * 0.05f, Vector3.one * 1.1f, Vector3.one);
		return transform.GetComponent<UnitAppearance>();
	}

	public static void Despawn(UnitAppearance _appearance)
	{
		if ((bool)_appearance)
		{
			UnityEngine.Object.Destroy(_appearance.gameObject);
		}
	}

	public virtual void OnMove(Vector3 position, float speed = 1f)
	{
		IsMoving = true;
		TriggerState(Hash.idMove);
		if (IsAnimatorReady)
		{
			Animator.SetFloat("speed", Mathf.Clamp(speed, 0.1f, 2.5f));
		}
	}

	public virtual void OnStop()
	{
		IsMoving = false;
		if (CallWithTriggers)
		{
			Animator.ResetTrigger(Hash.idMove);
		}
		if (IsAnimatorReady && IdleAnimationStates.Count > 0)
		{
			StartRandomUpdater();
			TriggerState(IdleAnimationStates.GetRandom().Hash);
		}
	}

	public void StartRandomUpdater()
	{
		if (IsAnimatorReady)
		{
			if (randomUpdater != null)
			{
				StopCoroutine(randomUpdater);
			}
			randomUpdater = StartCoroutine(randomUpdateRoutine());
		}
	}

	private IEnumerator randomUpdateRoutine()
	{
		do
		{
			Animator.SetFloat(Hash.random, UnityEngine.Random.value);
			yield return new WaitForSeconds(1f);
		}
		while (!IsMoving);
		randomUpdater = null;
	}

	public virtual void OnPause()
	{
		if (!string.IsNullOrEmpty(OnPauseAnimation.Value))
		{
			Animator.Play(OnPauseAnimation.Hash);
		}
	}

	public float CurrentAnimationTime()
	{
		if (!Animator)
		{
			return 0f;
		}
		return Animator.GetCurrentAnimatorStateInfo(0).length;
	}

	public float CurrentAnimationTimeLeft()
	{
		if (!Animator)
		{
			return 0f;
		}
		AnimatorStateInfo currentAnimatorStateInfo = Animator.GetCurrentAnimatorStateInfo(0);
		return currentAnimatorStateInfo.length * (1f - currentAnimatorStateInfo.normalizedTime);
	}

	public Coroutine WaitForAnim(bool _precise = false)
	{
		return StartCoroutine((!_precise) ? RWaitForAnim() : RWaitForAnimPrecise());
	}

	private IEnumerator RWaitForAnim()
	{
		yield return null;
		AnimatorStateInfo info = Animator.GetCurrentAnimatorStateInfo(0);
		yield return new WaitForSeconds(info.length * (1f - info.normalizedTime));
	}

	private IEnumerator RWaitForAnimPrecise()
	{
		int animName = Animator.GetCurrentAnimatorStateInfo(0).shortNameHash;
		while (animName == Animator.GetCurrentAnimatorStateInfo(0).shortNameHash)
		{
			yield return null;
		}
	}

	private void OnValidate()
	{
		AnimatorResetter component = GetComponent<AnimatorResetter>();
		if (component == null)
		{
			base.gameObject.AddComponent<AnimatorResetter>();
		}
	}

	public static void StartAnimationLoop(UnitAppearance _unit, MonoBehaviour _owner, ref Coroutine _routine)
	{
		_owner.StopCoroutine(ref _routine);
		if (_unit == null || _unit.IdleAnimationStates.Count == 0)
		{
			return;
		}
		Animator animator = _unit.Animator;
		if (animator != null)
		{
			_owner.StartCoroutine(UpdateAnimation(animator, _unit.IdleAnimationStates), ref _routine);
			return;
		}
		SkeletonAnimation component = _unit.GetComponent<SkeletonAnimation>();
		if (component != null)
		{
			_owner.StartCoroutine(UpdateAnimation(component, _unit.IdleAnimationStates), ref _routine);
		}
	}

	private static IEnumerator UpdateAnimation(Animator _animator, List<AnimationState> _animations)
	{
		while (true)
		{
			AnimationState currentState = _animations.GetRandom();
			_animator.Play(currentState.Hash);
			yield return null;
			AnimatorStateInfo state = _animator.GetCurrentAnimatorStateInfo(0);
			yield return new WaitForSeconds(state.length * (1f - state.normalizedTime) + currentState.DurationOffset);
		}
	}

	private static IEnumerator UpdateAnimation(SkeletonAnimation _spine, List<AnimationState> _animations)
	{
		while (true)
		{
			AnimationState currentState = _animations.GetRandom();
			_spine.AnimationName = currentState;
			yield return null;
			TrackEntry state = _spine.state.GetCurrent(0);
			yield return new WaitForSeconds(state.EndTime - state.Time + currentState.DurationOffset);
		}
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
		if (idleAnimationStates.Count <= 0)
		{
			return;
		}
		foreach (StringHashed idleAnimationState in idleAnimationStates)
		{
			_idleAnimationStates.Add(new AnimationState(idleAnimationState));
		}
		idleAnimationStates = null;
	}
}
