using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialConditionEntityGot : TutorialCondition
{
	public new const string Name = "Conditions/EntityGot";

	public EntityData Entity;

	[Tooltip("Необходимое минимальное количество сущностей данного вида для продолжения. Строящиеся не включены в расчёт")]
	public int Count = 1;

	[Tooltip("Включать ли ещё не достроенные здания в расчёт?")]
	public bool IncludeNotComplete;

	protected override void Begin()
	{
		List<EntityBase> entities = Player.Current.Entities.GetEntities(Entity);
		int num = 0;
		for (int num2 = entities.Count - 1; num2 >= 0; num2--)
		{
			if (IncludeNotComplete || !(entities[num2] is EntityBuilder))
			{
				num++;
			}
		}
		if (num >= Count)
		{
			Complete();
		}
		else
		{
			EntityBuilder.OnGlobalBuilt += OnBuilt;
		}
	}

	protected override void End()
	{
		EntityBuilder.OnGlobalBuilt -= OnBuilt;
	}

	private void OnBuilt(EntityBase _entityBase, bool _isBuilt)
	{
		if (_isBuilt && _entityBase.EntityData == Entity)
		{
			Complete();
		}
	}
}
