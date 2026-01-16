using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;

[Serializable]
public class ObjectiveMoney : Objective
{
	[Tooltip("Коэфициент для расчета необходимого количества денег. 1.0 означает ровно столько, сколько игрок получает дохода со всех своих зданий")]
	public float Koef = 1f;

	[NonSerialized]
	public int Progress;

	public int Required { get; private set; }

	public int ClickCount { get; private set; }

	public void Generate(ItemData _currencyType)
	{
		List<EntityProducer> entities = Player.Current.Entities.GetEntities<EntityProducer>();
		int num = 0;
		int num2 = 0;
		foreach (EntityProducer item in entities)
		{
			ItemCraftData recipe = item.jobs.Settings.GetRecipe(_currencyType);
			if (recipe != null)
			{
				num += (int)recipe.Item.Count;
				num2++;
			}
		}
		Progress = 0;
		Required = Mathf.CeilToInt((float)num * Koef * 0.01f) * 100;
		ClickCount = Mathf.CeilToInt((float)num2 * Koef);
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		jsonObject["p"] = Progress;
		jsonObject["m"] = Required;
		jsonObject["c"] = ClickCount;
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		Required = _data.Get("m", 0);
		Progress = _data.Get("p", 0);
		ClickCount = _data.Get("c", -1);
		if (ClickCount <= 0)
		{
			ClickCount = Mathf.CeilToInt((float)Player.Current.Entities.GetEntities<EntityProducer>().Count * Koef);
		}
	}
}
