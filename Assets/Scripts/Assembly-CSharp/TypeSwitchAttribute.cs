using System;
using UnityEngine;

public class TypeSwitchAttribute : PropertyAttribute
{
	public Type[] types;

	public TypeSwitchAttribute(Type[] types)
	{
		this.types = types;
	}
}
