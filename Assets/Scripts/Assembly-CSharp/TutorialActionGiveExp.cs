using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionGiveExp : TutorialAction
{
	public enum Type
	{
		ExactValue = 0,
		ToLevel = 1,
		ToNextLevel = 2,
		ToPercentage = 3,
		ToExactValue = 4
	}

	public new const string Name = "Player/GiveEXP";

	public Type GiveType = Type.ToNextLevel;

	public int Level = -1;

	public int GiveExp;

	public bool WaitForAnim = true;

	protected override void Begin()
	{
		int num = 0;
		switch (GiveType)
		{
		case Type.ToLevel:
			num = Player.Current.ExpNeedToLevel(Level);
			break;
		case Type.ToNextLevel:
			num = Player.Current.ExpNeedToLevel();
			break;
		case Type.ToPercentage:
			num = Mathf.RoundToInt((float)(Player.Current.ExpNeedToLevel() + (int)Player.Current.Items.Experience.Count) * ((float)GiveExp / 100f)) - (int)Player.Current.Items.Experience.Count;
			break;
		case Type.ToExactValue:
			num = GiveExp - (int)Player.Current.Items.Experience.Count;
			break;
		default:
			num += GiveExp;
			break;
		}
		if (num > 0)
		{
			Player.Current.Items.AddItem(ItemDatabase.instance.expId, num, null, StatisticTag.TUTORIAL, ProcessMethod.NoCheck);
			if (WaitForAnim)
			{
				UIItemCountSlider.OnAnimationEnd += WaitForEnd;
			}
			else
			{
				Complete();
			}
		}
		else
		{
			Complete();
		}
	}

	private void WaitForEnd(Item _i)
	{
		if (_i.id == ItemDatabase.instance.expId)
		{
			Complete();
		}
	}

	protected override void End()
	{
		if (WaitForAnim)
		{
			UIItemCountSlider.OnAnimationEnd -= WaitForEnd;
		}
	}
}
