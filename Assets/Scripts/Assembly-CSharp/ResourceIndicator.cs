using System.Collections.Generic;
using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.UI;

public class ResourceIndicator : GUIItem
{
	[SerializeField]
	private TweenScale iconScaleTweener;

	[SerializeField]
	private TweenColor iconColorTweener;

	[SerializeField]
	protected Text label;

	[SerializeField]
	protected UIValueSlider expSlider;

	[SerializeField]
	protected Image icon;

	public Animator panelAnim;

	private int value;

	private int targetValue;

	private int stepsCount;

	public Transform target
	{
		get
		{
			return icon.transform;
		}
	}

	public void IconEnable(bool enable)
	{
		StopAllCoroutines();
		if (enable)
		{
			panelAnim.Play("ShowPanel", 0);
			return;
		}
		this.CallTimeout(delegate
		{
			panelAnim.Play("HidePanel", 0);
		}, 5f);
	}

	private void Awake()
	{
		iconScaleTweener.method = UITweener.Method.EaseInOut;
		iconScaleTweener.to = Vector3.one;
		iconScaleTweener.from = Vector3.one * 1.1f;
		iconColorTweener.method = UITweener.Method.EaseInOut;
	}

	private void OnEnable()
	{
		iconScaleTweener.PlayForward();
		iconScaleTweener.ResetToBeginning();
		iconScaleTweener.PlayForward();
		stepsCount = 0;
	}

	public virtual void AnimationStart()
	{
	}

	public virtual void AnimationEnd()
	{
	}

	protected virtual void SetValue(int value)
	{
		this.value = value;
		if (label != null)
		{
			label.text = value.ToString();
		}
	}

	public virtual void SetTargetValue(int targetValue, int stepsCount)
	{
		this.targetValue = targetValue;
		this.stepsCount += stepsCount;
		if (expSlider != null)
		{
			expSlider.Value = targetValue;
		}
	}

	public virtual void ValueTweenProgress()
	{
		float num = Mathf.Abs(targetValue - value);
		float num2 = num / (float)stepsCount;
		int num3 = (int)((targetValue <= value) ? ((float)value - num2) : ((float)value + num2));
		stepsCount--;
		if (stepsCount <= 0)
		{
			num3 = targetValue;
			stepsCount = 0;
		}
		SetValue(num3);
	}

	public virtual void Pulse()
	{
		iconScaleTweener.duration = 0.1f;
		iconScaleTweener.ResetToBeginning();
		iconScaleTweener.PlayForward();
		GUIManager.ToggleSpriteMode(new Image[1] { icon }, GUIManager.SpriteMode.Additive);
		iconColorTweener.from = Color.black;
		iconColorTweener.to = Color.white;
		iconColorTweener.duration = 0.1f;
		iconColorTweener.ResetToBeginning();
		iconColorTweener.PlayForward();
	}

	public virtual void ColorTweenerOnFinished()
	{
		GUIManager.ToggleSpriteMode(new Image[1] { icon }, GUIManager.SpriteMode.Normal);
		iconColorTweener.onFinished = null;
		icon.color = Color.white;
	}

	public void FinalPulse(float duration)
	{
		FinalPulseAnimation(duration);
	}

	public void FinalPulseAnimation(float duration)
	{
		iconScaleTweener.duration = duration;
		iconScaleTweener.ResetToBeginning();
		iconScaleTweener.PlayForward();
		iconColorTweener.duration = duration;
		iconColorTweener.onFinished = new List<EventDelegate>
		{
			new EventDelegate(delegate
			{
				ColorTweenerOnFinished();
			})
		};
		iconColorTweener.from = icon.color;
		iconColorTweener.to = Color.white;
		iconColorTweener.ResetToBeginning();
		iconColorTweener.PlayForward();
	}

	public virtual void FinalPulse()
	{
		FinalPulse(0.2f);
	}
}
