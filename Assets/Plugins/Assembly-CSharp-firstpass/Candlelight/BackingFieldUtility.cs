using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Candlelight
{
	public static class BackingFieldUtility
	{
		public enum IntKeyMode
		{
			Increment = 0,
			SetToZero = 1
		}

		private static T ConvertStringKeyToLower<T>(T stringKey)
		{
			string text = (string)(object)stringKey;
			return (T)(object)((!text.ContainsUppercase()) ? text : text.ToLower());
		}

		public static int GenerateSerializedPropertiesHash<T>(IList<T> listField) where T : IPropertyBackingFieldCompatible
		{
			int hashCode = typeof(T).GetHashCode();
			if (listField == null)
			{
				return ObjectX.GenerateHashCode(hashCode, 0.GetHashCode());
			}
			int num = ObjectX.GenerateHashCode(hashCode, listField.Count.GetHashCode());
			for (int i = 0; i < listField.Count; i++)
			{
				num = ObjectX.GenerateHashCode(num, (listField[i] != null) ? listField[i].GetSerializedPropertiesHash() : hashCode);
			}
			return num;
		}

		public static T GetInterfaceBackingField<T>(ref T interfaceBackingField, UnityEngine.Object objectBackingField) where T : class
		{
			return interfaceBackingField = ((interfaceBackingField != null) ? interfaceBackingField : (objectBackingField as T));
		}

		public static void GetKeyedListBackingFieldAsDict<T, TId, TData>(List<T> backingField, Dictionary<TId, TData> result, Func<T, TData> getData) where T : IIdentifiable<TId>
		{
			result.Clear();
			for (int i = 0; i < backingField.Count; i++)
			{
				result[backingField[i].Identifier] = getData(backingField[i]);
			}
		}

		private static bool SetHashedListBackingFieldFromArray<T>(List<T> backingField, IList<T> value, bool ignoreCase, IntKeyMode intKeyMode = IntKeyMode.Increment)
		{
			if (value == null || value.Count == 0)
			{
				int count = backingField.Count;
				backingField.Clear();
				return count != 0;
			}
			T[] first = backingField.ToArray();
			backingField.Clear();
			bool flag = typeof(T) == typeof(string);
			bool flag2 = !flag && typeof(T) == typeof(int);
			if (!flag2 && !flag)
			{
				int nullHash = 0;
				int num = backingField.FindIndex((T item) => item.GetHashCode() == nullHash);
				foreach (T newValue in value)
				{
					if (!object.ReferenceEquals(newValue, default(T)) && backingField.FindIndex((T item) => item.GetHashCode() == newValue.GetHashCode()) < 0)
					{
						backingField.Add(newValue);
						if (newValue.GetHashCode() == nullHash)
						{
							num = backingField.Count - 1;
						}
					}
					else if (num < 0)
					{
						backingField.Add(default(T));
						num = backingField.Count - 1;
					}
				}
			}
			else
			{
				using (HashPool<T>.Scope scope = default(HashPool<T>.Scope))
				{
					using (HashPool<string>.Scope scope2 = default(HashPool<string>.Scope))
					{
						for (int num2 = 0; num2 < value.Count; num2++)
						{
							T val = value[num2];
							if (flag)
							{
								string text = ((string)(object)val) ?? string.Empty;
								if (ignoreCase && text.ContainsUppercase())
								{
									text = text.ToLower();
								}
								text = text.GetUniqueName(scope2.HashSet);
								scope2.HashSet.Add(text);
								val = (T)(object)text;
							}
							else if (flag2)
							{
								if (intKeyMode != IntKeyMode.Increment)
								{
									if (intKeyMode == IntKeyMode.SetToZero && scope.HashSet.Contains(val))
									{
										val = (T)(object)0;
										if (scope.HashSet.Contains(val))
										{
											continue;
										}
									}
								}
								else
								{
									while (scope.HashSet.Contains(val))
									{
										val = (T)(object)((int)(object)val + 1);
									}
								}
							}
							scope.HashSet.Add(val);
						}
						foreach (T item in scope.HashSet)
						{
							backingField.Add(item);
						}
					}
				}
			}
			return !first.SequenceEqual(backingField);
		}

		public static bool SetHashedListBackingFieldFromIntArray(List<int> backingField, IList<int> value, IntKeyMode mode = IntKeyMode.Increment)
		{
			return SetHashedListBackingFieldFromArray(backingField, value, false, mode);
		}

		public static bool SetHashedListBackingFieldFromObjectArray<T>(List<T> backingField, IList<T> value) where T : UnityEngine.Object
		{
			return SetHashedListBackingFieldFromArray(backingField, value, false);
		}

		public static bool SetHashedListBackingFieldFromStringArray(List<string> backingField, IList<string> value, bool ignoreCase = false)
		{
			return SetHashedListBackingFieldFromArray(backingField, value, ignoreCase);
		}

		private static bool SetHashedListBackingFieldFromHashset<T>(List<T> backingField, HashSet<T> value, bool ignoreCase = false)
		{
			if (value == null || value.Count == 0)
			{
				int count = backingField.Count;
				backingField.Clear();
				return count != 0;
			}
			T[] array = backingField.ToArray();
			backingField.Clear();
			bool isString = typeof(T) == typeof(string);
			backingField.AddRange(value.Select((T element) => (!isString || !ignoreCase) ? element : ConvertStringKeyToLower(element)));
			if (array.Length != backingField.Count)
			{
				return true;
			}
			for (int num = 0; num < array.Length; num++)
			{
				if (array[num].GetHashCode() != backingField[num].GetHashCode())
				{
					return true;
				}
			}
			return false;
		}

		public static bool SetHashedListBackingFieldFromIntHashset(List<int> backingField, HashSet<int> value)
		{
			return SetHashedListBackingFieldFromHashset(backingField, value);
		}

		public static bool SetHashedListBackingFieldFromObjectHashset<T>(List<T> backingField, HashSet<T> value) where T : UnityEngine.Object
		{
			return SetHashedListBackingFieldFromHashset(backingField, value);
		}

		public static bool SetHashedListBackingFieldFromStringHashset(List<string> backingField, HashSet<string> value, bool ignoreCase = false)
		{
			return SetHashedListBackingFieldFromHashset(backingField, value, ignoreCase);
		}

		public static bool SetInterfaceBackingField<T>(T value, ref T interfaceBackingField, ref UnityEngine.Object objectBackingField, Action<T> onAssign = null, Action<T> onUnassign = null) where T : class
		{
			if (value == interfaceBackingField)
			{
				return false;
			}
			if (interfaceBackingField != null && onUnassign != null)
			{
				onUnassign(interfaceBackingField);
			}
			interfaceBackingField = value;
			objectBackingField = value as UnityEngine.Object;
			if (interfaceBackingField != null && onAssign != null)
			{
				onAssign(interfaceBackingField);
			}
			return true;
		}

		public static void SetInterfaceBackingFieldObject<T>(UnityEngine.Object value, ref UnityEngine.Object backingField, Action<T> setInterfaceProperty) where T : class
		{
			if (value != null && !(value is T))
			{
				Debug.LogError(string.Format("{0} must implement {1}.", value.GetType().FullName, typeof(T).FullName));
			}
			value = ((!(value is T)) ? null : value);
			backingField = value;
			setInterfaceProperty(backingField as T);
		}

		private static bool SetKeyedListBackingFieldFromArray<T, TId>(List<T> backingField, IList<T> value, Func<TId, T, T> mutateIdentifier, bool ignoreCase, IntKeyMode intKeyMode = IntKeyMode.Increment) where T : IIdentifiable<TId>
		{
			if (value == null || value.Count == 0)
			{
				int count = backingField.Count;
				backingField.Clear();
				return count != 0;
			}
			using (ListPool<T>.Scope scope = default(ListPool<T>.Scope))
			{
				scope.List.AddRange(backingField);
				backingField.Clear();
				bool flag = typeof(TId) == typeof(string);
				bool flag2 = !flag && typeof(TId) == typeof(int);
				if (!flag2 && !flag)
				{
					int nullHash = 0;
					int num = backingField.FindIndex((T item) => item.Identifier.GetHashCode() == nullHash);
					foreach (T newValue in value)
					{
						if (newValue == null)
						{
							if (num < 0)
							{
								backingField.Add(newValue);
								num = backingField.Count - 1;
							}
						}
						else if (!object.ReferenceEquals(newValue.Identifier, default(TId)) && backingField.FindIndex((T item) => item.Identifier.GetHashCode() == newValue.Identifier.GetHashCode()) < 0)
						{
							backingField.Add(newValue);
							if (newValue.Identifier.GetHashCode() == nullHash)
							{
								num = backingField.Count - 1;
							}
						}
						else if (num < 0)
						{
							backingField.Add(mutateIdentifier(default(TId), newValue));
							num = backingField.Count - 1;
						}
					}
				}
				else
				{
					using (DictPool<TId, T>.Scope scope2 = default(DictPool<TId, T>.Scope))
					{
						using (HashPool<string>.Scope scope3 = default(HashPool<string>.Scope))
						{
							for (int num2 = 0; num2 < value.Count; num2++)
							{
								TId val = ((value[num2] != null) ? value[num2].Identifier : default(TId));
								if (flag)
								{
									string text = ((string)(object)val) ?? string.Empty;
									if (ignoreCase && text.ContainsUppercase())
									{
										text = text.ToLower();
									}
									text = text.GetUniqueName(scope3.HashSet);
									scope3.HashSet.Add(text);
									val = (TId)(object)text;
								}
								else if (flag2)
								{
									if (intKeyMode != IntKeyMode.Increment)
									{
										if (intKeyMode == IntKeyMode.SetToZero && scope2.Dict.ContainsKey(val))
										{
											val = (TId)(object)0;
											if (scope2.Dict.ContainsKey(val))
											{
												continue;
											}
										}
									}
									else
									{
										while (scope2.Dict.ContainsKey(val))
										{
											val = (TId)(object)((int)(object)val + 1);
										}
									}
								}
								scope2.Dict[val] = value[num2];
							}
							foreach (KeyValuePair<TId, T> item in scope2.Dict)
							{
								backingField.Add(mutateIdentifier(item.Key, item.Value));
							}
						}
					}
				}
				return !scope.List.SequenceEqual(backingField);
			}
		}

		public static bool SetKeyedListBackingFieldFromIntKeyedArray<T>(List<T> backingField, IList<T> value, Func<int, T, T> mutateIdentifier, IntKeyMode mode = IntKeyMode.Increment) where T : IIdentifiable<int>
		{
			return SetKeyedListBackingFieldFromArray(backingField, value, mutateIdentifier, false, mode);
		}

		public static bool SetKeyedListBackingFieldFromObjectKeyedArray<T, TId>(List<T> backingField, IList<T> value, Func<TId, T, T> mutateIdentifier) where T : IIdentifiable<TId> where TId : UnityEngine.Object
		{
			return SetKeyedListBackingFieldFromArray(backingField, value, mutateIdentifier, false);
		}

		public static bool SetKeyedListBackingFieldFromStringKeyedArray<T>(List<T> backingField, IList<T> value, Func<string, T, T> mutateIdentifier, bool ignoreCase = false) where T : IIdentifiable<string>
		{
			return SetKeyedListBackingFieldFromArray(backingField, value, mutateIdentifier, ignoreCase);
		}

		private static bool SetKeyedListBackingFieldFromDict<TWrapper, TId, TData>(List<TWrapper> backingField, Dictionary<TId, TData> value, Func<TId, TData, TWrapper> factory, bool ignoreCase = false) where TWrapper : IdentifiableBackingFieldCompatibleObjectWrapper<TId, TData>
		{
			if (value == null || value.Count == 0)
			{
				int count = backingField.Count;
				backingField.Clear();
				return count != 0;
			}
			TWrapper[] array = backingField.ToArray();
			backingField.Clear();
			bool isString = typeof(TId) == typeof(string);
			backingField.AddRange(value.Select((KeyValuePair<TId, TData> kv) => factory((!isString || !ignoreCase) ? kv.Key : ConvertStringKeyToLower(kv.Key), kv.Value)));
			if (array.Length != backingField.Count)
			{
				return true;
			}
			for (int num = 0; num < array.Length; num++)
			{
				int hashCode = array[num].Data.GetHashCode();
				TWrapper val = backingField[num];
				if (hashCode != val.Data.GetHashCode())
				{
					return true;
				}
			}
			return false;
		}

		public static bool SetKeyedListBackingFieldFromIntKeyedDict<TWrapper, TData>(List<TWrapper> backingField, Dictionary<int, TData> value, Func<int, TData, TWrapper> factory) where TWrapper : IdentifiableBackingFieldCompatibleObjectWrapper<int, TData>
		{
			return SetKeyedListBackingFieldFromDict(backingField, value, factory);
		}

		public static bool SetKeyedListBackingFieldFromObjectKeyedDict<TWrapper, TId, TData>(List<TWrapper> backingField, Dictionary<TId, TData> value, Func<TId, TData, TWrapper> factory) where TWrapper : IdentifiableBackingFieldCompatibleObjectWrapper<TId, TData> where TId : UnityEngine.Object
		{
			return SetKeyedListBackingFieldFromDict(backingField, value, factory);
		}

		public static bool SetKeyedListBackingFieldFromStringKeyedDict<TWrapper, TData>(List<TWrapper> backingField, Dictionary<string, TData> value, Func<string, TData, TWrapper> factory, bool ignoreCase = false) where TWrapper : IdentifiableBackingFieldCompatibleObjectWrapper<string, TData>
		{
			return SetKeyedListBackingFieldFromDict(backingField, value, factory, ignoreCase);
		}
	}
	public static class BackingFieldUtility<T> where T : IPropertyBackingFieldCompatible
	{
		public class CollectionComparer : IEqualityComparer<T>
		{
			public bool Equals(T a, T b)
			{
				return a.GetSerializedPropertiesHash() == b.GetSerializedPropertiesHash();
			}

			public int GetHashCode(T obj)
			{
				return (obj != null) ? obj.GetSerializedPropertiesHash() : 0;
			}
		}

		private static CollectionComparer s_Comparer;

		public static CollectionComparer Comparer
		{
			get
			{
				if (s_Comparer == null)
				{
					s_Comparer = new CollectionComparer();
				}
				return s_Comparer;
			}
		}
	}
}
