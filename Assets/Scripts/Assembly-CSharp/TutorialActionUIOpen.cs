using Foranj.SDK.GUI;
using Foranj.SDK.Tutorial;

public class TutorialActionUIOpen : TutorialAction
{
	public new const string Name = "Windows/OpenWindow";

	[TypeSerialisedFilter(typeof(WindowBase), false)]
	public TypeSerialized Target;

	public bool OpenForTarget;

	protected override void Begin()
	{
		if (Target != null)
		{
			WindowBase window = GUIManager.Instance.GetWindow(Target);
			if (OpenForTarget)
			{
				window.Open(Owner.Targets.First());
			}
			else
			{
				window.Open();
			}
		}
		Complete();
	}
}
