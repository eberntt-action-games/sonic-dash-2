using System;
using UnityEngine;

namespace Candlelight
{
	public class PropertyBackingFieldAttribute : PropertyAttribute
	{
		public PropertyAttribute OverrideAttribute { get; private set; }

		public string PropertyName { get; set; }

		public PropertyBackingFieldAttribute()
		{
		}

		public PropertyBackingFieldAttribute(string propertyName)
		{
			PropertyName = propertyName;
		}

		public PropertyBackingFieldAttribute(Type propertyAttributeType, params object[] constructorArguments)
		{
		}

		public PropertyBackingFieldAttribute(string propertyName, Type propertyAttributeType, params object[] constructorArguments)
			: this(propertyAttributeType, constructorArguments)
		{
			PropertyName = propertyName;
		}
	}
}
