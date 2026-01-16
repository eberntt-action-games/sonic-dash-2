using System;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using UnityEngine;

public class DBComponentManager : ScriptableObject
{
	[Serializable]
	public class ComponentLink
	{
		[SerializeField]
		private Type componentType;

		public ScriptableObject Component;

		public Type ComponentType
		{
			get
			{
				if (componentType == null)
				{
					componentType = Component.GetType();
				}
				return componentType;
			}
			set
			{
				componentType = value;
			}
		}

		public ComponentLink(ScriptableObject _owner, Type _componentType)
		{
			ComponentType = _componentType;
			Component = ScriptableObject.CreateInstance(_componentType);
			Component.hideFlags = HideFlags.HideInHierarchy;
			iComponent iComponent2 = (iComponent)Component;
			Component.name = iComponent2.NameShort();
			Component.SetDirtySafe();
			Debug.Log("Component " + iComponent2.NameFull() + " created.");
			Component.AddObjectToAsset(_owner);
			iComponent2.OnCreate();
		}

		public void Destroy()
		{
			Debug.Log("Component " + ((iComponent)Component).NameFull() + " destroyed.");
			UnityEngine.Object.DestroyImmediate(Component, true);
		}
	}

	[SerializeField]
	private List<ComponentLink> _components = new List<ComponentLink>();

	private DBComponentManager()
	{
	}

	public static DBComponentManager Create(Database _db)
	{
		DBComponentManager dBComponentManager = ScriptableObject.CreateInstance<DBComponentManager>();
		dBComponentManager.name = "components";
		dBComponentManager.hideFlags = HideFlags.HideInHierarchy;
		dBComponentManager.AddObjectToAsset(_db);
		return dBComponentManager;
	}

	public iComponent AddComponent(Type _type)
	{
		ComponentLink componentLink = _GetComponent(_type);
		if (componentLink != null)
		{
			Debug.LogWarning("Component " + componentLink.ComponentType.Name + " do already exist.");
			return (iComponent)componentLink.Component;
		}
		ComponentLink componentLink2 = new ComponentLink(this, _type);
		_components.Add(componentLink2);
		this.SetDirtySafe();
		return (iComponent)componentLink2.Component;
	}

	public void RemoveComponent<TComp>() where TComp : iComponent
	{
		RemoveComponent(_GetComponent<TComp>());
	}

	public void RemoveComponent(iComponent _component)
	{
		RemoveComponent(_GetComponent(_component));
	}

	public void RemoveComponent(ComponentLink _component)
	{
		if (_component != null)
		{
			_component.Destroy();
			_components.Remove(_component);
			this.SetDirtySafe();
		}
	}

	private ComponentLink _GetComponent(iComponent _component)
	{
		return _components.Find((ComponentLink t) => t.Component == _component);
	}

	private ComponentLink _GetComponent(Type _componentType)
	{
		return _components.Find((ComponentLink t) => t.ComponentType == _componentType);
	}

	private ComponentLink _GetComponent<TComp>() where TComp : iComponent
	{
		return _components.Find((ComponentLink t) => t.Component.GetType() == typeof(TComp));
	}

	public void CheckSelector(List<ScriptableObject> _selected)
	{
		for (int i = 0; i < _selected.Count; i++)
		{
			ScriptableObject comp = _selected[i];
			if (_components.Find((ComponentLink t) => t.Component == comp) == null || comp == null)
			{
				_selected.RemoveAt(i--);
			}
		}
	}

	public List<iComponent> GetComponents()
	{
		List<iComponent> list = new List<iComponent>();
		foreach (ComponentLink component in _components)
		{
			list.Add((iComponent)component.Component);
		}
		return list;
	}

	public TComp GetComponent<TComp>() where TComp : ScriptableObject, iComponent
	{
		ComponentLink componentLink = _GetComponent<TComp>();
		return (componentLink == null) ? ((TComp)null) : ((TComp)componentLink.Component);
	}

	public iComponent RequestComponent(Type _type)
	{
		ComponentLink componentLink = _GetComponent(_type);
		if (componentLink == null)
		{
			return AddComponent(_type);
		}
		return (iComponent)componentLink.Component;
	}
}
