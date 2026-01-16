using Foranj.SDK.Tutorial;

public class TutorialActionShowQuestITem : TutorialAction
{
	public new const string Name = "CB/ShowQuestItem";

	protected override void Begin()
	{
		UIActiveQuest instance = UIActiveQuest.instance;
		if (instance == null)
		{
			Complete();
		}
		else if (instance.QuestGuiList.entries.Count >= 1)
		{
			((UiActiveQuestButton)instance.QuestGuiList.getElement(0)).Init((base.Root as QuestActions).Orders, false);
			Owner.UITargets.Add(instance.QuestGuiList.entries[0].gameObject);
			GameCamera.UpdateRestrictions();
			Complete();
		}
	}
}
