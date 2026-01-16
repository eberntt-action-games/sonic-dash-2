using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace Candlelight
{
	public static class PropertyAttributeX
	{
		public static PropertyAttribute CreateNew(Type propertyAttributeType, params object[] constructorArguments)
		{
			ConstructorInfo constructorInfo = null;
			Type[] array = constructorArguments.Select((object param) => (param != null) ? param.GetType() : typeof(object)).ToArray();
			ConstructorInfo[] constructors = propertyAttributeType.GetConstructors();
			foreach (ConstructorInfo constructorInfo2 in constructors)
			{
				ParameterInfo[] parameters = constructorInfo2.GetParameters();
				Type type = ((parameters.LastOrDefault() == null || parameters.Last().GetCustomAttributes(typeof(ParamArrayAttribute), false).Length <= 0) ? null : parameters.Last().ParameterType);
				constructorInfo = constructorInfo2;
				for (int num2 = 0; num2 < array.Length; num2++)
				{
					if (num2 >= parameters.Length && (type == null || !type.IsAssignableFrom(array[num2])))
					{
						constructorInfo = null;
					}
					else if (!parameters[num2].ParameterType.IsAssignableFrom(array[num2]) || (array[num2] == null && !parameters[num2].ParameterType.IsClass))
					{
						constructorInfo = null;
					}
				}
				if (constructorInfo != null && parameters.Length > array.Length)
				{
					List<object> list = new List<object>(constructorArguments);
					for (int num3 = array.Length; num3 < parameters.Length; num3++)
					{
						if (!parameters[num3].IsOptional && (type == null || num3 != parameters.Length - 1))
						{
							constructorInfo = null;
						}
						else if (parameters[num3].IsOptional)
						{
							list.Add(parameters[num3].DefaultValue);
						}
					}
					if (constructorInfo != null)
					{
						constructorArguments = list.ToArray();
					}
				}
				if (constructorInfo != null)
				{
					break;
				}
			}
			if (constructorInfo == null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				Type[] array2 = array;
				foreach (Type arg in array2)
				{
					stringBuilder.AppendFormat(", {0}", arg);
				}
				throw new ArgumentException("constructorArguments", string.Format("No constructor found for {0} matching method signature [{1}].", propertyAttributeType, (stringBuilder.Length <= 0) ? string.Empty : stringBuilder.ToString().Substring(2)));
			}
			return constructorInfo.Invoke(constructorArguments) as PropertyAttribute;
		}
	}
}
