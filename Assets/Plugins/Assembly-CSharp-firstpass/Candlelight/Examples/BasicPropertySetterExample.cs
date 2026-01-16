using UnityEngine;

namespace Candlelight.Examples
{
	public class BasicPropertySetterExample : MonoBehaviour
	{
		[SerializeField]
		[PropertyBackingField]
		private bool m_Bool;

		[SerializeField]
		[PropertyBackingField("SomeInt")]
		private int m_Int;

		[SerializeField]
		[PropertyBackingField(typeof(RangeAttribute), new object[] { 0f, 1f })]
		private float m_Float;

		public bool Bool
		{
			get
			{
				return m_Bool;
			}
			set
			{
				if (m_Bool != value)
				{
					m_Bool = value;
					Debug.Log(string.Format("set Bool: {0}", m_Bool));
				}
			}
		}

		public int SomeInt
		{
			get
			{
				return m_Int;
			}
			set
			{
				if (m_Int != value)
				{
					m_Int = value;
					Debug.Log(string.Format("set SomeInt: {0}", m_Int));
				}
			}
		}

		public float Float
		{
			get
			{
				return m_Float;
			}
			set
			{
				if (m_Float != value)
				{
					m_Float = value;
					Debug.Log(string.Format("set Float: {0}", m_Float));
				}
			}
		}
	}
}
