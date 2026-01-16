using System.Collections.Generic;
using UnityEngine;

public static class EditorTools
{
	public static void SetDirtySafe(this ScriptableObject _obj)
	{
	}

	public static void AddObjectToAsset(this ScriptableObject _source, ScriptableObject _dest)
	{
	}

	public static T FindOfType<T>(this ScriptableObject _obj) where T : ScriptableObject
	{
		return (T)null;
	}

	public static IEnumerable<Object> FindOfTypeAll<T>(this ScriptableObject _obj) where T : ScriptableObject
	{
		return null;
	}
}
