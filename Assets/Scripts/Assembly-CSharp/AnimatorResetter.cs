using System.Collections.Generic;
using UnityEngine;

public class AnimatorResetter : MonoBehaviour
{
	private class TransformState
	{
		public bool SkipThis;

		private Vector3 Position;

		private Vector3 Scale;

		private Quaternion Rotation;

		private bool Enabled;

		private bool gotRnd;

		private Sprite UsedSprite;

		private bool gotOrder;

		private float Order;

		private TransformState[] Substates;

		public TransformState(Transform _trans)
		{
			Position = _trans.localPosition;
			Scale = _trans.localScale;
			Rotation = _trans.localRotation;
			Enabled = _trans.gameObject.activeSelf;
			SpriteRenderer component = _trans.GetComponent<SpriteRenderer>();
			if (component != null)
			{
				gotRnd = true;
				UsedSprite = component.sprite;
			}
			AnimatableSortingOrder component2 = _trans.GetComponent<AnimatableSortingOrder>();
			if (component2 != null)
			{
				gotOrder = true;
				Order = component2.sortingLayer;
			}
			Substates = new TransformState[_trans.childCount];
			for (int num = Substates.Length - 1; num >= 0; num--)
			{
				Substates[num] = new TransformState(_trans.GetChild(num));
			}
		}

		public void Apply(Transform _tran)
		{
			if (!SkipThis)
			{
				_tran.localPosition = Position;
				_tran.localScale = Scale;
				_tran.localRotation = Rotation;
				_tran.gameObject.SetActive(Enabled);
				if (gotRnd)
				{
					SpriteRenderer component = _tran.GetComponent<SpriteRenderer>();
					if (component != null)
					{
						component.sprite = UsedSprite;
					}
				}
				if (gotOrder)
				{
					AnimatableSortingOrder component2 = _tran.GetComponent<AnimatableSortingOrder>();
					if (component2 != null)
					{
						component2.sortingLayer = Order;
					}
				}
			}
			for (int num = Substates.Length - 1; num >= 0; num--)
			{
				Substates[num].Apply(_tran.GetChild(num));
			}
		}
	}

	private class AnimatorParameterValue
	{
		public AnimatorControllerParameterType m_Type;

		public float m_Float;

		public bool m_Bool;

		public int m_Int;
	}

	private class AnimatorLayerState
	{
		public int m_ShortNameHash;

		public float m_NormalizedTime;
	}

	public Animator Animator;

	private TransformState cache;

	private Dictionary<int, AnimatorParameterValue> m_Parameters;

	private AnimatorLayerState[] m_LayerStates;

	private void Reset()
	{
		Animator = GetComponentInChildren<Animator>();
	}

	private void Init()
	{
		if (Animator == null)
		{
			Debug.LogError(string.Concat("Object ", this, " does not have an Animator inside"));
			return;
		}
		m_Parameters = new Dictionary<int, AnimatorParameterValue>();
		AnimatorControllerParameter[] parameters = Animator.parameters;
		foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
		{
			if (animatorControllerParameter.type != AnimatorControllerParameterType.Trigger)
			{
				AnimatorParameterValue animatorParameterValue = new AnimatorParameterValue();
				animatorParameterValue.m_Type = animatorControllerParameter.type;
				m_Parameters.Add(animatorControllerParameter.nameHash, animatorParameterValue);
			}
		}
		m_LayerStates = new AnimatorLayerState[Animator.layerCount];
		for (int j = 0; j < m_LayerStates.Length; j++)
		{
			m_LayerStates[j] = new AnimatorLayerState();
		}
	}

	private void OnEnable()
	{
		if (cache == null)
		{
			cache = new TransformState(base.transform)
			{
				SkipThis = true
			};
		}
		if (!(Animator != null) || m_Parameters == null)
		{
			return;
		}
		foreach (KeyValuePair<int, AnimatorParameterValue> parameter in m_Parameters)
		{
			switch (parameter.Value.m_Type)
			{
			case AnimatorControllerParameterType.Bool:
				Animator.SetBool(parameter.Key, parameter.Value.m_Bool);
				break;
			case AnimatorControllerParameterType.Float:
				Animator.SetFloat(parameter.Key, parameter.Value.m_Float);
				break;
			case AnimatorControllerParameterType.Int:
				Animator.SetInteger(parameter.Key, parameter.Value.m_Int);
				break;
			}
		}
		for (int i = 0; i < m_LayerStates.Length; i++)
		{
			Animator.Play(m_LayerStates[i].m_ShortNameHash, i, m_LayerStates[i].m_NormalizedTime);
		}
		Animator.Update(0f);
	}

	private void OnDisable()
	{
		if (Animator == null || m_Parameters == null)
		{
			Init();
		}
		if (cache != null)
		{
			cache.Apply(base.transform);
			if (Animator != null)
			{
				Animator.Rebind();
			}
		}
		if (!(Animator != null))
		{
			return;
		}
		foreach (KeyValuePair<int, AnimatorParameterValue> parameter in m_Parameters)
		{
			switch (parameter.Value.m_Type)
			{
			case AnimatorControllerParameterType.Bool:
				parameter.Value.m_Bool = Animator.GetBool(parameter.Key);
				break;
			case AnimatorControllerParameterType.Float:
				parameter.Value.m_Float = Animator.GetFloat(parameter.Key);
				break;
			case AnimatorControllerParameterType.Int:
				parameter.Value.m_Int = Animator.GetInteger(parameter.Key);
				break;
			}
		}
		for (int i = 0; i < m_LayerStates.Length; i++)
		{
			AnimatorStateInfo currentAnimatorStateInfo = Animator.GetCurrentAnimatorStateInfo(i);
			m_LayerStates[i].m_ShortNameHash = currentAnimatorStateInfo.shortNameHash;
			m_LayerStates[i].m_NormalizedTime = currentAnimatorStateInfo.normalizedTime;
		}
	}
}
