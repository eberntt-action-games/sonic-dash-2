using System.Collections.Generic;
using UnityEngine;

public abstract class Filter<TGlobal, TLocal> : FilterBase where TGlobal : FilterGlobalData where TLocal : FilterLocalData
{
	[SerializeField]
	private List<TGlobal> globals = new List<TGlobal>();

	[SerializeField]
	private List<TLocal> locals = new List<TLocal>();

	public static TLocal GetLocals(DatabaseEntry _data)
	{
		ComponentFilterSettings settings = _data.GetSettings<ComponentFilterSettings>();
		if (settings == null)
		{
			return (TLocal)null;
		}
		return settings.GetValue<TLocal>();
	}

	public static TGlobal GetGlobals(DatabaseEntry _data)
	{
		ComponentFilterSettings settings = _data.GetSettings<ComponentFilterSettings>();
		if (settings == null)
		{
			return (TGlobal)null;
		}
		return settings.GetGlobal<TGlobal>();
	}

	private TGlobal CreateGlobal()
	{
		if (typeof(TGlobal) == typeof(FilterGlobalData))
		{
			return (TGlobal)null;
		}
		TGlobal val = ScriptableObject.CreateInstance<TGlobal>();
		if (val == null)
		{
			Debug.LogError("Unable to create global filter data");
			return (TGlobal)null;
		}
		Debug.Log("New global filter data");
		val.name = "FGData_" + typeof(TGlobal).Name;
		val.hideFlags = HideFlags.HideInHierarchy;
		val.AddObjectToAsset(this);
		globals.Add(val);
		val.Init(this);
		return val;
	}

	private TLocal CreateLocal()
	{
		TLocal val = ScriptableObject.CreateInstance<TLocal>();
		if (val == null)
		{
			Debug.LogError("Unable to create local filter data");
			return (TLocal)null;
		}
		Debug.Log("New local filter data");
		val.name = "FLData_" + typeof(TLocal).Name;
		val.hideFlags = HideFlags.HideInHierarchy;
		val.AddObjectToAsset(this);
		locals.Add(val);
		val.Init(this);
		return val;
	}

	private void DestroyGlobal(TGlobal _data)
	{
		globals.Remove(_data);
		Object.DestroyImmediate(_data, true);
		Debug.Log("Destroying global filter data");
	}

	private void DestroyLocal(TLocal _data)
	{
		locals.Remove(_data);
		Object.DestroyImmediate(_data, true);
		Debug.Log("Destroying local filter data");
	}

	public void Destroy()
	{
		Object.DestroyImmediate(this, true);
		Debug.Log("Destroying filter");
	}

	private void OnDestroy()
	{
		for (int i = 0; i < globals.Count; i++)
		{
			DestroyGlobal(globals[0]);
		}
		for (int j = 0; j < locals.Count; j++)
		{
			DestroyLocal(locals[0]);
		}
	}

	public override void Destroy(ScriptableObject _object)
	{
		if (!(_object == null))
		{
			if (_object is TGlobal)
			{
				DestroyGlobal((TGlobal)_object);
				return;
			}
			if (_object is TLocal)
			{
				DestroyLocal((TLocal)_object);
				return;
			}
			Object.DestroyImmediate(_object, true);
			Debug.LogError("Trying to delete unknown filter data.");
		}
	}
}
