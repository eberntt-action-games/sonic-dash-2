using Foranj.SDK.Tutorial;

public class TutorialActionTargetUIGarbageInterface : TutorialAction
{
	public new const string Name = "CB/TargetUIFeedBase";

	public bool DragItem;

	protected override void Begin()
	{
		UIFeedBase currentFeedWindow = UIFeedBase.CurrentFeedWindow;
		if (currentFeedWindow == null)
		{
			Complete();
			return;
		}
		if (DragItem)
		{
			Owner.UITargets.Add(currentFeedWindow.getRecieptItems.getElement(0).gameObject);
		}
		GameCamera.UpdateRestrictions();
		Complete();
	}
}
