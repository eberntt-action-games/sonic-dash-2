using System;
using Foranj.SDK;
using UnityEngine;

[Serializable]
public abstract class Objective : ISerializable<JsonObject>
{
	[Tooltip("Уровень  игрока, начиная с которого ему начнет выдаваться данная цель вместо более низкоуровневой.")]
	public int Level = 1;

	public virtual void OnGenerate()
	{
	}

	public virtual JsonObject Serialize()
	{
		JsonObject jsonObject = new JsonObject();
		jsonObject["l"] = Level;
		return jsonObject;
	}

	public virtual void Deserialize(JsonObject _data)
	{
		Level = _data.Get("l", 0);
	}
}
