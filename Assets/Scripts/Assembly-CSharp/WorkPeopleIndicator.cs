using Foranj.SDK;
using UnityEngine;

public class WorkPeopleIndicator : ResourceIndicator
{
	protected override void SetValue(int value)
	{
		label.text = value + "/" + Player.Current.Population.Value;
	}

	public override void Pulse()
	{
		label.color = GUIItem.BadColor;
		base.Pulse();
	}

	public override void ColorTweenerOnFinished()
	{
		label.color = Color.white;
		base.ColorTweenerOnFinished();
	}

	public override void FinalPulse()
	{
		label.color = GUIItem.BadColor;
		FinalPulse(0.3f);
	}
}
