using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.Quests;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionAchievementSelect : TutorialAction
{
	public new const string Name = "Misc/SelectAchievement";

	private Achievement achievement;

	private UIAchievementInterface wnd;

	private AchievementLine selectedLine;

	protected override void Begin()
	{
		wnd = GUIManager.Instance.GetWindow<UIAchievementInterface>();
		wnd.OnThisClosed += OnWindowClosed;
		GameCamera.Allow(this, GameCamera.Restrictions.None, null, new GameObject[1] { wnd.achievementsPool.gameObject });
		selectedLine = null;
		CheckForDone();
		Owner.OnStopEvent += OnOwnerEnd;
	}

	private void OnWindowClosed()
	{
		OnOwnerEnd(null);
	}

	private void OnOwnerEnd(ITutorialStageController _tutorialStageController)
	{
		Owner.OnStopEvent -= OnOwnerEnd;
		wnd.OnThisClosed -= OnWindowClosed;
		wnd.achievementsPool.OnItemShow -= CheckVisible;
		wnd.achievementsPool.OnItemHide -= CheckVisible;
		FloatingGUI.Hide(base.Root);
		GameCamera.Disallow(this);
		wnd = null;
	}

	protected override void End()
	{
		Player.Current.Achievements.OnAchievementReady -= CheckForDone;
	}

	public void CheckForDone()
	{
		Player.Current.Achievements.OnAchievementReady -= CheckForDone;
		achievement = Player.Current.Achievements.Achivements.Find((Achievement t) => t.done);
		if (achievement != null)
		{
			CheckVisible();
			Complete();
		}
		else
		{
			Player.Current.Achievements.OnAchievementReady += CheckForDone;
		}
	}

	private void CheckVisible()
	{
		AchievementLine achievementLine = ((!achievement.done) ? null : wnd.GetLine(achievement));
		if (achievementLine != null)
		{
			if (selectedLine == null)
			{
				Owner.UITargets.Add(achievementLine.takeRewardButton.gameObject);
				GameCamera.UpdateRestrictions();
				FloatingGUI.ArrowShow(base.Root, achievementLine.takeRewardButton.transform, Vector3.right * 0.5f, 90f);
				wnd.achievementsPool.OnItemShow -= CheckVisible;
				wnd.achievementsPool.OnItemHide += CheckVisible;
				selectedLine = achievementLine;
			}
		}
		else if (selectedLine != null)
		{
			Owner.UITargets.Remove(selectedLine.takeRewardButton.gameObject);
			GameCamera.UpdateRestrictions();
			FloatingGUI.Hide(base.Root);
			wnd.achievementsPool.OnItemHide -= CheckVisible;
			wnd.achievementsPool.OnItemShow += CheckVisible;
			selectedLine = null;
		}
	}

	private void CheckVisible(IPooledScrollPanelItem _pooledScrollPanelItem)
	{
		CheckVisible();
	}
}
