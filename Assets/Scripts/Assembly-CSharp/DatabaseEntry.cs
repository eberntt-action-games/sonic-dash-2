using System;
using System.Collections.Generic;
using Candlelight;
using Foranj.SDK.Entities;
using UnityEngine;

public abstract class DatabaseEntry : ScriptableObject, IPropertyBackingFieldCompatible, ICloneable
{
	public int id = -1;

	public Sprite icon;

	[SerializeField]
	private Database owner;

	[SerializeField]
	protected bool isChanged = true;

	[SerializeField]
	public List<ComponentSettingsBase> settingsList = new List<ComponentSettingsBase>();

	public Database Owner
	{
		get
		{
			if (owner == null)
			{
				owner = this.FindOfType<Database>();
			}
			return owner;
		}
		set
		{
			owner = value;
		}
	}

	public bool IsChanged
	{
		get
		{
			return isChanged;
		}
	}

	public void SetChanged()
	{
		isChanged = true;
		SettingsList();
	}

	public void SetChangedCategory()
	{
		foreach (DatabaseEntry item in Owner.GetByCategory(GetCategoryID()))
		{
			item.SetChanged();
		}
	}

	public virtual void Init()
	{
	}

	protected void SettingsFree()
	{
		foreach (ComponentSettingsBase settings in settingsList)
		{
			settings.Destroy();
		}
		settingsList.Clear();
	}

	public virtual DatabaseEntry Duplicate(int _newID)
	{
		DatabaseEntry databaseEntry = UnityEngine.Object.Instantiate(this);
		databaseEntry.id = _newID;
		databaseEntry.name = GetType().ToString() + _newID;
		databaseEntry.settingsList = new List<ComponentSettingsBase>();
		foreach (ComponentSettingsBase settings in settingsList)
		{
			iComponentSettings iComponentSettings2 = settings.Owner.DuplicateSettings(settings, databaseEntry);
			databaseEntry.settingsList.Add((ComponentSettingsBase)iComponentSettings2);
		}
		return databaseEntry;
	}

	public void ApplyGlobals()
	{
		GUI.changed = true;
		foreach (iComponent item in ComponentList())
		{
			item.GetDefaults(GetCategoryKey()).OnGUIChanged();
		}
	}

	public List<ComponentSettingsBase> SettingsList()
	{
		if (!isChanged)
		{
			return settingsList;
		}
		List<ScriptableObject> list = ComponentList();
		if (list == null)
		{
			return settingsList;
		}
		for (int num = settingsList.Count - 1; num >= 0; num--)
		{
			ComponentSettingsBase setting = settingsList[num];
			if (setting == null || list.Find((ScriptableObject t) => ((iComponent)t).NameShort() == setting.Owner.NameShort()) == null)
			{
				if (setting != null)
				{
					setting.Destroy();
				}
				settingsList.RemoveAt(num);
			}
		}
		foreach (iComponent comp in list)
		{
			ComponentSettingsBase componentSettingsBase = settingsList.Find((ComponentSettingsBase t) => t.Owner.NameShort() == comp.NameShort());
			if (!(componentSettingsBase != null))
			{
				componentSettingsBase = (ComponentSettingsBase)comp.MakeSettings(this, Owner, GetCategoryKey());
				settingsList.Add(componentSettingsBase);
			}
		}
		isChanged = false;
		this.SetDirtySafe();
		return settingsList;
	}

	protected virtual void OnDestroy()
	{
		SettingsFree();
	}

	public ComponentSettingsBase GetSettings(iComponent _component)
	{
		return settingsList.Find((ComponentSettingsBase t) => t.Owner.NameShort() == _component.NameShort());
	}

	public TSettingsType GetSettings<TSettingsType>() where TSettingsType : ComponentSettingsBase
	{
		return (TSettingsType)settingsList.Find((ComponentSettingsBase t) => t.GetType() == typeof(TSettingsType));
	}

	public abstract List<ScriptableObject> ComponentList();

	public abstract string GetCategoryKey();

	public abstract byte GetCategoryID();

	public abstract void SetCategory(byte _categoryID);

	public object Clone()
	{
		return this;
	}

	public override int GetHashCode()
	{
		return id.GetHashCode();
	}

	public int GetSerializedPropertiesHash()
	{
		return GetHashCode();
	}
}
