using System;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using JetBrains.Annotations;
using UnityEngine;

public class ComponentFilterSettings : ComponentSettingsBase
{
	[Serializable]
	protected class FilterWithData
	{
		public FilterBase Filter;

		public FilterGlobalData Global;

		public FilterWithData(FilterBase _filter, FilterGlobalData _data)
		{
			Filter = _filter;
			Global = _data;
		}
	}

	[SerializeField]
	[SettingCategoryGlobal]
	protected List<FilterWithData> CurrentFilters = new List<FilterWithData>();

	[SerializeField]
	protected List<FilterLocalData> FilterDataLocal = new List<FilterLocalData>();

	protected List<FilterBase> Filters
	{
		get
		{
			return OwnerCast.Filters;
		}
	}

	protected ComponentFilter OwnerCast
	{
		get
		{
			return (ComponentFilter)base.Owner;
		}
	}

	public override bool AllowUniqueSettings
	{
		get
		{
			return false;
		}
	}

	private void OnDestroy()
	{
		foreach (FilterLocalData item in FilterDataLocal)
		{
			item.Destroy();
		}
		if (!object.ReferenceEquals(this, base.Owner.GetDefaults(GetCategory())))
		{
			return;
		}
		foreach (FilterWithData currentFilter in CurrentFilters)
		{
			currentFilter.Global.Destroy();
		}
	}

	[CanBeNull]
	public TFilterSettings GetGlobal<TFilterSettings>() where TFilterSettings : FilterGlobalData
	{
		foreach (FilterWithData currentFilter in CurrentFilters)
		{
			TFilterSettings val = currentFilter.Global as TFilterSettings;
			if (val != null)
			{
				return val;
			}
		}
		return (TFilterSettings)null;
	}

	[CanBeNull]
	public TFilterData GetValue<TFilterData>() where TFilterData : FilterLocalData
	{
		foreach (FilterLocalData item in FilterDataLocal)
		{
			TFilterData val = item as TFilterData;
			if (val != null)
			{
				return val;
			}
		}
		return (TFilterData)null;
	}

	public FilterLocalData[] GetValues()
	{
		return FilterDataLocal.ToArray();
	}

	public FilterGlobalData[] GetGlobals()
	{
		FilterGlobalData[] array = new FilterGlobalData[CurrentFilters.Count];
		for (int num = CurrentFilters.Count - 1; num >= 0; num--)
		{
			array[num] = CurrentFilters[num].Global;
		}
		return array;
	}

	private int FindLocalIndex(FilterBase _filter)
	{
		for (int num = FilterDataLocal.Count - 1; num >= 0; num--)
		{
			FilterLocalData filterLocalData = FilterDataLocal[num];
			if (filterLocalData == null)
			{
				FilterDataLocal.RemoveAt(num);
			}
			else if (FilterDataLocal[num].Owner == _filter)
			{
				return num;
			}
		}
		return -1;
	}
}
