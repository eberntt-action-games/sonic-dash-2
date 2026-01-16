using Foranj.SDK.GUI;
using Foranj.SDK.Tutorial;

public class TutorialActionTargetUIOrders : TutorialAction
{
	public new const string Name = "CB/TargetUIOrders";

	public bool SendButton;

	protected override void Begin()
	{
		UIOrdersInterface window = GUIManager.Instance.GetWindow<UIOrdersInterface>();
		if (window == null)
		{
			Complete();
			return;
		}
		if (SendButton)
		{
			Owner.UITargets.Add(window.detailPanel.sendButton.gameObject);
		}
		GameCamera.UpdateRestrictions();
		Complete();
	}
}
