using System;
using UnityEngine;

public class TweenScaleDisney : UITweener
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

	public static void Begin(GameObject go, float duration, Vector3 baseScale, params Vector3[] scale)
	{
		if (scale.Length != 0)
		{
			TweenScaleDisney tweenScaleDisney = UITweener.Begin<TweenScaleDisney>(go, duration);
			tweenScaleDisney.Stages = new Vector3[scale.Length];
			tweenScaleDisney.Stages[0] = Vector3.Scale(scale[0], baseScale);
			for (int num = scale.Length - 1; num >= 1; num--)
			{
				tweenScaleDisney.Stages[num] = Vector3.Scale(scale[num], baseScale);
			}
			tweenScaleDisney.style = Style.Loop;
			if (duration <= 0f)
			{
				tweenScaleDisney.Sample(1f, true);
				tweenScaleDisney.enabled = false;
			}
		}
	}

	public static void Stop(GameObject go)
	{
		TweenScaleDisney component = go.GetComponent<TweenScaleDisney>();
		if (component != null)
		{
			component.style = Style.Once;
		}
	}
}
