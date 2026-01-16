using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GUIElement<TElementType> : GUIElementBase where TElementType : GUIElement<TElementType>
{
	public static readonly Dictionary<Type, TElementType> Existing = new Dictionary<Type, TElementType>();

	public static readonly List<TElementType> Opened = new List<TElementType>();

	public static event Action<TElementType> OnOpened;

	public static event Action<TElementType> OnClosed;

	public static void InitElements(MonoBehaviour _parent)
	{
		_parent.StartCoroutine(Initor(_parent));
	}

	private static IEnumerator Initor(MonoBehaviour _parent)
	{
		TElementType[] children = _parent.GetComponentsInChildren<TElementType>(true);
		TElementType[] array = children;
		for (int i = 0; i < array.Length; i++)
		{
			TElementType value = array[i];
			Type type = value.GetType();
			Existing.Add(type, value);
			value.Initialize();
			value.gameObject.SetActive(true);
		}
		yield return null;
		TElementType[] array2 = children;
		for (int j = 0; j < array2.Length; j++)
		{
			TElementType item = array2[j];
			if (!Opened.Contains(item))
			{
				item.gameObject.SetActive(false);
			}
		}
	}

	public static T GetElement<T>() where T : TElementType
	{
		return (T)GetElement(typeof(T));
	}

	public static TElementType GetElement(Type _type)
	{
		TElementType value;
		if (!Existing.TryGetValue(_type, out value))
		{
			Debug.LogError("GUI Element of type " + _type.Name + " not found!");
		}
		return value;
	}

	protected virtual void Initialize()
	{
	}

	protected void MarkOpened()
	{
		AddOpened();
		CallOpened();
	}

	protected void MarkClosed()
	{
		AddClosed();
		CallClosed();
	}

	protected bool AddOpened()
	{
		TElementType item = (TElementType)this;
		if (!Opened.Contains(item))
		{
			Opened.Add(item);
			return true;
		}
		return false;
	}

	protected bool AddClosed()
	{
		TElementType item = (TElementType)this;
		if (Opened.Remove(item))
		{
			return true;
		}
		return false;
	}

	protected void CallOpened()
	{
		TElementType a = (TElementType)this;
		onThisOpened.Execute();
		GUIElement<TElementType>.OnOpened.Execute(a);
	}

	protected void CallClosed()
	{
		TElementType a = (TElementType)this;
		onThisClosed.Execute();
		GUIElement<TElementType>.OnClosed.Execute(a);
	}
}
