using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class ScriptInfo
{
	private static Dictionary<Type, ScriptInfo> scriptSearchIndexer = new Dictionary<Type, ScriptInfo>();

	public Type BaseClass;

	public List<Type> Subtypes;

	public GUIContent[] Names;

	public Type this[int _i]
	{
		get
		{
			if (_i < 0 || _i >= Subtypes.Count)
			{
				return null;
			}
			return Subtypes[_i];
		}
	}

	private ScriptInfo(Type _baseClass, bool _includeBase, bool _includeNull)
	{
		ScriptInfo scriptInfo = this;
		BaseClass = _baseClass;
		Type[] types = Assembly.GetAssembly(_baseClass).GetTypes();
		Subtypes = new List<Type>();
		Type[] array = types;
		foreach (Type type in array)
		{
			if (_baseClass.IsAssignableFrom(type) && !type.ContainsGenericParameters && !type.IsAbstract)
			{
				Subtypes.Add(type);
			}
		}
		if (_includeNull)
		{
			Subtypes.Insert(0, null);
		}
		if (!_includeBase)
		{
			Subtypes.Remove(_baseClass);
		}
		Subtypes.Sort(delegate(Type _type, Type _type1)
		{
			if (_type == null)
			{
				return -1;
			}
			return (_type1 == null) ? 1 : string.Compare(scriptInfo.GetFullPath(_type, _baseClass, string.Empty), scriptInfo.GetFullPath(_type1, _baseClass, string.Empty));
		});
		Names = new GUIContent[Subtypes.Count];
		for (int num = Subtypes.Count - 1; num >= 0; num--)
		{
			if (Subtypes[num] != null)
			{
				Names[num] = new GUIContent(GetFullPath(Subtypes[num], _baseClass, string.Empty));
			}
			else
			{
				Names[num] = new GUIContent("noone");
			}
		}
	}

	private string GetFullPath(Type _type, Type _baseClass, string _previousPath = "")
	{
		if (_type.BaseType == typeof(object) || _type.BaseType == _baseClass || _type == _baseClass)
		{
			return (!(_previousPath != string.Empty)) ? _type.Name : (_type.Name + "/" + _previousPath);
		}
		return GetFullPath(_type.BaseType, _baseClass, (!(_previousPath != string.Empty)) ? _type.Name : (_type.Name + "/" + _previousPath));
	}

	public int FindIndex(Type _targetClass)
	{
		return Subtypes.IndexOf(_targetClass);
	}

	public static ScriptInfo Get(Type _baseClass, bool includeBase)
	{
		if (scriptSearchIndexer.ContainsKey(_baseClass))
		{
			return scriptSearchIndexer[_baseClass];
		}
		ScriptInfo scriptInfo = new ScriptInfo(_baseClass, includeBase, true);
		scriptSearchIndexer.Add(_baseClass, scriptInfo);
		return scriptInfo;
	}

	public static ScriptInfo GetOnce(Type _baseClass, bool includeBase, bool includeNull)
	{
		return new ScriptInfo(_baseClass, includeBase, includeNull);
	}
}
