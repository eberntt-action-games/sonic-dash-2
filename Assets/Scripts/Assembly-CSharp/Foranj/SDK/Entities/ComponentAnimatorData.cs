using JetBrains.Annotations;
using UnityEngine;

namespace Foranj.SDK.Entities
{
	public class ComponentAnimatorData : ComponentDataBase<ComponentAnimator, ComponentAnimatorSettings>
	{
		[NotNull]
		private Animator[] animators = new Animator[0];

		private Animator animator
		{
			get
			{
				return animators.First();
			}
		}

		public float AnimationLength
		{
			get
			{
				if (animator == null)
				{
					return 0f;
				}
				return animator.GetCurrentAnimatorStateInfo(0).length;
			}
		}

		public float TimeTillAnimationEnd
		{
			get
			{
				if (animator == null)
				{
					return 0f;
				}
				AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
				return (1f - currentAnimatorStateInfo.normalizedTime) * currentAnimatorStateInfo.length;
			}
		}

		public override void OnViewEnable(EntityView _viewObject)
		{
			base.OnViewEnable(_viewObject);
			animators = _viewObject.GetComponentsInChildren<Animator>(true);
		}

		public override void OnViewDisable()
		{
			base.OnViewDisable();
			animators = new Animator[0];
		}

		public override void OnStateChanged(byte _stateIndex)
		{
			if (!(animator == null))
			{
				AnimState? animState = base.Settings[_stateIndex];
				if (animState.HasValue)
				{
					SwitchToState(animState.Value.Name);
				}
			}
		}

		public void SwitchToState(string _animName)
		{
			Animator[] array = animators;
			foreach (Animator animator in array)
			{
				if (!(animator.runtimeAnimatorController == null))
				{
					animator.Play(_animName);
				}
			}
		}

		public void SetPosition(float _position)
		{
			Animator[] array = animators;
			foreach (Animator animator in array)
			{
				if (!(animator.runtimeAnimatorController == null))
				{
					animator.Play(animator.GetCurrentAnimatorStateInfo(0).fullPathHash, 0, _position);
				}
			}
		}

		public bool HasParameter(int _hash)
		{
			if (animator == null)
			{
				return false;
			}
			AnimatorControllerParameter[] parameters = animator.parameters;
			foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
			{
				if (animatorControllerParameter.nameHash == _hash)
				{
					return true;
				}
			}
			return false;
		}

		public bool HasParameter(string _name)
		{
			return HasParameter(Animator.StringToHash(_name));
		}

		public void ResetTrigger(params string[] _trigger)
		{
			Animator[] array = animators;
			foreach (Animator animator in array)
			{
				for (int num = _trigger.Length - 1; num >= 0; num--)
				{
					animator.ResetTrigger(_trigger[num]);
				}
			}
		}

		public void SetTrigger(string _trigger)
		{
			Animator[] array = animators;
			foreach (Animator animator in array)
			{
				animator.SetTrigger(_trigger);
			}
		}

		public void SetTrigger(int _hash)
		{
			Animator[] array = animators;
			foreach (Animator animator in array)
			{
				animator.SetTrigger(_hash);
			}
		}

		public void SetFloat(string _name, float _value)
		{
			Animator[] array = animators;
			foreach (Animator animator in array)
			{
				animator.SetFloat(_name, _value);
			}
		}

		public void SetFloat(int _hash, float _value)
		{
			Animator[] array = animators;
			foreach (Animator animator in array)
			{
				animator.SetFloat(_hash, _value);
			}
		}

		public void SetInteger(string _name, int _value)
		{
			Animator[] array = animators;
			foreach (Animator animator in array)
			{
				animator.SetInteger(_name, _value);
			}
		}

		public void SetInteger(int _hash, int _value)
		{
			Animator[] array = animators;
			foreach (Animator animator in array)
			{
				animator.SetInteger(_hash, _value);
			}
		}

		public void SetBool(string _name, bool _value)
		{
			Animator[] array = animators;
			foreach (Animator animator in array)
			{
				animator.SetBool(_name, _value);
			}
		}

		public void SetBool(int _hash, bool _value)
		{
			Animator[] array = animators;
			foreach (Animator animator in array)
			{
				animator.SetBool(_hash, _value);
			}
		}
	}
}
