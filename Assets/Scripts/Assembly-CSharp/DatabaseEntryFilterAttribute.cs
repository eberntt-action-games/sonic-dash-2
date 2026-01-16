using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field)]
public class DatabaseEntryFilterAttribute : PropertyAttribute
{
	public string Category;

	public DatabaseEntryFilterAttribute()
	{
		Category = null;
	}

	public DatabaseEntryFilterAttribute(string _categoryName)
	{
		Category = _categoryName;
	}
}
