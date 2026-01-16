using Foranj.SDK.Tools;
using UnityEngine;

public class UITimeSlider : UIValueSlider
{
	protected override void SetValue(int _value)
	{
		float b = Mathf.Clamp01((float)(maxValue - _value) / (float)maxValue);
		slider.value = Mathf.Max(minWidth, b);
		countText.text = ((base.Tag == null) ? Clocks.SecToTime(_value) : Language.Get(base.Tag, Clocks.SecToTime(_value)));
	}
}
