using Foranj.SDK.GUI;
using Foranj.SDK.Tutorial;

public class TutorialActionBlockCollect : TutorialAction
{
	public new const string Name = "Entities/BlockColelct";

	public bool IsBlocked;

	protected override void Begin()
	{
		UIFeedAnimalInterface element = GUIElement<WindowBase>.GetElement<UIFeedAnimalInterface>();
		element.SpeedUpAllBeforeCollect = IsBlocked;
		Complete();
	}
}
