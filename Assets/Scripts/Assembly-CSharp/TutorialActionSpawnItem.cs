using Foranj.SDK.Items;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionSpawnItem : TutorialAction
{
	public new const string Name = "Misc/SpawnItem";

	public Item Item;

	[VectorPositioner]
	public Vector3 Position;

	protected override string Autoname()
	{
		return base.Autoname() + ((!(Item != null) || !(Item.Data != null)) ? string.Empty : (" " + Item.Data.name + " x " + Item.Count));
	}

	protected override void Begin()
	{
		ItemObject.Create(Item, Position);
		Complete();
	}
}
