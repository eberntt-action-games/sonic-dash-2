using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GUIList : MonoBehaviour, IEnumerable<GUIItem>, IEnumerable
{
	[SerializeField]
	private Transform prefab;

	public List<GUIItem> entries = new List<GUIItem>();

	public Transform grid;

	public GUIItem this[int index]
	{
		get
		{
			return entries[index];
		}
	}

	public int count
	{
		get
		{
			return entries.Count;
		}
	}

	public void RefreshList(int amount)
	{
		ActivateAvailableObjects(amount);
		if (entries.Count < amount)
		{
			int num = amount - entries.Count;
			for (int i = 0; i < num; i++)
			{
				AddItemObject();
			}
		}
	}

	private void ActivateAvailableObjects(int amount)
	{
		if (entries.Count < amount)
		{
			amount = entries.Count;
		}
		for (int i = 0; i < amount; i++)
		{
			entries[i].gameObject.SetActive(true);
		}
		for (int j = amount; j < entries.Count; j++)
		{
			if (entries[j] != null)
			{
				entries[j].gameObject.SetActive(false);
			}
		}
	}

	private GUIItem AddItemObject(bool gameObjActive = true)
	{
		Transform transform = UnityEngine.Object.Instantiate(prefab);
		transform.SetParent(base.transform);
		transform.localScale = Vector3.one;
		transform.localPosition = Vector3.zero;
		GUIItem component = transform.gameObject.GetComponent<GUIItem>();
		component.index = entries.Count;
		component.gameObject.SetActive(gameObjActive);
		entries.Add(component);
		return component;
	}

	public GUIItem GetItem(Predicate<GUIItem> _customCondition = null, bool _createIfNotExists = true)
	{
		GUIItem gUIItem = ((_customCondition != null) ? entries.Find(_customCondition) : entries.Find((GUIItem e) => !e.gameObject.activeSelf));
		if (gUIItem == null)
		{
			if (_createIfNotExists)
			{
				gUIItem = AddItemObject();
			}
		}
		else
		{
			gUIItem.transform.SetSiblingIndex(gUIItem.transform.parent.childCount - 1);
			gUIItem.gameObject.SetActive(true);
		}
		return gUIItem;
	}

	public T GetItem<T>(Predicate<GUIItem> _customCondition = null, bool _createIfNotExists = true) where T : GUIItem
	{
		return (T)GetItem(_customCondition, _createIfNotExists);
	}

	public GUIItem getHiddenElement(int pNo, bool gameObjActive = true)
	{
		GUIItem gUIItem = entries[pNo];
		gUIItem.gameObject.SetActive(gameObjActive);
		return gUIItem;
	}

	public GUIItem getElement(int pNo, bool gameObjActive = true)
	{
		if (entries.Count > pNo)
		{
			return getHiddenElement(pNo, gameObjActive);
		}
		return AddItemObject(gameObjActive);
	}

	public void Clear(int amount = 0)
	{
		if ((amount > 0) & (entries.Count <= 0))
		{
			amount = 0;
		}
		ActivateAvailableObjects(amount);
	}

	public IEnumerator<GUIItem> GetEnumerator()
	{
		if (entries.Count == 0)
		{
			yield break;
		}
		for (int i = 0; i < entries.Count; i++)
		{
			if (entries[i].gameObject.activeSelf)
			{
				yield return entries[i];
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
