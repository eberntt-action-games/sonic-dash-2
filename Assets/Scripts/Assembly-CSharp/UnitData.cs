using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class UnitData : DatabaseEntry
{
	public List<UnitLevelData> levels = new List<UnitLevelData>();

	public Transform appearance;

	public override List<ScriptableObject> ComponentList()
	{
		return null;
	}

	public override string GetCategoryKey()
	{
		return "none";
	}

	public override byte GetCategoryID()
	{
		return 0;
	}

	public override void SetCategory(byte _categoryID)
	{
	}
}
