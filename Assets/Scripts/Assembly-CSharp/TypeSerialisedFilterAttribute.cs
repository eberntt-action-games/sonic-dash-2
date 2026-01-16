using System;
using UnityEngine;

public class TypeSerialisedFilterAttribute : PropertyAttribute
{
	public readonly Type FilterType;

	public readonly bool IncludeBase;

	public TypeSerialisedFilterAttribute(Type _baseType, bool _includeBase = false)
	{
		FilterType = _baseType;
		IncludeBase = _includeBase;
	}
}
