using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class ClearableObjectItem : MonoBehaviour
{
	public enum ClearState : byte
	{
		Uncleared = 0,
		Clearing = 1,
		ClearingEnd = 2,
		Cleared = 3
	}

	[SerializeField]
	[HideInInspector]
	private Animator anims;

	[HideInInspector]
	public ClearableObject Owner;

	[HideInInspector]
	public Collider Collider;

	[NonSerialized]
	public float Life;

	public float DamagePerSecond = 1f;

	private ClearState state;

	public ClearState State
	{
		get
		{
			return state;
		}
		set
		{
			if (state != value)
			{
				ClearState a = state;
				state = value;
				string stateName = state.ToString();
				if (anims.HasState(0, Animator.StringToHash(stateName)))
				{
					anims.Play(stateName);
				}
				this.OnStateChanged.Execute(this, a, state);
			}
		}
	}

	public event Action<ClearableObjectItem, ClearState, ClearState> OnStateChanged;

	private void OnEnable()
	{
		Collider.enabled = false;
	}
}
