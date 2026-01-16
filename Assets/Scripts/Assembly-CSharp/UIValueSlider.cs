using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIValueSlider : MonoBehaviour
{
	[SerializeField]
	protected Text countText;

	[SerializeField]
	protected MainSlider slider;

	[SerializeField]
	private float timeout;

	[SerializeField]
	private float durationAddMultiplier;

	[SerializeField]
	protected float minWidth;

	private const float UPDATE_DELTA_TIME = 0.015f;

	protected int newval;

	protected int cCount;

	protected int maxValue;

	public bool showAsPercentage;

	public string Tag { get; set; }

	public virtual int Value
	{
		get
		{
			return cCount;
		}
		set
		{
			newval = value;
			StopAllCoroutines();
			this.StartCoroutineSafe(UpdateAnimation());
		}
	}

	protected virtual void AnimationFinish()
	{
		StopAllCoroutines();
	}

	public void SetWithoutAnimation(int newCount, int maxValue)
	{
		this.maxValue = maxValue;
		cCount = newCount;
		SetValue(newCount);
	}

	private float AnimationDurationByCount(int countToUpdate)
	{
		if (countToUpdate < 1000)
		{
			return 0.15f;
		}
		if (countToUpdate < 10000)
		{
			return 0.25f;
		}
		return 0.5f;
	}

	private IEnumerator UpdateAnimation()
	{
		float progress = 0f;
		float startValue = cCount;
		float endValue = newval;
		float duration = AnimationDurationByCount(Mathf.Abs(cCount - newval)) * (1f + durationAddMultiplier);
		yield return new WaitForEndOfFrame();
		if (timeout > 0f)
		{
			yield return new WaitForSeconds(timeout);
		}
		while (progress <= 1f)
		{
			progress += 0.015f / duration;
			cCount = (int)Mathf.Lerp(startValue, endValue, progress);
			cCount = ((cCount >= 0) ? cCount : 0);
			SetValue(cCount);
			yield return new WaitForSeconds(0.015f);
		}
		AnimationFinish();
	}

	protected virtual void SetValue(int _value)
	{
		if (maxValue > 0)
		{
			float num = Mathf.Clamp01((float)_value / (float)maxValue);
			slider.value = Mathf.Max(minWidth, num);
			if (showAsPercentage)
			{
				countText.text = (num * 100f).ToString("##0") + "%";
			}
			else
			{
				countText.text = _value + "/" + maxValue;
			}
		}
		else
		{
			slider.value = 1f;
			countText.text = _value.ToString();
		}
	}
}
