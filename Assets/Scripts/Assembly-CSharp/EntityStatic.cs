using Foranj.SDK.Entities;
using UnityEngine;

public class EntityStatic : EntityBase
{
	protected ComponentMapObjectData Map;

	protected override void Init()
	{
		base.Init();
		Map = GetData<ComponentMapObjectData>();
		if (Map != null)
		{
			Map.IsDraggable = false;
		}
	}

	public override JsonObject Serialize()
	{
		Vector3? defaultPosition = EntitiesController.GetDefaultPosition(base.ID);
		if (defaultPosition.HasValue && (defaultPosition.Value - base.ViewObjectPosition).sqrMagnitude < 0.05f)
		{
			return null;
		}
		return base.Serialize();
	}
}
