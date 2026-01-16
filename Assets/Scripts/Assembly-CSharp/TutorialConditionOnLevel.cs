using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Tutorial;

public class TutorialConditionOnLevel : TutorialCondition
{
	public new const string Name = "Conditions/OnLevel";

	public int Level = 1;

	public bool WaitForAnimation = true;

	public bool WaitForWindow;

	protected override void Begin()
	{
		OnLvlUp(Player.Current);
		if (!base.IsComplete)
		{
			if (WaitForWindow)
			{
				GUIElement<WindowBase>.OnClosed += WindowBase_OnClosed;
			}
			else if (WaitForAnimation)
			{
				UIItemCountSlider.OnAnimationEnd += AnimWait;
			}
			else
			{
				Player.OnLevelUp += OnLvlUp;
			}
		}
	}

	private void WindowBase_OnClosed(WindowBase window)
	{
		if (window is UILevelUpInterface)
		{
			Complete();
		}
	}

	protected override void End()
	{
		if (WaitForAnimation)
		{
			UIItemCountSlider.OnAnimationEnd -= AnimWait;
		}
		else
		{
			Player.OnLevelUp -= OnLvlUp;
		}
	}

	private void OnLvlUp(Player _player)
	{
		if (_player.IsCurrent() && _player.level >= Level && (!WaitForWindow || UIMainInterface.MainInterface.LvlUpWindowCompleted))
		{
			Complete();
		}
	}

	private void AnimWait(Item _item)
	{
		if (_item.id == ItemDatabase.instance.expId && Player.Current.level >= Level)
		{
			Complete();
		}
	}
}
