using System.Collections.Generic;
using Foranj.SDK.Entities;
using UnityEngine;

[ExecuteInEditMode]
public class ComponentFilter : ComponentBase<ComponentFilterSettings, ComponentFilterData>
{
	public List<FilterBase> Filters = new List<FilterBase>();

	public GUIContent[] FilterNames = new GUIContent[0];

	public override string NameShort()
	{
		return "FLT";
	}

	public override string NameFull()
	{
		return "Filter";
	}

	private void OnEnable()
	{
	}
}
