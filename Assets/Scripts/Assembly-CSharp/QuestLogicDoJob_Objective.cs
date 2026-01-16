using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;

[Serializable]
public class QuestLogicDoJob_Objective : Objective
{
	[Tooltip("Коэффициент, показывающий процент от текущего количества зданий нужного типа с которыми требуется провести действия.Т.е. 1.0 - Это значит, что действие нужно произвести 1.0 * Количество зданий раз.")]
	public float Koef;

	[Tooltip("Минимальное количесто дполнительно требуемых кликов.")]
	public int MinAdd = 1;

	[Tooltip("Максимальное количесто дполнительно требуемых кликов.")]
	public int MaxAdd = 3;

	[NonSerialized]
	public int Count;

	[NonSerialized]
	public int Progress;

	[NonSerialized]
	public EntityData EntityType;

	public void Generate(EntityCategory _category)
	{
		List<EntityBase> entities = Player.Current.Entities.GetEntities(_category);
		Count = Mathf.Max(1, Mathf.CeilToInt((float)entities.Count * Koef) + UnityEngine.Random.Range(MinAdd, MaxAdd + 1));
	}

	public void Generate(EntityData _type)
	{
		if (!(_type == null))
		{
			EntityType = _type;
			if (Koef > 0f)
			{
				List<EntityBase> entities = Player.Current.Entities.GetEntities(_type);
				Count = Mathf.Max(1, Mathf.CeilToInt((float)entities.Count * Koef) + UnityEngine.Random.Range(MinAdd, MaxAdd + 1));
			}
			else
			{
				Count = Mathf.Max(1, UnityEngine.Random.Range(MinAdd, MaxAdd + 1));
			}
		}
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		jsonObject["c"] = Count;
		jsonObject["p"] = Progress;
		if (EntityType != null)
		{
			jsonObject["e"] = EntityType.id;
		}
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		_data.Get("c", ref Count);
		_data.Get("p", ref Progress);
		EntityType = EntityDatabase.instance[_data.Get("e", -1)];
	}
}
