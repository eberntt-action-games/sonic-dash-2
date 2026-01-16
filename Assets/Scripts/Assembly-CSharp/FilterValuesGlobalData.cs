using System;
using System.Collections.Generic;
using UnityEngine;

public class FilterValuesGlobalData : FilterGlobalData
{
	public enum ValueType
	{
		Int = 0,
		String = 1,
		Item = 2,
		Entity = 3,
		Bool = 4,
		Float = 5,
		Object = 6,
		Task = 7
	}

	[Serializable]
	public class ValueSetting
	{
		public string Name;

		[SerializeField]
		private ValueType type;

		public ValueType Type
		{
			get
			{
				return type;
			}
			set
			{
				type = value;
			}
		}

		public object Default
		{
			get
			{
				switch (Type)
				{
				case ValueType.Int:
					return 0;
				case ValueType.String:
					return null;
				case ValueType.Bool:
					return false;
				case ValueType.Float:
					return 0f;
				default:
					return null;
				}
			}
		}

		public Type CastType
		{
			get
			{
				switch (Type)
				{
				case ValueType.Int:
					return typeof(int);
				case ValueType.String:
					return typeof(string);
				case ValueType.Item:
					return typeof(ItemData);
				case ValueType.Entity:
					return typeof(EntityData);
				case ValueType.Bool:
					return typeof(bool);
				case ValueType.Float:
					return typeof(float);
				case ValueType.Object:
					return typeof(UnityEngine.Object);
				case ValueType.Task:
					return typeof(TaskData);
				default:
					return null;
				}
			}
		}

		public ValueSetting()
		{
			Name = string.Empty;
			Type = ValueType.Int;
		}
	}

	public List<ValueSetting> ValueNames = new List<ValueSetting>();
}
