using Foranj.SDK;
using Foranj.SDK.Tutorial;

public class TutorialActionFocusSleds : TutorialAction
{
	public new const string Name = "NY/FocusSleds";

	protected override void Begin()
	{
		EntitySleds entity = Player.Active.Entities.GetEntity<EntitySleds>();
		if (entity != null)
		{
			if (entity.ViewObject == null)
			{
				entity.ViewObjectCreate();
			}
			Owner.UITargets.Add(entity.Vehicle.gameObject);
			GameCamera.UpdateRestrictions();
			GameCamera.instance.Follow(entity.Vehicle.transform);
		}
		Complete();
	}
}
