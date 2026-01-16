using UnityEngine;
using UnityEngine.UI;

public class ExpSlider : MonoBehaviour
{
	public Image fillImage;

	private float fillAmount;

	public float value
	{
		get
		{
			return fillAmount;
		}
		set
		{
			fillAmount = ((value <= 0f) ? 0f : ((!(value > 1f)) ? value : 1f));
			fillImage.fillAmount = fillAmount;
		}
	}
}
