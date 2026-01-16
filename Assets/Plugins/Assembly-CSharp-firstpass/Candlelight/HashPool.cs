using System;
using System.Collections.Generic;

namespace Candlelight
{
	public static class HashPool<T>
	{
		public struct Scope : IDisposable
		{
			private HashSet<T> m_HashSet;

			public HashSet<T> HashSet
			{
				get
				{
					return m_HashSet = ((m_HashSet != null) ? m_HashSet : HashPool<T>.s_Pool.Get());
				}
			}

			public void Dispose()
			{
				if (m_HashSet != null)
				{
					HashPool<T>.s_Pool.Release(m_HashSet);
				}
			}
		}

		private static readonly ObjectPool<HashSet<T>> s_Pool = new ObjectPool<HashSet<T>>(null, delegate(HashSet<T> h)
		{
			h.Clear();
		});

		public static HashSet<T> Get()
		{
			return s_Pool.Get();
		}

		public static void Release(HashSet<T> hashSet)
		{
			s_Pool.Release(hashSet);
		}
	}
}
