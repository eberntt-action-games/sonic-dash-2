using UnityEngine;

public class PeopleIndicator : ResourceIndicator
{
	protected override void SetValue(int value)
	{
		label.text = value.ToString();
	}

	public override void Pulse()
	{
		label.color = GUIItem.GoodColor;
		base.Pulse();
	}

	public override void FinalPulse()
	{
		FinalPulse(0.3f);
	}

	public void StartTween(Color color)
	{
		label.color = color;
		FinalPulse(0.3f);
	}
}
