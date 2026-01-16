using System;
using UnityEngine;

namespace Candlelight.Examples
{
	[Serializable]
	public struct OrdinalName : IPropertyBackingFieldCompatible<OrdinalName>, IPropertyBackingFieldCompatible, IEquatable<OrdinalName>, ICloneable
	{
		[SerializeField]
		private int m_Index;

		[SerializeField]
		private string m_Name;

		public int Index
		{
			get
			{
				return m_Index;
			}
		}

		public string Name
		{
			get
			{
				string obj = m_Name ?? string.Empty;
				string result = obj;
				m_Name = obj;
				return result;
			}
		}

		public OrdinalName(int index, string name)
		{
			this = default(OrdinalName);
			m_Index = index;
			m_Name = name ?? string.Empty;
		}

		object ICloneable.Clone()
		{
			return this;
		}

		public override bool Equals(object obj)
		{
			return ObjectX.Equals(ref this, obj);
		}

		public bool Equals(OrdinalName other)
		{
			return GetHashCode() == other.GetHashCode();
		}

		public override int GetHashCode()
		{
			return ObjectX.GenerateHashCode(m_Index.GetHashCode(), Name.GetHashCode());
		}

		int IPropertyBackingFieldCompatible.GetSerializedPropertiesHash()
		{
			return GetHashCode();
		}

		public override string ToString()
		{
			return string.Format("[OrdinalName: Index={0}, Name={1}]", Index, Name);
		}
	}
}
