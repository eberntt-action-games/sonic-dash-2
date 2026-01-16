using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionPackEntity : TutorialAction
{
	public new const string Name = "Entities/Pack";

	protected override void Begin()
	{
		foreach (EntityBase target in Owner.Targets)
		{
			PackEntity(target);
		}
		Complete();
	}

	private void PackEntity(EntityBase _entity)
	{
		Vector3 viewObjectWorldPosition = _entity.ViewObjectWorldPosition;
		JsonObject jSONData = _entity.Serialize();
		_entity.Destroy();
		EntityBuilder entityBuilder = EntityBuilder.CreateStatic(_entity.EntityData, viewObjectWorldPosition, false);
		entityBuilder.BuildTimerComplete();
		entityBuilder.JSONData = jSONData;
	}
}
