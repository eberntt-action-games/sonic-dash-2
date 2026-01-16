using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class DynamicTarget : MonoBehaviour
{
	public StringHashed Name = "testTarget";

	public static List<DynamicTarget> Existing = new List<DynamicTarget>();

	private static Dictionary<string, List<DynamicTarget>> Links = new Dictionary<string, List<DynamicTarget>>();

	public static event Action<DynamicTarget> OnEnabled;

	public static event Action<DynamicTarget> OnDisabled;

	public event Action<DynamicTarget> OnThisEnabled;

	public event Action<DynamicTarget> OnThisDisabled;

	[CanBeNull]
	public static List<DynamicTarget> Find(string _name)
	{
		List<DynamicTarget> value;
		return (!Links.TryGetValue(_name, out value)) ? null : value;
	}

	private void OnEnable()
	{
		Existing.Add(this);
		DynamicTarget.OnEnabled.Execute(this);
		this.OnThisEnabled.Execute(this);
		List<DynamicTarget> orNew = Links.GetOrNew(Name);
		orNew.Add(this);
	}

	private void OnDisable()
	{
		Existing.Remove(this);
		DynamicTarget.OnDisabled.Execute(this);
		this.OnThisDisabled.Execute(this);
		List<DynamicTarget> orNew = Links.GetOrNew(Name);
		orNew.Remove(this);
	}
}
