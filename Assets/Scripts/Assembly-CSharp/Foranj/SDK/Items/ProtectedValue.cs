using System;
using UnityEngine;

namespace Foranj.SDK.Items
{
	[Serializable]
	public struct ProtectedValue
	{
		[SerializeField]
		private int Value;

		[SerializeField]
		private sbyte cnt1;

		private static int _randomNum = 0;

		private static readonly sbyte[] _randomValues = new sbyte[22]
		{
			1, -51, 110, 51, 2, 92, 123, 23, 94, 97,
			13, -55, -98, 53, 11, -80, -1, 1, 56, 14,
			-87, 23
		};

		private static sbyte random
		{
			get
			{
				_randomNum = _randomNum++ % _randomValues.Length;
				return _randomValues[_randomNum];
			}
		}

		public int count
		{
			get
			{
				return Value + cnt1;
			}
			set
			{
				cnt1 = random;
				Value = value - cnt1;
			}
		}

		public ProtectedValue(int cnt)
		{
			Value = 0;
			cnt1 = 0;
			count = cnt;
		}

		public void Add(int cnt)
		{
			count += cnt;
		}

		public void Dec(int cnt)
		{
			count -= cnt;
		}

		public static ProtectedValue operator ++(ProtectedValue _value)
		{
			_value.count++;
			return _value;
		}

		public static ProtectedValue operator --(ProtectedValue _value)
		{
			_value.count--;
			return _value;
		}

		public static implicit operator int(ProtectedValue _value)
		{
			return _value.count;
		}

		public static implicit operator ProtectedValue(int _value)
		{
			return new ProtectedValue(_value);
		}

		public override string ToString()
		{
			return count.ToString();
		}
	}
}
