using System;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using JetBrains.Annotations;
using UnityEngine;

[Serializable]
public class QuestLogicGetDrop_Objective : Objective
{
	[Tooltip("Множитель, из которого высчитывается количество необходимого для сбора дропа.Koef = 23 при шансе дропа 10% будет означать, что игроку нужно собрать 2.3 -> 3 предмета.")]
	public float Koef = 30f;

	private Item target;

	[NotNull]
	public Item Target
	{
		get
		{
			if (target == null)
			{
				target = new Item(ItemDatabase.instance.basicCurrencyId, 1);
			}
			return target;
		}
		set
		{
			target = value;
		}
	}

	public void Generate(ItemData _item)
	{
		if (_item == null)
		{
			return;
		}
		float num = 0f;
		int basicCurrencyId = ItemDatabase.instance.basicCurrencyId;
		ToolsDropper.ItemKeys dropperInfo = ToolsDropper.GetDropperInfo(_item.id);
		ToolsDropper.KeyInfo[] info = dropperInfo.Info;
		foreach (ToolsDropper.KeyInfo keyInfo in info)
		{
			if (keyInfo.Entity.Price().id != basicCurrencyId)
			{
				continue;
			}
			int num2 = 0;
			foreach (EntityBase entity in Player.Current.Entities.GetEntities())
			{
				if (entity.EntityData == keyInfo.Entity)
				{
					num2++;
				}
			}
			num = 1f - (1f - num) * (float)Math.Pow(1f - keyInfo.Chance, num2);
		}
		Target = new Item(_item, Mathf.CeilToInt(num * Koef));
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		jsonObject["i"] = Target.Serialize();
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		Target = new Item(_data.Get<JsonObject>("i"));
	}
}
