using System;
using System.Collections;
using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.UI;

public class UITraningAnimation : WindowBase
{
	[Serializable]
	public class TraningAnimation
	{
		public TraningAnimationEnum State;

		public Animator Animator;

		public string AnimationName = "Anim";
	}

	public Button OkButton;

	[SerializeField]
	private Animator okAnimator;

	[SerializeField]
	private TraningAnimation[] animatorList;

	[SerializeField]
	private Text titleText;

	private TraningAnimation currentState;

	private Animator currentAnimator
	{
		get
		{
			return (currentState == null) ? null : currentState.Animator;
		}
	}

	protected override bool TryClose()
	{
		return OkButton.enabled;
	}

	protected override void Awake()
	{
		base.Awake();
		OkButton.onClick.AddListener(base.Close);
		TraningAnimation[] array = animatorList;
		foreach (TraningAnimation traningAnimation in array)
		{
			if (traningAnimation.Animator != null)
			{
				traningAnimation.Animator.gameObject.SetActive(false);
			}
		}
	}

	public override void OnClose()
	{
		GameCamera.Disallow(this);
		if (currentState != null)
		{
			if (currentAnimator != null)
			{
				currentAnimator.gameObject.SetActive(false);
			}
			currentState = null;
		}
		StopAllCoroutines();
		base.OnClose();
	}

	public override void OnOpen()
	{
		GameCamera.Allow(this, GameCamera.Restrictions.None, null, new GameObject[1] { OkButton.gameObject });
		titleText.text = Language.Get(currentState.State.ToString());
		if (currentAnimator == null)
		{
			ResetOkButton();
			base.OnOpen();
			return;
		}
		OkButton.enabled = false;
		okAnimator.Play("off");
		currentAnimator.gameObject.SetActive(true);
		currentAnimator.CrossFade(currentState.AnimationName, 0f);
		AnimationEventPasser component = currentAnimator.GetComponent<AnimationEventPasser>();
		if (component != null)
		{
			component.OnAnimationEvent = ResetOkButton;
		}
		else
		{
			StartCoroutine(ResetOkButtonTimed(currentAnimator));
		}
		base.OnOpen();
	}

	private IEnumerator ResetOkButtonTimed(Animator _anim)
	{
		yield return null;
		yield return new WaitForSeconds(_anim.GetCurrentAnimatorStateInfo(0).length - 1.2f);
		ResetOkButton();
	}

	private void ResetOkButton()
	{
		if (!OkButton.enabled)
		{
			OkButton.enabled = true;
			okAnimator.Play("on", 0);
		}
	}

	public void PlayAnim(TraningAnimationEnum anim, bool _canSkip = false)
	{
		currentState = animatorList[(uint)anim];
		Open();
		if (_canSkip)
		{
			ResetOkButton();
		}
	}
}
