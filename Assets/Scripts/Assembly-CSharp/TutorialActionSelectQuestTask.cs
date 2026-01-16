using Foranj.SDK.GUI;
using Foranj.SDK.Tutorial;

public class TutorialActionSelectQuestTask : TutorialAction
{
	public new const string Name = "NY/SelectQuestTask";

	[TypeSerialisedFilter(typeof(QuestLogic), false)]
	public TypeSerialized TaskType;

	public bool TargetShowButton;

	protected override void Begin()
	{
		QuestsInterface window = GUIManager.Instance.GetWindow<QuestsInterface>();
		foreach (QuestLine item in window.questItem)
		{
			if (TaskType.Type.IsInstanceOfType(item.Objective.Owner))
			{
				SetTarget(item);
			}
		}
		GameCamera.UpdateRestrictions();
		Complete();
	}

	private void SetTarget(QuestLine _line)
	{
		Owner.UITargets.Add(TargetShowButton ? _line.infoButton.gameObject : _line.gameObject);
	}
}
