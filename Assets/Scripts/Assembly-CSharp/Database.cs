using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public abstract class Database : ScriptableObject
{
	private static Dictionary<Type, Database> instances = new Dictionary<Type, Database>();

	[SerializeField]
	protected DatabaseEntry[] sortedEntries = new DatabaseEntry[0];

	public List<DatabaseEntry> entries = new List<DatabaseEntry>();

	[SerializeField]
	private DBComponentManager _components;

	[SerializeField]
	protected int _maxID = -1;

	public DBComponentManager Components
	{
		get
		{
			if (_components == null)
			{
				_components = DBComponentManager.Create(this);
				this.SetDirtySafe();
			}
			return _components;
		}
	}

	public DatabaseEntry this[int id]
	{
		get
		{
			if (sortedEntries.IsInRange(id))
			{
				return sortedEntries[id];
			}
			return entries.Find((DatabaseEntry t) => t.id == id);
		}
	}

	public int count
	{
		get
		{
			return entries.Count;
		}
	}

	public int maxID
	{
		get
		{
			if (_maxID >= 0)
			{
				return _maxID;
			}
			_maxID = FindMaxID();
			return _maxID;
		}
	}

	public Database()
	{
		instances.Replace(GetType(), this);
	}

	public static T GetFirstInstance<T>() where T : Database
	{
		return (T)instances.GetOrDefault(typeof(T));
	}

	public DatabaseEntry First()
	{
		return (entries.Count <= 0) ? null : entries[0];
	}

	protected int FindMaxID()
	{
		int num = 0;
		foreach (DatabaseEntry entry in entries)
		{
			if (entry.id > num)
			{
				num = entry.id;
			}
		}
		return num;
	}

	public override int GetHashCode()
	{
		int hashCode = base.GetHashCode();
		return hashCode + maxID * count;
	}

	public abstract string GetCategory(byte _index);

	public List<DatabaseEntry> GetByCategory(byte _categoryIndex)
	{
		string cat = GetCategory(_categoryIndex);
		return entries.FindAll((DatabaseEntry e) => e.GetCategoryKey() == cat);
	}
}
