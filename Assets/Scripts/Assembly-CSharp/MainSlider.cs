using System.Collections;
using UnityEngine;

public class MainSlider : MonoBehaviour
{
	public RectTransform Image;

	private bool isInitialized;

	private float width;

	private float height;

	private float fillAmount;

	private bool isStretchedX;

	private bool isStretchedY;

	private Coroutine routine;

	public float value
	{
		set
		{
			fillAmount = Mathf.Clamp01(value);
			if (isInitialized)
			{
				Image.sizeDelta = new Vector2((!isStretchedX) ? (width * fillAmount) : (width * (fillAmount - 1f)), (!isStretchedY) ? height : 0f);
			}
		}
	}

	private IEnumerator Init()
	{
		yield return null;
		yield return null;
		width = Image.rect.width;
		height = Image.rect.height;
		isStretchedX = Image.anchorMin.x != Image.anchorMax.x;
		isStretchedY = Image.anchorMin.y != Image.anchorMax.y;
		isInitialized = true;
		value = fillAmount;
	}

	private void OnEnable()
	{
		if (!isInitialized)
		{
			StartCoroutine(Init());
		}
	}

	public void SetAnimated(float _value, float _time, Easing.EaseFunction _easeFunction = null)
	{
		if (routine != null)
		{
			StopCoroutine(routine);
		}
		routine = this.StartCoroutineSafe(AnimEnum(_value, _time, _easeFunction ?? new Easing.EaseFunction(Easing.linear)));
		if (routine == null)
		{
			value = _value;
		}
	}

	private IEnumerator AnimEnum(float _value, float _time, Easing.EaseFunction _easeFunction)
	{
		float t = 0f;
		float step = 1f / _time;
		float startValue = fillAmount;
		while (t < 1f)
		{
			value = _easeFunction(startValue, _value, t);
			t += Time.deltaTime * step;
			yield return null;
		}
		value = _value;
		routine = null;
	}
}
