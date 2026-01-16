using System;
using UnityEngine;

namespace Candlelight.Examples
{
	[Serializable]
	public class Character : BackingFieldCompatibleObject
	{
		[SerializeField]
		[PropertyBackingField]
		private string m_Name = string.Empty;

		[SerializeField]
		[PropertyBackingField]
		private float m_MaxHealth;

		public string Name
		{
			get
			{
				string obj = m_Name ?? string.Empty;
				string result = obj;
				m_Name = obj;
				return result;
			}
			set
			{
				if (m_Name != value)
				{
					m_Name = ((!string.IsNullOrEmpty(value)) ? value : string.Empty);
					Debug.Log(string.Format("set Name: {0}", m_Name));
				}
			}
		}

		public float MaxHealth
		{
			get
			{
				return m_MaxHealth;
			}
			set
			{
				if (m_MaxHealth != value)
				{
					m_MaxHealth = Mathf.Clamp01(value);
					Debug.Log(string.Format("set MaxHealth: {0}", m_MaxHealth));
				}
			}
		}

		private Character()
		{
		}

		public Character(string name, float maxHealth = 1f)
		{
			Name = name;
			MaxHealth = maxHealth;
		}

		public override object Clone()
		{
			Character character = new Character();
			character.m_MaxHealth = MaxHealth;
			character.m_Name = Name;
			return character;
		}

		public override int GetSerializedPropertiesHash()
		{
			return ObjectX.GenerateHashCode(m_MaxHealth.GetHashCode(), Name.GetHashCode());
		}

		public override string ToString()
		{
			return string.Format("[Character: MaxHealth={0}, Name={1}]", MaxHealth, Name);
		}
	}
}
