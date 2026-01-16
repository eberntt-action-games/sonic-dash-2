using System.Collections;
using UnityEngine;

public class UIOrderRewardProgress : MonoBehaviour
{
	public RectTransform ProgressSlider;

	private float _currentValue;

	private float fullWidth;

	private float fullHeight;

	private void Awake()
	{
		fullWidth = ProgressSlider.rect.width;
		fullHeight = ProgressSlider.rect.height;
	}

	public void SetProgress(float _percentage)
	{
		_percentage = Mathf.Clamp01(_percentage);
		_currentValue = _percentage;
		ProgressSlider.sizeDelta = new Vector2(_percentage * fullWidth, fullHeight);
	}

	public Coroutine FillAnimated(float _from, float _to)
	{
		return StartCoroutine(RFillAnimated(_from, _to));
	}

	public Coroutine FillAnimated(float _to)
	{
		return FillAnimated(_currentValue, _to);
	}

	private IEnumerator RFillAnimated(float _from, float _to)
	{
		for (float time = 0f; time < 1f; time += Time.deltaTime)
		{
			SetProgress(Easing.easeOutCubic(_from, _to, time));
			yield return null;
		}
		SetProgress(_to);
	}
}
