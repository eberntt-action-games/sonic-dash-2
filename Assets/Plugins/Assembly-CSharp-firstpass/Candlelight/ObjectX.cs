using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Candlelight
{
	public static class ObjectX
	{
		private static readonly Regex s_MatchEditorAssemblyName = new Regex("(^UnityEditor\\.)|(-Editor\\b)");

		private static readonly Regex s_MatchPrefabName = new Regex(".+(?=\\s*\\(Clone\\))|.+");

		public static bool Equals<T>(ref T thisObj, object otherObj) where T : struct
		{
			return otherObj != null && otherObj is T && otherObj.GetHashCode() == thisObj.GetHashCode();
		}

		public static int GenerateHashCode(int hash1, int hash2)
		{
			List<int> list = ListPool<int>.Get();
			list.Add(hash1);
			list.Add(hash2);
			int result = GenerateHashCode(list);
			ListPool<int>.Release(list);
			return result;
		}

		public static int GenerateHashCode(int hash1, int hash2, int hash3)
		{
			List<int> list = ListPool<int>.Get();
			list.Add(hash1);
			list.Add(hash2);
			list.Add(hash3);
			int result = GenerateHashCode(list);
			ListPool<int>.Release(list);
			return result;
		}

		public static int GenerateHashCode(int hash1, int hash2, int hash3, int hash4)
		{
			List<int> list = ListPool<int>.Get();
			list.Add(hash1);
			list.Add(hash2);
			list.Add(hash3);
			list.Add(hash4);
			int result = GenerateHashCode(list);
			ListPool<int>.Release(list);
			return result;
		}

		public static int GenerateHashCode(int hash1, int hash2, int hash3, int hash4, int hash5)
		{
			List<int> list = ListPool<int>.Get();
			list.Add(hash1);
			list.Add(hash2);
			list.Add(hash3);
			list.Add(hash4);
			list.Add(hash5);
			int result = GenerateHashCode(list);
			ListPool<int>.Release(list);
			return result;
		}

		public static int GenerateHashCode(int hash1, int hash2, int hash3, int hash4, int hash5, int hash6)
		{
			List<int> list = ListPool<int>.Get();
			list.Add(hash1);
			list.Add(hash2);
			list.Add(hash3);
			list.Add(hash4);
			list.Add(hash5);
			list.Add(hash6);
			int result = GenerateHashCode(list);
			ListPool<int>.Release(list);
			return result;
		}

		public static int GenerateHashCode(int hash1, int hash2, int hash3, int hash4, int hash5, int hash6, int hash7)
		{
			List<int> list = ListPool<int>.Get();
			list.Add(hash1);
			list.Add(hash2);
			list.Add(hash3);
			list.Add(hash4);
			list.Add(hash5);
			list.Add(hash6);
			list.Add(hash7);
			int result = GenerateHashCode(list);
			ListPool<int>.Release(list);
			return result;
		}

		public static int GenerateHashCode(int hash1, int hash2, int hash3, int hash4, int hash5, int hash6, int hash7, int hash8)
		{
			List<int> list = ListPool<int>.Get();
			list.Add(hash1);
			list.Add(hash2);
			list.Add(hash3);
			list.Add(hash4);
			list.Add(hash5);
			list.Add(hash6);
			list.Add(hash7);
			list.Add(hash8);
			int result = GenerateHashCode(list);
			ListPool<int>.Release(list);
			return result;
		}

		public static int GenerateHashCode(IList<int> fieldHashes)
		{
			int num = 17;
			for (int i = 0; i < fieldHashes.Count; i++)
			{
				num = num * 23 + fieldHashes[i];
			}
			return num;
		}

		public static int GenerateHashCode<T>(IList<T> listField)
		{
			int hashCode = typeof(T).GetHashCode();
			if (listField == null)
			{
				return GenerateHashCode(hashCode, -1);
			}
			int num = GenerateHashCode(hashCode, listField.Count.GetHashCode());
			for (int i = 0; i < listField.Count; i++)
			{
				num = GenerateHashCode(num, (listField[i] != null) ? listField[i].GetHashCode() : hashCode);
			}
			return num;
		}

		[Conditional("UNITY_EDITOR")]
		public static void GetAllTypes(HashSet<Type> allTypes)
		{
			allTypes.Clear();
		}

		public static T GetFromPool<T>(List<T> pool, T prefab, Transform parent = null, Predicate<T> isElementSuitable = null) where T : Component
		{
			T val = ((isElementSuitable == null) ? pool.Find((T item) => item != null && !item.gameObject.activeSelf) : pool.Find((T item) => !item.gameObject.activeSelf && isElementSuitable(item)));
			if (val == null)
			{
				val = ((!(prefab == null)) ? UnityEngine.Object.Instantiate(prefab) : new GameObject(string.Format("<Pooled {0} {1}>", typeof(T).FullName, pool.Count), typeof(T)).GetComponent<T>());
				val.transform.SetParent(parent, false);
				val.transform.SetAsLastSibling();
				pool.Add(val);
			}
			val.gameObject.SetActive(true);
			return val;
		}

		public static string GetPrefabName(this UnityEngine.Object instance)
		{
			return s_MatchPrefabName.Match(instance.name).Value;
		}

		public static void OpenReferencePage(this UnityEngine.Object obj, string product, string urlFormat = "http://candlelightinteractive.com/docs/{0}/html/T_{1}.htm?ref=editor")
		{
			Application.OpenURL(string.Format(urlFormat, product, obj.GetType().FullName.Replace('.', '_')));
		}
	}
}
