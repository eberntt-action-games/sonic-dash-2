using System.Linq;
using UnityEngine;

namespace Candlelight.Examples
{
	public class CustomClassPropertySetterExample : MonoBehaviour
	{
		public class TwoLineReorderableListElement : PropertyAttribute
		{
		}

		[Header("Custom Struct")]
		[SerializeField]
		[PropertyBackingField]
		private OrdinalName m_OrdinalName = new OrdinalName(1, "first");

		[SerializeField]
		[PropertyBackingField(typeof(TwoLineReorderableListElement), new object[] { })]
		private OrdinalName[] m_OrdinalNames = new OrdinalName[0];

		[Header("Custom Class")]
		[SerializeField]
		[PropertyBackingField]
		private Character m_Character;

		[SerializeField]
		[PropertyBackingField(typeof(TwoLineReorderableListElement), new object[] { })]
		private Character[] m_Characters = new Character[0];

		public OrdinalName OrdinalName
		{
			get
			{
				return m_OrdinalName;
			}
			set
			{
				if (!value.Equals(m_OrdinalName))
				{
					m_OrdinalName = value;
					Debug.Log(string.Format("set OrdinalName: {0}", m_OrdinalName));
				}
			}
		}

		public Character Character
		{
			get
			{
				return m_Character;
			}
			set
			{
				if ((m_Character != null || value != null) && (m_Character == null || value == null || m_Character.GetSerializedPropertiesHash() != value.GetSerializedPropertiesHash()))
				{
					m_Character = value;
					Debug.Log(string.Format("set Character: {0}", m_Character));
				}
			}
		}

		public OrdinalName[] GetOrdinalNames()
		{
			return (OrdinalName[])m_OrdinalNames.Clone();
		}

		public void SetOrdinalNames(OrdinalName[] value)
		{
			value = value ?? new OrdinalName[0];
			if (m_OrdinalNames == null || !m_OrdinalNames.SequenceEqual(value, BackingFieldUtility<OrdinalName>.Comparer))
			{
				m_OrdinalNames = (OrdinalName[])value.Clone();
				Debug.Log(string.Format("SetOrdinalNames: [{0}]", string.Join(", ", m_OrdinalNames.Select((OrdinalName element) => element.ToString()).ToArray())));
			}
		}

		public Character[] GetCharacters()
		{
			return (Character[])m_Characters.Clone();
		}

		public void SetCharacters(Character[] value)
		{
			value = value ?? new Character[0];
			if (m_Characters == null || !m_Characters.SequenceEqual(value, BackingFieldUtility<Character>.Comparer))
			{
				m_Characters = (Character[])value.Clone();
				Debug.Log(string.Format("SetCharacters: [{0}]", string.Join(", ", m_Characters.Select((Character element) => element.ToString()).ToArray())));
			}
		}
	}
}
