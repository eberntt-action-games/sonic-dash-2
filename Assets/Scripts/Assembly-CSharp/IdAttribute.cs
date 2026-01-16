using System;
using UnityEngine;

public class IdAttribute : PropertyAttribute
{
	public readonly Type type;

	public IdAttribute(Type type)
	{
		this.type = type;
	}
}
