using Foranj.SDK.GUI;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class QuestActionQuestWindow : TutorialAction
{
	public new const string Name = "Windows/ShowQuestWindow";

	public bool WaitForClose = true;

	private QuestsInterface UI;

	protected override void Begin()
	{
		QuestActions questActions = base.Root as QuestActions;
		if (questActions == null)
		{
			Debug.LogWarning("Cannot open quest window from normal tutorial.");
			Complete();
			return;
		}
		UI = GUIManager.Instance.GetWindow<QuestsInterface>();
		GameCamera.Allow(this, GameCamera.Restrictions.UI);
		if (WaitForClose)
		{
			UI.OnThisClosed += OnUIClose;
		}
		QuestsInterface.Show(questActions.Orders, false);
		if (!WaitForClose)
		{
			Complete();
		}
	}

	protected override void End()
	{
		GameCamera.Disallow(this);
		if (UI != null)
		{
			UI.OnThisClosed -= OnUIClose;
		}
	}

	private void OnUIClose()
	{
		Complete();
	}
}
