using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class SortingGroupSorter : MonoBehaviour
{
	private Coroutine sortingRoutine;

	private List<SortingGroup> childGroups = new List<SortingGroup>();

	private void OnEnable()
	{
		this.StartCoroutine(SortingRoutine(), ref sortingRoutine);
	}

	private void OnDisable()
	{
		this.StopCoroutine(ref sortingRoutine);
	}

	private void OnTransformChildrenChanged()
	{
		childGroups.Clear();
		foreach (Transform item in base.transform)
		{
			SortingGroup componentInChildren = item.GetComponentInChildren<SortingGroup>();
			if (componentInChildren != null)
			{
				childGroups.Add(componentInChildren);
			}
		}
		SortingGroup component = GetComponent<SortingGroup>();
		if (childGroups.Count == 0 != (component == null))
		{
			if (component == null)
			{
				base.gameObject.AddComponent<SortingGroup>();
			}
			else
			{
				Object.Destroy(component);
			}
		}
	}

	private IEnumerator SortingRoutine()
	{
		yield return null;
		Vector3 fwd = -Camera.main.transform.forward * 1000f;
		WaitForSeconds waiter = new WaitForSeconds(0.5f);
		OnTransformChildrenChanged();
		if (childGroups == null)
		{
			sortingRoutine = null;
			yield break;
		}
		while (true)
		{
			yield return waiter;
			foreach (SortingGroup childGroup in childGroups)
			{
				childGroup.sortingOrder = Mathf.RoundToInt(Vector3.Dot(fwd, childGroup.transform.localPosition));
			}
		}
	}
}
