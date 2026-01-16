using System.Collections;
using UnityEngine;

namespace Foranj.SDK.GUI
{
	public class ProgressSlider : MonoBehaviour
	{
		public RectTransform fillRect;

		public float maxWidth = 100f;

		private float width;

		public float value
		{
			get
			{
				return width;
			}
			set
			{
				width = ((value <= 0f) ? 0f : ((!(value > 1f)) ? value : 1f));
				fillRect.localScale = new Vector3(width, fillRect.transform.localScale.y, fillRect.transform.localScale.z);
			}
		}

		public IEnumerator CalcCorotuineProgress(float current, float capacity)
		{
			float max = Mathf.Clamp(0f, current / capacity, 1f);
			float step = 1f / (10f * capacity);
			if (value > max)
			{
				while (value >= max)
				{
					value -= step;
					yield return new WaitForSeconds(0.01f);
				}
				yield return null;
			}
			else
			{
				while (value < max)
				{
					value += step;
					yield return new WaitForSeconds(0.01f);
				}
				yield return null;
			}
		}
	}
}
