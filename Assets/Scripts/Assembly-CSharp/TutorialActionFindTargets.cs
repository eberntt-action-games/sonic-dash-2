using System.Collections.Generic;
using Foranj.SDK.Tutorial;

public class TutorialActionFindTargets : TutorialAction
{
	public new const string Name = "Targets/FindForItem";

	public ItemData Item;

	public Extensions.ProducerType Types = Extensions.ProducerType.Everything;

	protected override void Begin()
	{
		List<Extensions.Producer> producers = Item.GetProducers(Types);
		foreach (Extensions.Producer item in producers)
		{
			EntityView component = item.Object.GetComponent<EntityView>();
			if (component == null)
			{
				Owner.UITargets.Add(item.Object);
			}
			else
			{
				Owner.Targets.Add(component.Entity);
			}
		}
		GameCamera.UpdateRestrictions();
		Complete();
	}
}
