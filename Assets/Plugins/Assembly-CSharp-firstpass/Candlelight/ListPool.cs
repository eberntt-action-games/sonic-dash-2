using System;
using System.Collections.Generic;

namespace Candlelight
{
	public static class ListPool<T>
	{
		public struct Scope : IDisposable
		{
			private List<T> m_List;

			public List<T> List
			{
				get
				{
					return m_List = ((m_List != null) ? m_List : ListPool<T>.s_Pool.Get());
				}
			}

			public void Dispose()
			{
				if (m_List != null)
				{
					ListPool<T>.s_Pool.Release(m_List);
				}
			}
		}

		private static readonly ObjectPool<List<T>> s_Pool = new ObjectPool<List<T>>(null, delegate(List<T> l)
		{
			l.Clear();
		});

		public static List<T> Get()
		{
			return s_Pool.Get();
		}

		public static void Release(List<T> list)
		{
			s_Pool.Release(list);
		}
	}
}
