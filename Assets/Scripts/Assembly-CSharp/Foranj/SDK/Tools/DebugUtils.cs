using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Foranj.SDK.Tools
{
	public static class DebugUtils
	{
		public static string DumpObj<T>(object obj)
		{
			string text = string.Empty;
			List<T> list = obj as List<T>;
			if (list != null)
			{
				foreach (T item in list)
				{
					text = text + item.ToString() + ",";
				}
				text.Trim(',');
			}
			return text;
		}

		public static List<object> toList(Object obj)
		{
			if (obj is IEnumerable)
			{
				List<object> list = new List<object>();
				IEnumerator enumerator = ((IEnumerable)obj).GetEnumerator();
				while (enumerator.MoveNext())
				{
					list.Add(enumerator.Current);
				}
				return list;
			}
			return null;
		}
	}
}
