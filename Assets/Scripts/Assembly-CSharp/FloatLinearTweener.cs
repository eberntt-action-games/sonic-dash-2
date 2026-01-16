using UnityEngine;

public class FloatLinearTweener : Tweener
{
	public new delegate void EventHandler(float value);

	public float value;

	public float from;

	public float to;

	public float speed;

	public float forwardSpeed;

	public float reverseSpeed;

	public EventHandler onApplyValue;

	public void Set(float value = 0f, float from = 0f, float to = 1f, float forwardSpeed = 1f, float reverseSpeed = 1f, EventHandler onApplyValue = null, Tweener.EventHandler onFinished = null)
	{
		this.value = value;
		this.from = from;
		this.to = to;
		this.forwardSpeed = forwardSpeed;
		this.reverseSpeed = reverseSpeed;
		this.onApplyValue = onApplyValue;
		base.onFinished = onFinished;
	}

	public override void ResetToBeginning()
	{
		base.ResetToBeginning();
		value = from;
		ApplyValue();
	}

	public override void SetToFinished()
	{
		base.SetToFinished();
		value = to;
		ApplyValue();
	}

	public override void PlayForward()
	{
		speed = forwardSpeed;
		base.PlayForward();
	}

	public override void PlayReverse()
	{
		speed = reverseSpeed;
		base.PlayReverse();
	}

	protected override bool TweenForward()
	{
		return Tween(to);
	}

	protected override bool TweenReverse()
	{
		return Tween(from);
	}

	private bool Tween(float target)
	{
		if (value < target)
		{
			value += Time.deltaTime * speed;
			if (value > target)
			{
				value = target;
			}
		}
		else if (value > target)
		{
			value -= Time.deltaTime * speed;
			if (value < target)
			{
				value = target;
			}
		}
		ApplyValue();
		return target == value;
	}

	public override void ApplyValue()
	{
		if (onApplyValue != null)
		{
			onApplyValue(value);
		}
	}
}
