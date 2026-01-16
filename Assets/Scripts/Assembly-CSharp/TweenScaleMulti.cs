using System;
using UnityEngine;

public class TweenScaleMulti : UITweener
{
	public Vector3[] Stages;

	private Transform mTrans;

	public Transform cachedTransform
	{
		get
		{
			return mTrans ?? (mTrans = base.transform);
		}
	}

	public Vector3 value
	{
		get
		{
			return cachedTransform.localScale;
		}
		set
		{
			cachedTransform.localScale = value;
		}
	}

	protected override void OnUpdate(float factor, bool isFinished)
	{
		factor = Mathf.Clamp01(factor);
		int num = Mathf.FloorToInt(factor * (float)(Stages.Length - 1));
		int num2 = Math.Min(num + 1, Stages.Length - 1);
		factor = factor * (float)(Stages.Length - 1) % 1f;
		value = Vector3.Scale(Vector3.Lerp(Stages[num], Stages[num2], factor), cachedTransform.localScale.Sign());
	}

	public static TweenScaleMulti Begin(GameObject go, float duration, Vector3 baseScale, params Vector3[] scale)
	{
		if (scale.Length == 0)
		{
			return null;
		}
		TweenScaleMulti tweenScaleMulti = UITweener.Begin<TweenScaleMulti>(go, duration);
		tweenScaleMulti.Stages = new Vector3[scale.Length];
		tweenScaleMulti.Stages[0] = Vector3.Scale(scale[0], baseScale);
		for (int num = scale.Length - 1; num >= 1; num--)
		{
			tweenScaleMulti.Stages[num] = Vector3.Scale(scale[num], baseScale);
		}
		if (duration <= 0f)
		{
			tweenScaleMulti.Sample(1f, true);
			tweenScaleMulti.enabled = false;
		}
		return tweenScaleMulti;
	}
}
