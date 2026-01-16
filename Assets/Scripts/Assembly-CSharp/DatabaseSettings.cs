using System;
using UnityEngine;

[Serializable]
public class DatabaseSettings : ScriptableObject
{
	public string[] sheetTitles
	{
		get
		{
			return new string[1] { "Entities" };
		}
		set
		{
		}
	}
}
