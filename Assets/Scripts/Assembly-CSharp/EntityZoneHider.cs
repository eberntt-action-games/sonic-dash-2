using Foranj.SDK.Entities;

[HideEntities]
public class EntityZoneHider : EntityBase
{
	private Area Owner;

	protected override void Init()
	{
		GetData<ComponentMapObjectData>().IsClickableSet(this, false, 5);
		if (ComponentMapObject.GetBounds(this).HasValue)
		{
		}
	}

	private void Suicide(bool _b)
	{
		if (_b)
		{
			Owner.OnUnlocked -= Suicide;
			Destroy();
		}
	}
}
