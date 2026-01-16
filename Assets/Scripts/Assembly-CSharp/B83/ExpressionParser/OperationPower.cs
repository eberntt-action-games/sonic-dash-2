using System;

namespace B83.ExpressionParser
{
	public class OperationPower : IValue
	{
		private IValue m_Value;

		private IValue m_Power;

		public double Value
		{
			get
			{
				return Math.Pow(m_Value.Value, m_Power.Value);
			}
		}

		public OperationPower(IValue aValue, IValue aPower)
		{
			m_Value = aValue;
			m_Power = aPower;
		}

		public override string ToString()
		{
			return string.Concat("( ", m_Value, "^", m_Power, " )");
		}
	}
}
