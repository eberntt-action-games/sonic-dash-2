using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class StorageProgressBar : MonoBehaviour
{
	[SerializeField]
	private Text count;

	[SerializeField]
	private Transform arrow;

	public float min;

	public float max;

	private float mProgress;

	private float progressWidth;

	public float progress
	{
		get
		{
			return mProgress;
		}
		set
		{
			if (progressWidth == 0f)
			{
				Awake();
			}
			mProgress = ((value > 1f) ? 1f : ((!(value < 0f)) ? value : 0f));
			if (arrow != null)
			{
				arrow.localPosition = new Vector3(mProgress * progressWidth + min, arrow.localPosition.y);
			}
		}
	}

	private void Awake()
	{
		progressWidth = max - min;
	}

	public void calcProgress(int current, int capacity)
	{
		progress = Mathf.Clamp(0f, (float)current / (float)capacity, 1f);
		if (count != null)
		{
			count.text = current + "/" + capacity;
		}
	}

	public IEnumerator CalcCorotuineProgress(int current, int capacity)
	{
		if (count != null)
		{
			count.text = current + "/" + capacity;
		}
		float max = Mathf.Clamp(0f, (float)current / (float)capacity, 1f);
		float step = 1f / (float)(10 * capacity);
		if (progress > max)
		{
			while (progress >= max)
			{
				progress -= step;
				yield return new WaitForSeconds(0.01f);
			}
			yield return null;
		}
		else
		{
			while (progress < max)
			{
				progress += step;
				yield return new WaitForSeconds(0.01f);
			}
			yield return null;
		}
	}
}
