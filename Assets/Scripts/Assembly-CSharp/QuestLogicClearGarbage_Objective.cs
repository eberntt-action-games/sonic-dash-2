using System;
using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;

[Serializable]
public class QuestLogicClearGarbage_Objective : Objective
{
	[Tooltip("Коэффициент, показывающий процент мусора, который необходимо удалить")]
	[Range(0f, 1f)]
	public float Koef;

	[Tooltip("Мимимальное количество мусора, которое требуется расчистить для квеста. Если мусора с учётом коэфициента меньше данного числа - квест пропускается")]
	public int MinAmount = 3;

	[Tooltip("Максимальное количество мусора, которое требуется расчистить для квеста. Если мусора больше данного числа - значение ограничивается до указанного.")]
	public int MaxAmount = 100;

	[Tooltip("Использовать ли коэффициент")]
	public bool UseKoef = true;

	[NonSerialized]
	public int GarbageCount;

	[NonSerialized]
	public int Progress;

	[Tooltip("Типы мусора (если 0 - засчитывается уборка любого)")]
	public EntityData[] Entities;

	public override void OnGenerate()
	{
		int num = 0;
		foreach (EntityBase entity in Player.Current.Entities.GetEntities())
		{
			if (entity is EntityGarbage && entity.GetData<ComponentMapObjectData>().IsClickable)
			{
				num++;
			}
		}
		GarbageCount = ((!UseKoef) ? MaxAmount : Mathf.Min(MaxAmount, Mathf.RoundToInt(Koef * (float)num)));
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		jsonObject["p"] = Progress;
		jsonObject["t"] = GarbageCount;
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		Progress = _data.Get("p", 0);
		GarbageCount = _data.Get("t", 1);
	}
}
