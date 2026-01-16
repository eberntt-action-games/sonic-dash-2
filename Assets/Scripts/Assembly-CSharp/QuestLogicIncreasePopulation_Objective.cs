using System;
using Foranj.SDK;
using UnityEngine;

[Serializable]
public class QuestLogicIncreasePopulation_Objective : Objective
{
	[Tooltip("Процент от текущего значения населения и его максимумом. 1.0 - значит довести население до текущего максимума")]
	[Range(0f, 1f)]
	public float Koef = 0.2f;

	[NonSerialized]
	public int TargetPopulation = 50;

	[NonSerialized]
	public int StartPopulation;

	public override void OnGenerate()
	{
		StartPopulation = Player.Current.Population.Value;
		TargetPopulation = StartPopulation + Mathf.CeilToInt((float)(Player.Current.Population.Limit - StartPopulation) * Koef);
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		jsonObject["t"] = TargetPopulation;
		jsonObject["s"] = StartPopulation;
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		StartPopulation = _data.Get("s", StartPopulation);
		TargetPopulation = _data.Get("t", TargetPopulation);
	}
}
