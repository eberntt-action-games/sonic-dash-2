namespace B83.ExpressionParser
{
	public class MultiParameterList : IValue
	{
		private IValue[] m_Values;

		public IValue[] Parameters
		{
			get
			{
				return m_Values;
			}
		}

		public double Value
		{
			get
			{
				return m_Values.Select((IValue v) => v.Value).First(0.0);
			}
		}

		public MultiParameterList(params IValue[] aValues)
		{
			m_Values = aValues;
		}

		public override string ToString()
		{
			return string.Join(", ", m_Values.Select((IValue v) => v.ToString()));
		}
	}
}
