using System;
using System.Collections.Generic;

namespace Candlelight
{
	public static class DictPool<TKey, TValue>
	{
		public struct Scope : IDisposable
		{
			private Dictionary<TKey, TValue> m_Dict;

			public Dictionary<TKey, TValue> Dict
			{
				get
				{
					return m_Dict = ((m_Dict != null) ? m_Dict : DictPool<TKey, TValue>.s_Pool.Get());
				}
			}

			public void Dispose()
			{
				if (m_Dict != null)
				{
					DictPool<TKey, TValue>.s_Pool.Release(m_Dict);
				}
			}
		}

		private static readonly ObjectPool<Dictionary<TKey, TValue>> s_Pool = new ObjectPool<Dictionary<TKey, TValue>>(null, delegate(Dictionary<TKey, TValue> d)
		{
			d.Clear();
		});

		public static Dictionary<TKey, TValue> Get()
		{
			return s_Pool.Get();
		}

		public static void Release(Dictionary<TKey, TValue> dictionary)
		{
			s_Pool.Release(dictionary);
		}
	}
}
