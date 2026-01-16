using System;
using UnityEngine;

namespace Candlelight
{
	public abstract class IdentifiableBackingFieldCompatibleObjectWrapper : BackingFieldCompatibleObject
	{
		public enum InspectorDisplayMode
		{
			MultiLine = 0,
			SingleLine = 1,
			IdentifierOnly = 2
		}

		protected virtual GUIContent DataLabel
		{
			get
			{
				return new GUIContent("Data");
			}
		}

		protected virtual PropertyAttribute DataPropertyAttribute
		{
			get
			{
				return null;
			}
		}

		protected virtual GUIContent IdentifierLabel
		{
			get
			{
				return new GUIContent("Identifier");
			}
		}

		protected virtual PropertyAttribute IdentifierPropertyAttribute
		{
			get
			{
				return null;
			}
		}

		protected virtual InspectorDisplayMode DisplayMode
		{
			get
			{
				return InspectorDisplayMode.MultiLine;
			}
		}
	}
	[Serializable]
	public abstract class IdentifiableBackingFieldCompatibleObjectWrapper<TId, T> : IdentifiableBackingFieldCompatibleObjectWrapper, IIdentifiable<TId>
	{
		[SerializeField]
		private TId m_Identifier;

		[SerializeField]
		private T m_Data;

		public T Data
		{
			get
			{
				return m_Data;
			}
			protected set
			{
				SetData(value);
			}
		}

		public TId Identifier
		{
			get
			{
				return m_Identifier = ((typeof(TId) != typeof(string)) ? m_Identifier : ((m_Identifier != null) ? m_Identifier : ((TId)(object)string.Empty)));
			}
			protected set
			{
				SetIdentifier(value);
			}
		}

		protected IdentifiableBackingFieldCompatibleObjectWrapper(TId id, T data)
		{
			Identifier = id;
			Data = data;
		}

		public override object Clone()
		{
			return Activator.CreateInstance(GetType(), m_Identifier, m_Data);
		}

		public override int GetSerializedPropertiesHash()
		{
			return ObjectX.GenerateHashCode(Identifier.GetHashCode(), Data.GetHashCode());
		}

		protected virtual bool SetData(T data)
		{
			bool result = ((data != null) ? (!data.Equals(m_Data)) : (m_Data != null));
			m_Data = data;
			return result;
		}

		protected virtual bool SetIdentifier(TId identifier)
		{
			bool result = ((identifier != null) ? (!identifier.Equals(m_Identifier)) : (m_Identifier != null));
			m_Identifier = identifier;
			return result;
		}
	}
}
