namespace B83.ExpressionParser
{
	public class OperationReciprocal : IValue
	{
		private IValue m_Value;

		public double Value
		{
			get
			{
				return 1.0 / m_Value.Value;
			}
		}

		public OperationReciprocal(IValue aValue)
		{
			m_Value = aValue;
		}

		public override string ToString()
		{
			return string.Concat("( 1/", m_Value, " )");
		}
	}
}
