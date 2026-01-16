using UnityEngine;
using UnityEngine.UI;

public class ProgressBubble : Bubble
{
	[SerializeField]
	private Image progress;

	public float curPorgress
	{
		get
		{
			return progress.fillAmount;
		}
		set
		{
			progress.fillAmount = value;
		}
	}

	public void Set(float progress, Sprite icon)
	{
		this.progress.fillAmount = progress;
	}
}
