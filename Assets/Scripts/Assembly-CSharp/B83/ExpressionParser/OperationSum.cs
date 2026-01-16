using System.Collections.Generic;

namespace B83.ExpressionParser
{
	public class OperationSum : IValue
	{
		private IValue[] m_Values;

		public double Value
		{
			get
			{
				double num = 0.0;
				IValue[] values = m_Values;
				foreach (IValue value in values)
				{
					num += value.Value;
				}
				return num;
			}
		}

		public OperationSum(params IValue[] aValues)
		{
			List<IValue> list = new List<IValue>(aValues.Length);
			foreach (IValue value in aValues)
			{
				OperationSum operationSum = value as OperationSum;
				if (operationSum == null)
				{
					list.Add(value);
				}
				else
				{
					list.AddRange(operationSum.m_Values);
				}
			}
			m_Values = list.ToArray();
		}

		public override string ToString()
		{
			return "( " + string.Join(" + ", m_Values.Select((IValue v) => v.ToString())) + " )";
		}
	}
}
