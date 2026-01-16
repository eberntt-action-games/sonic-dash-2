using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.RegularExpressions;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Quests;
using Foranj.SDK.Tools;
using JetBrains.Annotations;
using UnityEngine;

public static class Extensions
{
	public enum FuncMode
	{
		Any = 0,
		All = 1
	}

	[Flags]
	public enum ProducerType
	{
		Entity = 1,
		Clicker = 2,
		SpawnZone = 4,
		NPC = 8,
		Achievement = 0x20,
		Clearable = 0x40,
		Port = 0x80,
		Camelcade = 0x100,
		Everything = 0x1AF,
		RandomSources = 4
	}

	public class Producer
	{
		public GameObject Object;

		public ProducerType Type;

		public Producer(GameObject _object, ProducerType _type)
		{
			Object = _object;
			Type = _type;
		}
	}

	public static IFormatProvider Format = new NumberFormatInfo();

	public const BindingFlags instanceBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy;

	public const BindingFlags staticBindingFlags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy;

	private static readonly Regex matchPrefabName = new Regex(".+(?=\\s*\\(Clone\\))|.+");

	public static Component AddComponent(this GameObject go, Component toAdd)
	{
		return go.AddComponent(toAdd.GetType()).GetCopyOf(toAdd);
	}

	public static GameObject FindChild(this GameObject _go, string _name)
	{
		if (_go == null)
		{
			return null;
		}
		foreach (Transform item in _go.transform)
		{
			if (item.name == _name)
			{
				return item.gameObject;
			}
		}
		return null;
	}

	public static GameObject FindChildGameObject(this GameObject go, string withName)
	{
		Transform[] componentsInChildren = go.transform.GetComponentsInChildren<Transform>();
		Transform[] array = componentsInChildren;
		foreach (Transform transform in array)
		{
			if (transform.gameObject.name == withName)
			{
				return transform.gameObject;
			}
		}
		return null;
	}

	public static T GetComponentInChildren<T>(this GameObject _obj, bool _includeInactive) where T : class
	{
		T[] componentsInChildren = _obj.GetComponentsInChildren<T>(_includeInactive);
		return (componentsInChildren.Length <= 0) ? ((T)null) : componentsInChildren[0];
	}

	public static T GetComponentForced<T>(this GameObject _object) where T : Component
	{
		T component = _object.GetComponent<T>();
		if (component != null)
		{
			return component;
		}
		return _object.AddComponent<T>();
	}

	public static Component GetCopyOf(this Component comp, Component other)
	{
		Type type = comp.GetType();
		if (type != other.GetType())
		{
			return null;
		}
		PropertyInfo[] properties = type.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			if (propertyInfo.CanWrite)
			{
				try
				{
					propertyInfo.SetValue(comp, propertyInfo.GetValue(other, null), null);
				}
				catch
				{
				}
			}
		}
		FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		FieldInfo[] array2 = fields;
		foreach (FieldInfo fieldInfo in array2)
		{
			fieldInfo.SetValue(comp, fieldInfo.GetValue(other));
		}
		return comp;
	}

	public static T GetComponentInChildren<T>(this MonoBehaviour _mono, bool _includeInactive) where T : class
	{
		return _mono.gameObject.GetComponentInChildren<T>(_includeInactive);
	}

	public static Coroutine CallTimeout(this MonoBehaviour _owner, Action _method, float _time = 0f)
	{
		return _owner.StartCoroutineSafe(Caller(_method, _time));
	}

	public static Coroutine CallTimeoutByClock(this MonoBehaviour _owner, Action _method, float _time)
	{
		return _owner.StartCoroutineSafe(CallerClock(_method, _time));
	}

	private static IEnumerator Caller(Action _call, float _timer)
	{
		if (_timer > 0f)
		{
			yield return new WaitForSeconds(_timer);
		}
		else
		{
			yield return null;
		}
		_call.Execute();
	}

	private static IEnumerator CallerClock(Action _call, float _timer)
	{
		yield return null;
		if (_timer > 0f)
		{
			WaitForSeconds tm = new WaitForSeconds(1f);
			long next = Clocks.time + (long)_timer;
			while (Clocks.time < next)
			{
				yield return tm;
			}
		}
		_call.Execute();
	}

	public static Coroutine StartCoroutineSafe(this MonoBehaviour _component, IEnumerator _routine)
	{
		if (_component == null || !_component.isActiveAndEnabled)
		{
			return null;
		}
		return _component.StartCoroutine(_routine);
	}

	public static Vector3 GetRandomPoint(this BoxCollider _box, bool _yAsZero = true, bool _local = false, Transform _target = null)
	{
		if (_box == null)
		{
			return Vector3.zero;
		}
		Vector3 vector = _box.center + ((!_yAsZero) ? _box.size.RandomXYZ(-0.5f, 0.5f) : _box.size.RandomXZ(-0.5f, 0.5f));
		if (_local && _target == null)
		{
			return vector;
		}
		vector = _box.transform.TransformPoint(vector);
		if (!_local)
		{
			return vector;
		}
		return _target.InverseTransformPoint(vector);
	}

	public static Vector3 GetPoint(this BoxCollider _box, bool _local = false)
	{
		return ((!_local) ? _box.transform.position : _box.transform.localPosition) + _box.center;
	}

	public static Bounds? GetIntersect(this BoxCollider _box, BoxCollider _other)
	{
		Bounds r = new Bounds(_box.GetPoint(), _box.size);
		Bounds r2 = new Bounds(_other.GetPoint(), _other.size);
		return r.GetIntersect(r2);
	}

	public static bool GetIntersectFact(this BoxCollider _box, BoxCollider _other)
	{
		Bounds bounds = new Bounds(_box.GetPoint(), _box.size);
		Bounds bounds2 = new Bounds(_other.GetPoint(), _other.size);
		return bounds.Intersects(bounds2);
	}

	public static Bounds? GetIntersect(this Bounds r1, Bounds r2)
	{
		if (!r1.Intersects(r2))
		{
			return null;
		}
		float num = Mathf.Min(r1.max.x, r2.max.x);
		float num2 = Mathf.Max(r1.min.x, r2.min.x);
		float num3 = Mathf.Min(r1.max.y, r2.max.y);
		float num4 = Mathf.Max(r1.min.y, r2.min.y);
		float num5 = Mathf.Min(r1.max.z, r2.max.z);
		float num6 = Mathf.Max(r1.min.z, r2.min.z);
		Bounds value = default(Bounds);
		value.size = new Vector3(Mathf.Max(0f, num - num2), Mathf.Max(0f, num3 - num4), Mathf.Max(0f, num5 - num6));
		value.center = new Vector3(Mathf.Min(num, num2), Mathf.Min(num3, num4), Mathf.Min(num5, num6)) + value.size * 0.5f;
		return value;
	}

	public static bool IsInside(this Bounds r1, Bounds r2)
	{
		return r1.min.x >= r2.min.x && r1.min.z >= r2.min.z && r1.max.x <= r2.max.x && r1.max.z <= r2.max.z;
	}

	public static bool IsInside(this Vector3 r1, Bounds r2)
	{
		return r1.x >= r2.min.x && r1.z >= r2.min.z && r1.x <= r2.max.x && r1.z <= r2.max.z;
	}

	public static Vector3 GetRandomPoint(this Bounds _box, bool _yAsZero = true)
	{
		return _box.center + ((!_yAsZero) ? _box.size.RandomXYZ(-0.5f, 0.5f) : _box.size.RandomXZ(-0.5f, 0.5f));
	}

	public static void AddOnce<T>(this IList<T> _list, T _value)
	{
		if (!_list.Contains(_value))
		{
			_list.Add(_value);
		}
	}

	public static void AddOnce(this IList _list, object _value)
	{
		if (!_list.Contains(_value))
		{
			_list.Add(_value);
		}
	}

	public static void AddNotNull(this IList _list, object _value)
	{
		if (_value != null)
		{
			_list.Add(_value);
		}
	}

	public static void AddCast<T>(this IList<T> _list, object _value)
	{
		_list.Add((T)_value);
	}

	public static T GetRandom<T>(this IList<T> _list, T _onEmpty = default(T))
	{
		if (_list.Count == 0)
		{
			return _onEmpty;
		}
		int index = UnityEngine.Random.Range(0, _list.Count);
		return _list[index];
	}

	public static object GetRandom(this IList _list, object _onEmpty)
	{
		if (_list.Count == 0)
		{
			return _onEmpty;
		}
		int index = UnityEngine.Random.Range(0, _list.Count);
		return _list[index];
	}

	public static T GetOrInsert<T>(this IList<T> _list, int _index, T _def = default(T))
	{
		if ((uint)_index >= (uint)_list.Count)
		{
			_list.Insert(_index, _def);
		}
		return _list[_index];
	}

	public static T Get<T>(this IList<T> _list, int _index, T _def = default(T))
	{
		if (_list == null || (uint)_index >= (uint)_list.Count)
		{
			return _def;
		}
		return _list[_index];
	}

	public static T Get<T>(this T[,] _array, int _pos1, int _pos2, T _def = default(T))
	{
		if (_array.IsInRange(_pos1, _pos2))
		{
			return _array[_pos1, _pos2];
		}
		return _def;
	}

	public static T GetClamped<T>(this IList<T> _list, int _index, T _def = default(T))
	{
		if (_list == null)
		{
			return _def;
		}
		return _list.Get(Mathf.Clamp(_index, 0, _list.Count - 1), _def);
	}

	public static T Last<T>(this IList<T> _list, T _def = default(T))
	{
		return _list.Get(_list.Count - 1, _def);
	}

	public static T First<T>(this IList<T> _list, T _def = default(T))
	{
		return _list.Get(0, _def);
	}

	public static T First<T>(this IList<T> _list, Func<T, T, bool> _condition, T _default = default(T))
	{
		if (_list == null || _list.Count == 0)
		{
			return _default;
		}
		List<T> list = new List<T>(_list);
		list.Sort((T _x, T _y) => (!_condition(_x, _y)) ? 1 : (-1));
		return list[0];
	}

	public static void Set<T>(this IList<T> _list, int _index, T _value)
	{
		if ((uint)_index >= (uint)_list.Count)
		{
			_list.Insert(_index, _value);
		}
		else
		{
			_list[_index] = _value;
		}
	}

	public static void Replace<T>(this IList<T> _list, T _valueSource, T _valueNew)
	{
		int num = _list.IndexOf(_valueSource);
		if (num >= 0)
		{
			_list[num] = _valueNew;
		}
	}

	public static void Exchange<T>(this IList<T> _list, T _first, T _second)
	{
		if (_list != null)
		{
			int num = _list.IndexOf(_first);
			int num2 = _list.IndexOf(_second);
			if (num >= 0 && num2 >= 0)
			{
				_list[num] = _second;
				_list[num2] = _first;
			}
		}
	}

	public static void Exchange<T>(this IList<T> _list, int _index1, int _index2)
	{
		if (_list != null && _index1 >= 0 && _index2 >= 0)
		{
			T value = _list[_index1];
			_list[_index1] = _list[_index2];
			_list[_index2] = value;
		}
	}

	public static IList<T> Shuffle<T>(this IList<T> _list)
	{
		List<T> list = new List<T>(_list);
		_list.Clear();
		while (list.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			_list.Add(list[index]);
			list.RemoveAt(index);
		}
		return _list;
	}

	public static int CountSafe(this IList _list)
	{
		return (_list != null) ? _list.Count : 0;
	}

	public static bool IsInRange(this IList _list, int _index)
	{
		return _list != null && (uint)_index < _list.Count;
	}

	public static bool IsInRange<T>(this T[,] _array, int _pos1, int _pos2)
	{
		return _array != null && (uint)_pos1 < _array.GetLength(0) && (uint)_pos2 < _array.GetLength(1);
	}

	public static TResult[] Select<TSource, TResult>(this IList<TSource> source, Func<TSource, TResult> selector)
	{
		TResult[] array = new TResult[source.Count];
		for (int num = source.Count - 1; num >= 0; num--)
		{
			array[num] = selector(source[num]);
		}
		return array;
	}

	public static TSource Aggregate<TSource>(this IList<TSource> _source, Func<TSource, TSource, TSource> _func)
	{
		if (_source.Count == 0)
		{
			return default(TSource);
		}
		TSource val = _source[0];
		for (int i = 1; i < _source.Count; i++)
		{
			val = _func(val, _source[i]);
		}
		return val;
	}

	public static TResult DoWith<TSource, TResult>(this TSource _source, Func<TSource, TResult> _operator)
	{
		return _operator(_source);
	}

	public static List<TResult> Select<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector)
	{
		List<TResult> list = new List<TResult>();
		foreach (TSource item in source)
		{
			list.Add(selector(item));
		}
		return list;
	}

	public static List<T> ToList<T>(this IEnumerable<T> source)
	{
		return new List<T>(source);
	}

	public static T[] ToArray<T>(this IEnumerable<T> source)
	{
		return source.ToList().ToArray();
	}

	public static void AddOnce<TKey, TValue>(this Dictionary<TKey, TValue> _dict, TKey _key, TValue _value)
	{
		if (!_dict.ContainsKey(_key))
		{
			_dict.Add(_key, _value);
		}
	}

	public static void Replace<TKey, TValue>(this Dictionary<TKey, TValue> _dict, TKey _key, TValue _value)
	{
		if (!_dict.ContainsKey(_key))
		{
			_dict.Add(_key, _value);
		}
		else
		{
			_dict[_key] = _value;
		}
	}

	public static TValue Request<TKey, TValue>(this Dictionary<TKey, TValue> _dict, TKey _key, TValue _new = default(TValue))
	{
		if (_dict.ContainsKey(_key))
		{
			return _dict[_key];
		}
		_dict.Add(_key, _new);
		return _new;
	}

	public static TValue GetOrDefault<TKey, TValue>(this Dictionary<TKey, TValue> _dict, TKey _key, TValue _default = default(TValue))
	{
		if (_dict != null && _key != null && _dict.ContainsKey(_key))
		{
			return _dict[_key];
		}
		return _default;
	}

	[NotNull]
	public static TValue GetOrNew<TKey, TValue>(this Dictionary<TKey, TValue> _dict, TKey _key) where TValue : new()
	{
		if (_dict.ContainsKey(_key))
		{
			return _dict[_key];
		}
		TValue val = new TValue();
		_dict.Add(_key, val);
		return val;
	}

	public static Rect Slice(this Rect _rect, float _offset, float _width)
	{
		return new Rect(_rect.x + _offset, _rect.y, _width, _rect.height);
	}

	public static Rect Slice(this Rect _rect, float _width)
	{
		return new Rect(_rect.x, _rect.y, _width, _rect.height);
	}

	public static Rect Slice(this Rect _rect, float _offset, float _width, float _height)
	{
		return new Rect(_rect.x + _offset, _rect.y, _width, _height);
	}

	public static Rect Right(this Rect _rect, float _width)
	{
		return new Rect(_rect.xMax, _rect.y, _width, _rect.height);
	}

	public static Rect Right(this Rect _rect)
	{
		return new Rect(_rect.xMax, _rect.y, _rect.width, _rect.height);
	}

	public static Rect Down(this Rect _rect)
	{
		return new Rect(_rect.x, _rect.yMax, _rect.width, _rect.height);
	}

	public static Rect Down(this Rect _rect, float _height)
	{
		return new Rect(_rect.x, _rect.yMax, _rect.width, _height);
	}

	public static Rect Height(this Rect _rect, float _height)
	{
		return new Rect(_rect.x, _rect.y, _rect.width, _height);
	}

	public static Rect Padding(this Rect _rect, float _padding)
	{
		return new Rect(_rect.x + _padding, _rect.y + _padding, _rect.width - _padding * 2f, _rect.height - _padding * 2f);
	}

	public static void Execute(this Action _action)
	{
		if (_action != null)
		{
			_action();
		}
	}

	public static void Execute<T>(this Action<T> _action, T _a1)
	{
		if (_action != null)
		{
			_action(_a1);
		}
	}

	public static void Execute<T1, T2>(this Action<T1, T2> _action, T1 _a1, T2 _a2)
	{
		if (_action != null)
		{
			_action(_a1, _a2);
		}
	}

	public static void Execute<T1, T2, T3>(this Action<T1, T2, T3> _action, T1 _a1, T2 _a2, T3 _a3)
	{
		if (_action != null)
		{
			_action(_a1, _a2, _a3);
		}
	}

	public static void Execute<T1, T2, T3, T4>(this Action<T1, T2, T3, T4> _action, T1 _a1, T2 _a2, T3 _a3, T4 _a4)
	{
		if (_action != null)
		{
			_action(_a1, _a2, _a3, _a4);
		}
	}

	public static bool Execute<T1, T2, T3, T4>(this Func<T1, T2, T3, T4, bool> _func, T1 _val1, T2 _val2, T3 _val3, T4 _val4, FuncMode _mode = FuncMode.Any, bool _onNull = false)
	{
		if (_func == null)
		{
			return _onNull;
		}
		bool flag = false;
		Delegate[] invocationList = _func.GetInvocationList();
		switch (_mode)
		{
		case FuncMode.Any:
		{
			flag = false;
			for (int j = 0; j < invocationList.Length; j++)
			{
				flag |= (bool)invocationList[j].DynamicInvoke(_val1, _val2, _val3, _val4);
			}
			break;
		}
		case FuncMode.All:
		{
			flag = true;
			for (int i = 0; i < invocationList.Length; i++)
			{
				flag &= (bool)invocationList[i].DynamicInvoke(_val1, _val2, _val3, _val4);
			}
			break;
		}
		}
		return flag;
	}

	public static bool Execute<T1, T2, T3>(this Func<T1, T2, T3, bool> _func, T1 _val1, T2 _val2, T3 _val3, FuncMode _mode = FuncMode.Any, bool _onNull = false)
	{
		if (_func == null)
		{
			return _onNull;
		}
		bool flag = false;
		Delegate[] invocationList = _func.GetInvocationList();
		switch (_mode)
		{
		case FuncMode.Any:
		{
			flag = false;
			for (int j = 0; j < invocationList.Length; j++)
			{
				flag |= (bool)invocationList[j].DynamicInvoke(_val1, _val2, _val3);
			}
			break;
		}
		case FuncMode.All:
		{
			flag = true;
			for (int i = 0; i < invocationList.Length; i++)
			{
				flag &= (bool)invocationList[i].DynamicInvoke(_val1, _val2, _val3);
			}
			break;
		}
		}
		return flag;
	}

	public static bool Execute<T1, T2>(this Func<T1, T2, bool> _func, T1 _val1, T2 _val2, FuncMode _mode = FuncMode.Any, bool _onNull = false)
	{
		if (_func == null)
		{
			return _onNull;
		}
		bool flag = false;
		Delegate[] invocationList = _func.GetInvocationList();
		switch (_mode)
		{
		case FuncMode.Any:
		{
			flag = false;
			for (int j = 0; j < invocationList.Length; j++)
			{
				flag |= (bool)invocationList[j].DynamicInvoke(_val1, _val2);
			}
			break;
		}
		case FuncMode.All:
		{
			flag = true;
			for (int i = 0; i < invocationList.Length; i++)
			{
				flag &= (bool)invocationList[i].DynamicInvoke(_val1, _val2);
			}
			break;
		}
		}
		return flag;
	}

	public static bool Execute<T1>(this Func<T1, bool> _func, T1 _val1, FuncMode _mode = FuncMode.Any, bool _onNull = false)
	{
		if (_func == null)
		{
			return _onNull;
		}
		bool flag = false;
		Delegate[] invocationList = _func.GetInvocationList();
		switch (_mode)
		{
		case FuncMode.Any:
		{
			flag = false;
			for (int j = 0; j < invocationList.Length; j++)
			{
				flag |= (bool)invocationList[j].DynamicInvoke(_val1);
			}
			break;
		}
		case FuncMode.All:
		{
			flag = true;
			for (int i = 0; i < invocationList.Length; i++)
			{
				flag &= (bool)invocationList[i].DynamicInvoke(_val1);
			}
			break;
		}
		}
		return flag;
	}

	public static bool Execute(this Func<bool> _func, FuncMode _mode = FuncMode.Any, bool _onNull = false)
	{
		if (_func == null)
		{
			return _onNull;
		}
		bool flag = false;
		Delegate[] invocationList = _func.GetInvocationList();
		switch (_mode)
		{
		case FuncMode.Any:
		{
			flag = false;
			for (int j = 0; j < invocationList.Length; j++)
			{
				flag |= (bool)invocationList[j].DynamicInvoke();
			}
			break;
		}
		case FuncMode.All:
		{
			flag = true;
			for (int i = 0; i < invocationList.Length; i++)
			{
				flag &= (bool)invocationList[i].DynamicInvoke();
			}
			break;
		}
		}
		return flag;
	}

	public static Vector2 RandomXY(this Vector2 _vec, float _leftMult = 0f, float _rightMult = 1f)
	{
		return new Vector2(UnityEngine.Random.Range(_vec.x * _leftMult, _vec.x * _rightMult), UnityEngine.Random.Range(_vec.y * _leftMult, _vec.y * _rightMult));
	}

	public static Vector3 RandomXZ(this Vector2 _vec, float _leftMult = 0f, float _rightMult = 1f)
	{
		return new Vector3(UnityEngine.Random.Range(_vec.x * _leftMult, _vec.x * _rightMult), 0f, UnityEngine.Random.Range(_vec.y * _leftMult, _vec.y * _rightMult));
	}

	public static Vector3 RandomXYZ(this Vector3 _vec, float _leftMult = 0f, float _rightMult = 1f)
	{
		return new Vector3(UnityEngine.Random.Range(_vec.x * _leftMult, _vec.x * _rightMult), UnityEngine.Random.Range(_vec.y * _leftMult, _vec.y * _rightMult), UnityEngine.Random.Range(_vec.z * _leftMult, _vec.z * _rightMult));
	}

	public static Vector3 RandomXZ(this Vector3 _vec, float _leftMult = 0f, float _rightMult = 1f)
	{
		return new Vector3(UnityEngine.Random.Range(_vec.x * _leftMult, _vec.x * _rightMult), 0f, UnityEngine.Random.Range(_vec.z * _leftMult, _vec.z * _rightMult));
	}

	public static Vector2 xz(this Vector3 _vec)
	{
		return new Vector2(_vec.x, _vec.z);
	}

	public static Vector3 Round(this Vector3 _vec)
	{
		return new Vector3(Mathf.Round(_vec.x), Mathf.Round(_vec.y), Mathf.Round(_vec.z));
	}

	public static Vector3 Floor(this Vector3 _vec)
	{
		return new Vector3(Mathf.Floor(_vec.x), Mathf.Floor(_vec.y), Mathf.Floor(_vec.z));
	}

	public static Vector3 Ceil(this Vector3 _vec)
	{
		return new Vector3(Mathf.Ceil(_vec.x), Mathf.Ceil(_vec.y), Mathf.Ceil(_vec.z));
	}

	public static Vector3 CeilXZ(this Vector3 _vec)
	{
		return new Vector3(Mathf.Ceil(_vec.x), _vec.y, Mathf.Ceil(_vec.z));
	}

	public static Vector3 SetX(this Vector3 _vec, float _value)
	{
		return new Vector3(_value, _vec.y, _vec.z);
	}

	public static Vector3 SetY(this Vector3 _vec, float _value)
	{
		return new Vector3(_vec.x, _value, _vec.z);
	}

	public static Vector3 SetZ(this Vector3 _vec, float _value)
	{
		return new Vector3(_vec.x, _vec.y, _value);
	}

	public static Vector3 Sign(this Vector3 _vec)
	{
		return new Vector3(Mathf.Sign(_vec.x), Mathf.Sign(_vec.y), Mathf.Sign(_vec.z));
	}

	public static Vector3 Abs(this Vector3 _vec)
	{
		return new Vector3(Mathf.Abs(_vec.x), Mathf.Abs(_vec.y), Mathf.Abs(_vec.z));
	}

	public static Vector3 Lerp(this IList<Vector3> _list, float _position)
	{
		_position = Mathf.Clamp01(_position);
		int num = Mathf.FloorToInt(_position * (float)(_list.Count - 1));
		int index = Math.Min(num + 1, _list.Count - 1);
		_position = _position * (float)(_list.Count - 1) % 1f;
		return Vector3.Lerp(_list[num], _list[index], _position);
	}

	public static Vector3 FlipXZ(this Vector3 _vec)
	{
		return new Vector3(_vec.z, _vec.y, _vec.x);
	}

	public static Vector3 FlipXZ(this Vector3 _vec, bool _doFlip)
	{
		return (!_doFlip) ? _vec : _vec.FlipXZ();
	}

	public static JsonObject Serialize(this Vector3 _vector)
	{
		JsonObject jsonObject = new JsonObject();
		jsonObject["x"] = _vector.x;
		jsonObject["y"] = _vector.y;
		jsonObject["z"] = _vector.z;
		return jsonObject;
	}

	public static JsonObject SerializeXZ(this Vector3 _vector)
	{
		JsonObject jsonObject = new JsonObject();
		jsonObject["x"] = _vector.x;
		jsonObject["z"] = _vector.z;
		return jsonObject;
	}

	public static Vector3 DeserializeAsVector3(this JsonObject _data)
	{
		return new Vector3(_data.Get("x", 0f), _data.Get("y", 0f), _data.Get("z", 0f));
	}

	public static Sprite GetSprite(this Icons _icon)
	{
		return Bubbles.GetSprite(_icon);
	}

	public static EntityDatabase.NewsReport GetLevelupNews(this Player _player)
	{
		return EntityDatabase.GetNews(_player.level);
	}

	public static string Localize(this string _tag)
	{
		return Language.Get(_tag);
	}

	public static string CapitalLocalize(this string _tag)
	{
		StringBuilder stringBuilder = new StringBuilder(Language.Get(_tag));
		if (stringBuilder.Length < 1)
		{
			return string.Empty;
		}
		stringBuilder[0] = char.ToUpper(stringBuilder[0]);
		return stringBuilder.ToString();
	}

	public static WeakReference Checked(this WeakReference _ref)
	{
		return (!_ref.Exists()) ? null : _ref;
	}

	public static bool Exists(this WeakReference _ref)
	{
		return _ref != null && _ref.IsAlive;
	}

	public static T To<T>(this WeakReference _ref)
	{
		return (T)_ref.Target;
	}

	public static int IndexOf<T>(this IList<T> _array, T _value)
	{
		if (_array == null)
		{
			return -1;
		}
		for (int num = _array.Count - 1; num >= 0; num--)
		{
			if (object.Equals(_array[num], _value))
			{
				return num;
			}
		}
		return -1;
	}

	public static int IndexOf<T>(this IList<T> _array, Func<T, bool> _value)
	{
		if (_array == null)
		{
			return -1;
		}
		for (int num = _array.Count - 1; num >= 0; num--)
		{
			if (_value(_array[num]))
			{
				return num;
			}
		}
		return -1;
	}

	public static bool Contains<T>(this IList<T> _array, T _value)
	{
		return IndexOf(_array, _value) >= 0;
	}

	public static bool Contains<T>(this IList<T> _array, IList<T> _values)
	{
		for (int num = _values.Count - 1; num >= 0; num--)
		{
			if (IndexOf(_array, _values[num]) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	public static bool Contains<T>(this IList<T> _array, Func<T, bool> _value)
	{
		if (_array == null)
		{
			return false;
		}
		for (int num = _array.Count - 1; num >= 0; num--)
		{
			if (_value(_array[num]))
			{
				return true;
			}
		}
		return false;
	}

	[NotNull]
	public static IList<T> Except<T>(this IList<T> _list, IList<T> _except)
	{
		IList<T> list = new List<T>();
		foreach (T item in _list)
		{
			if (!_except.Contains(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static TResult Cast<TResult>(this object _obj, TResult _default = default(TResult))
	{
		if (_obj == null)
		{
			return _default;
		}
		if (_obj is TResult)
		{
			return (TResult)_obj;
		}
		try
		{
			IConvertible convertible = _obj as IConvertible;
			if (convertible != null)
			{
				return (TResult)convertible.ToType(typeof(TResult), Format);
			}
			throw new Exception("Inconvertable type");
		}
		catch (Exception)
		{
			if (typeof(TResult).IsEnum)
			{
				try
				{
					string text = _obj as string;
					if (text != null)
					{
						return (TResult)Enum.Parse(typeof(TResult), text);
					}
					return (TResult)Enum.ToObject(typeof(TResult), _obj);
				}
				catch (Exception ex2)
				{
					Exception ex3 = ex2;
				}
			}
		}
		return _default;
	}

	public static object Cast(this object _obj, Type _castType, object _default)
	{
		if (_obj == null)
		{
			return _default;
		}
		if (_castType.IsInstanceOfType(_obj))
		{
			return _obj;
		}
		try
		{
			IConvertible convertible = _obj as IConvertible;
			if (convertible != null)
			{
				return convertible.ToType(_castType, Format);
			}
			throw new Exception("Inconvertable type");
		}
		catch (Exception)
		{
			if (_castType.IsEnum)
			{
				try
				{
					return Enum.ToObject(_castType, _obj);
				}
				catch (Exception ex2)
				{
					Exception ex3 = ex2;
				}
			}
		}
		return _default;
	}

	public static TResult CastNew<TResult>(this object _obj) where TResult : new()
	{
		if (_obj == null)
		{
			return new TResult();
		}
		if (_obj is TResult)
		{
			return (TResult)_obj;
		}
		IConvertible convertible = _obj as IConvertible;
		if (convertible != null)
		{
			try
			{
				return (TResult)convertible.ToType(typeof(TResult), Format);
			}
			catch (Exception)
			{
				return new TResult();
			}
		}
		Debug.LogWarning("Unable to convert from" + _obj.GetType().Name + " to " + typeof(TResult).Name);
		return new TResult();
	}

	public static T DeepClone<T>(this T a)
	{
		using (MemoryStream memoryStream = new MemoryStream())
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(memoryStream, a);
			memoryStream.Position = 0L;
			return (T)binaryFormatter.Deserialize(memoryStream);
		}
	}

	public static Ray MouseRay(this Camera _camera)
	{
		return _camera.ViewportPointToRay(_camera.MouseViewport());
	}

	public static Vector3 MouseViewport(this Camera _camera)
	{
		return new Vector3(Input.mousePosition.x / (float)Screen.width, Input.mousePosition.y / (float)Screen.height);
	}

	public static Vector3 MousePixels(this Camera _camera)
	{
		return Input.mousePosition;
	}

	public static List<EntityData> GetProducerTypes(this ItemData _item)
	{
		List<EntityData> list = new List<EntityData>();
		List<EntityData> producers = EntityDatabase.instance.GetProducers(_item.id);
		if (producers != null)
		{
			list.AddRange(producers);
		}
		EntityData[] droppers = ToolsDropper.GetDroppers(_item);
		list.AddRange(droppers);
		return list;
	}

	public static List<EntityData> GetProducerTypes(this Item _item)
	{
		return _item.Data.GetProducerTypes();
	}

	[NotNull]
	public static List<Producer> GetProducers(this ItemData _item, ProducerType _resultTypes = ProducerType.Everything)
	{
		List<Producer> list = new List<Producer>();
		if ((_resultTypes & ProducerType.Achievement) > (ProducerType)0 && _item.GotTag("TreeDecoration") && Player.Current.Achievements.AchievementBuilding != null)
		{
			list.Add(new Producer(Player.Current.Achievements.AchievementBuilding.gameObject, ProducerType.Achievement));
		}
		if ((_resultTypes & ProducerType.Entity) > (ProducerType)0)
		{
			List<EntityData> prod = EntityDatabase.instance.GetProducers(_item.id);
			if (prod != null)
			{
				foreach (EntityBase entity3 in Player.Current.Entities.GetEntities((EntityBase _e) => prod.Contains(_e.EntityData)))
				{
					GameObject viewGameObject = entity3.ViewGameObject;
					if (viewGameObject != null)
					{
						list.Add(new Producer(viewGameObject, ProducerType.Entity));
					}
				}
			}
		}
		if ((_resultTypes & ProducerType.NPC) > (ProducerType)0)
		{
			List<EntityNPC> entities = Player.Current.Entities.GetEntities<EntityNPC>();
			List<EntityNPC> list2 = entities.FindAll((EntityNPC c) => c.Quest != null && c.Quest.rewards.Contains((QuestReward t) => t.itemID == _item.id));
			foreach (EntityNPC item in list2)
			{
				list.Add(new Producer(item.ViewGameObject, ProducerType.NPC));
			}
		}
		if ((_resultTypes & ProducerType.Port) > (ProducerType)0)
		{
			EntityPort entity = Player.Current.Entities.GetEntity<EntityPort>();
			if ((bool)entity && entity.RequestGenerator.RewardList.SourceList.Contains((TaskData.WeightedItems x) => x.GetItems().Contains((ItemData y) => y.id == _item.id)))
			{
				list.Add(new Producer(entity.ViewGameObject, ProducerType.Port));
			}
		}
		if ((_resultTypes & ProducerType.Camelcade) > (ProducerType)0)
		{
			EntityCamelcadeStation entity2 = Player.Current.Entities.GetEntity<EntityCamelcadeStation>();
			if ((bool)entity2 && entity2.RequestGenerator.RewardList.SourceList.Contains((TaskData.WeightedItems x) => x.GetItems().Contains((ItemData y) => y.id == _item.id)))
			{
				list.Add(new Producer(entity2.ViewGameObject, ProducerType.Camelcade));
			}
		}
		if (ClickerManager.Instance == null || (_resultTypes & ~ProducerType.Entity) == 0)
		{
			return list;
		}
		int[] producer = ClickerManager.Instance.GetProducer(_item.id);
		if ((_resultTypes & ProducerType.Clicker) > (ProducerType)0)
		{
			List<GameObject> groupEntities = ClickerManager.Instance.GetGroupEntities(producer);
			foreach (ItemObject item2 in ItemObject.Items.FindAll((ItemObject t) => t.Item.Data == _item))
			{
				groupEntities.Add(item2.gameObject);
			}
			List<EntityClearable> list3 = Player.Current.Entities.GetEntities<EntityClearable>().FindAll((EntityClearable t) => t.GiveOnClear.Contains((ItemLight i) => i.id == _item.id) || t.SpawnOnClear.Contains((ItemLight i) => i.id == _item.id));
			foreach (EntityClearable item3 in list3)
			{
				groupEntities.Add(item3.ViewGameObject);
			}
			if (groupEntities.Count == 0)
			{
				groupEntities = ClickerManager.Instance.GetGroupEntities(producer, false);
			}
			foreach (GameObject item4 in groupEntities)
			{
				list.Add(new Producer(item4, ProducerType.Clicker));
			}
		}
		return list;
	}

	[NotNull]
	public static List<Producer> GetProducers(this Item _item, ProducerType _resultTypes = ProducerType.Everything)
	{
		return _item.Data.GetProducers(_resultTypes);
	}

	public static void ShowProducerDefault(this ItemData _item, ProducerType _resultTypes = ProducerType.Everything)
	{
		List<Producer> producers = _item.GetProducers(_resultTypes & ~ProducerType.SpawnZone);
		if (producers.Count > 0)
		{
			List<GameObject> list = new List<GameObject>(producers.Count);
			foreach (Producer item in producers)
			{
				list.Add(item.Object);
			}
			GameCamera.instance.ShowObject(GameCamera.instance.FindNearest(list).transform);
			return;
		}
		List<EntityData> producerTypes = _item.GetProducerTypes();
		if (producerTypes.Count > 0)
		{
			ShopWindow.Show(producerTypes[0]);
			return;
		}
		producers = _item.GetProducers(ProducerType.SpawnZone);
		if (producers.Count <= 0)
		{
			return;
		}
		List<GameObject> list2 = new List<GameObject>(producers.Count);
		foreach (Producer item2 in producers)
		{
			list2.Add(item2.Object);
		}
		GameCamera.instance.ShowObject(GameCamera.instance.FindNearest(list2).transform);
	}

	public static void ShowProducerDefault(this Item _item, ProducerType _resultTypes = ProducerType.Everything)
	{
		if (!(_item == null))
		{
			_item.Data.ShowProducerDefault(_resultTypes);
		}
	}

	public static bool CheckFlag(this Enum _enum, Enum _flag)
	{
		return (Convert.ToInt32(_enum) & Convert.ToInt32(_flag)) > 0;
	}

	public static T[] GetCustomAttributes<T>(this ICustomAttributeProvider provider, bool inherit = false) where T : Attribute
	{
		if (provider == null)
		{
			throw new ArgumentNullException("provider");
		}
		T[] array = provider.GetCustomAttributes(typeof(T), inherit) as T[];
		if (array == null)
		{
			return new T[0];
		}
		return array;
	}

	public static T GetFieldValue<T>(this object provider, string fieldName, BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy)
	{
		return GetFieldValue<T>(provider.GetType(), provider, fieldName, bindingAttr);
	}

	private static T GetFieldValue<T>(Type type, object provider, string fieldName, BindingFlags bindingAttr)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		if (fieldName == null)
		{
			throw new ArgumentNullException("fieldName");
		}
		if (fieldName.Length == 0)
		{
			throw new ArgumentException("No field name specified.", "fieldName");
		}
		return (T)type.GetField(fieldName, bindingAttr).GetValue(provider);
	}

	public static string GetPrefabName(this UnityEngine.Object instance)
	{
		return matchPrefabName.Match(instance.name).Value;
	}

	public static T GetPropertyValue<T>(this object provider, string propertyName, BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy, object[] index = null)
	{
		return GetPropertyValue<T>(provider.GetType(), provider, propertyName, bindingAttr, index);
	}

	private static T GetPropertyValue<T>(Type type, object provider, string propertyName, BindingFlags bindingAttr, object[] index)
	{
		if (provider == null)
		{
			throw new ArgumentNullException("provider");
		}
		if (propertyName == null)
		{
			throw new ArgumentNullException("propertyName");
		}
		if (propertyName.Length == 0)
		{
			throw new ArgumentException("No property name specified.", "propertyName");
		}
		return (T)provider.GetType().GetProperty(propertyName, bindingAttr).GetValue(provider, index);
	}

	public static T GetStaticFieldValue<T>(this Type type, string fieldName, BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy)
	{
		return GetFieldValue<T>(type, null, fieldName, bindingAttr);
	}

	public static T GetStaticPropertyValue<T>(this Type type, string propertyName, BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy, object[] index = null)
	{
		return GetPropertyValue<T>(type, null, propertyName, bindingAttr, index);
	}

	public static bool StopCoroutine(this MonoBehaviour _behaviour, ref Coroutine _routine)
	{
		if (_routine == null)
		{
			return false;
		}
		_behaviour.StopCoroutine(_routine);
		_routine = null;
		return true;
	}

	public static void StartCoroutine(this MonoBehaviour _behaviour, IEnumerator _enum, ref Coroutine _routine)
	{
		if (_routine != null)
		{
			_behaviour.StopCoroutine(_routine);
		}
		_routine = _behaviour.StartCoroutineSafe(_enum);
	}
}
