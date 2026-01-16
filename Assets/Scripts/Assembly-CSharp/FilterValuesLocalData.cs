using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FilterValuesLocalData : FilterLocalData, ISerializationCallbackReceiver
{
	[Serializable]
	private class Reference
	{
		public FilterValuesGlobalData.ValueType Type;

		public string Key;

		public byte Pos;

		public Reference(FilterValuesGlobalData.ValueType _type, string _key, int _pos)
		{
			Type = _type;
			Key = _key;
			Pos = (byte)_pos;
		}
	}

	[SerializeField]
	private List<int> ints;

	[SerializeField]
	private List<string> strings;

	[SerializeField]
	private List<bool> bools;

	[SerializeField]
	private List<float> floats;

	[SerializeField]
	private List<UnityEngine.Object> objects;

	[SerializeField]
	private Reference[] refs;

	public List<FilterValuesGlobalData.ValueSetting> ValueNames = new List<FilterValuesGlobalData.ValueSetting>();

	private List<FilterValuesGlobalData.ValueSetting>[] _valueNameList;

	private Dictionary<string, object> ValuesDict = new Dictionary<string, object>();

	public List<FilterValuesGlobalData.ValueSetting>[] ValueNameList
	{
		get
		{
			if (_valueNameList == null)
			{
				_valueNameList = new List<FilterValuesGlobalData.ValueSetting>[2]
				{
					((FilterValuesGlobalData)Globals).ValueNames,
					ValueNames
				};
			}
			return _valueNameList;
		}
	}

	public T GetValue<T>(string _key, T _default = default(T))
	{
		if (ValuesDict.ContainsKey(_key))
		{
			return ValuesDict[_key].Cast(_default);
		}
		return _default;
	}

	public void SetValue<T>(string _key, T _value)
	{
		ValuesDict.Replace(_key, _value);
	}

	public void RemoveValue(string _key)
	{
		ValuesDict.Remove(_key);
	}

	public List<object> GetValues()
	{
		List<object> list = new List<object>();
		List<FilterValuesGlobalData.ValueSetting>[] valueNameList = ValueNameList;
		foreach (List<FilterValuesGlobalData.ValueSetting> list2 in valueNameList)
		{
			foreach (FilterValuesGlobalData.ValueSetting item in list2)
			{
				list.Add(GetValue(item.Name, item.Default));
			}
		}
		return list;
	}

	public void SetValues(List<object> _list)
	{
		ValuesDict.Clear();
		int num = 0;
		List<FilterValuesGlobalData.ValueSetting>[] valueNameList = ValueNameList;
		foreach (List<FilterValuesGlobalData.ValueSetting> list in valueNameList)
		{
			foreach (FilterValuesGlobalData.ValueSetting item in list)
			{
				ValuesDict.Add(item.Name, _list[num++]);
			}
		}
	}

	private IList GetList(FilterValuesGlobalData.ValueType _type)
	{
		IList list = null;
		switch (_type)
		{
		case FilterValuesGlobalData.ValueType.Bool:
			return bools;
		case FilterValuesGlobalData.ValueType.Int:
			return ints;
		case FilterValuesGlobalData.ValueType.Float:
			return floats;
		case FilterValuesGlobalData.ValueType.String:
			return strings;
		default:
			return objects;
		}
	}

	private void Serialize()
	{
		(ints ?? (ints = new List<int>())).Clear();
		(strings ?? (strings = new List<string>())).Clear();
		(objects ?? (objects = new List<UnityEngine.Object>())).Clear();
		(bools ?? (bools = new List<bool>())).Clear();
		(floats ?? (floats = new List<float>())).Clear();
		FilterValuesGlobalData filterValuesGlobalData = (FilterValuesGlobalData)Globals;
		refs = new Reference[filterValuesGlobalData.ValueNames.Count + ValueNames.Count];
		int num = -1;
		List<FilterValuesGlobalData.ValueSetting>[] valueNameList = ValueNameList;
		foreach (List<FilterValuesGlobalData.ValueSetting> list in valueNameList)
		{
			foreach (FilterValuesGlobalData.ValueSetting item in list)
			{
				num++;
				object obj = item.Default;
				object value = GetValue(item.Name, obj);
				if (value != obj)
				{
					IList list2 = GetList(item.Type);
					if (list2 != null)
					{
						refs[num] = new Reference(item.Type, item.Name, list2.Count);
						list2.Add(value);
					}
				}
			}
		}
	}

	private void Deserialize()
	{
		if (refs == null || refs.Length == 0)
		{
			return;
		}
		ValuesDict = new Dictionary<string, object>(refs.Length);
		for (int num = refs.Length - 1; num >= 0; num--)
		{
			Reference reference = refs[num];
			if (!string.IsNullOrEmpty(reference.Key))
			{
				IList list = GetList(reference.Type);
				if (list != null && list.Count > reference.Pos)
				{
					ValuesDict.Add(reference.Key, list[reference.Pos]);
				}
			}
		}
		refs = null;
	}

	public void OnBeforeSerialize()
	{
		Serialize();
	}

	public void OnAfterDeserialize()
	{
		Deserialize();
	}
}
