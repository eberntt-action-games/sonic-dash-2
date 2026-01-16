using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Candlelight.Examples
{
	public class ArrayPropertySetterExample : MonoBehaviour
	{
		[SerializeField]
		[PropertyBackingField]
		private int[] m_ArrayProperty = new int[1];

		[SerializeField]
		[PropertyBackingField]
		private List<int> m_ListProperty = new List<int>(new int[1]);

		[SerializeField]
		[PropertyBackingField]
		private List<int> m_AnotherListProperty = new List<int>(new int[1]);

		public int[] GetArrayProperty()
		{
			return (int[])m_ArrayProperty.Clone();
		}

		public void SetArrayProperty(int[] value)
		{
			value = value ?? new int[0];
			if (m_ArrayProperty == null || !m_ArrayProperty.SequenceEqual(value))
			{
				m_ArrayProperty = (int[])value.Clone();
				Debug.Log(string.Format("SetArrayProperty: [{0}]", string.Join(", ", m_ArrayProperty.Select((int element) => element.ToString()).ToArray())));
			}
		}

		public int[] GetListProperty()
		{
			return m_ListProperty.ToArray();
		}

		public void SetListProperty(int[] value)
		{
			value = value ?? new int[0];
			if (m_ListProperty == null || !m_ListProperty.SequenceEqual(value))
			{
				m_ListProperty = new List<int>(value);
				Debug.Log(string.Format("SetListProperty: [{0}]", string.Join(", ", m_ListProperty.Select((int element) => element.ToString()).ToArray())));
			}
		}

		public int[] GetAnotherListProperty()
		{
			return m_AnotherListProperty.ToArray();
		}

		private void SetAnotherListProperty(int[] value)
		{
			SetAnotherListProperty((IEnumerable<int>)value);
		}

		public void SetAnotherListProperty(IEnumerable<int> value)
		{
			if (m_AnotherListProperty == null || value == null || !m_AnotherListProperty.SequenceEqual(value))
			{
				m_AnotherListProperty = ((value != null) ? new List<int>(value) : new List<int>());
				Debug.Log(string.Format("SetAnotherListProperty: [{0}]", string.Join(", ", m_AnotherListProperty.Select((int element) => element.ToString()).ToArray())));
			}
		}
	}
}
