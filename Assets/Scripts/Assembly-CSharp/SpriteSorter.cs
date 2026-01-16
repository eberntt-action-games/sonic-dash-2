using System;
using System.Collections;
using UnityEngine;

public class SpriteSorter : MonoBehaviour
{
	public SpriteRenderer[] Renderers;

	private Coroutine sortingRoutine;

	private void Reset()
	{
		Renderers = GetComponentsInChildren<SpriteRenderer>(true);
		Vector3 fwd = -Camera.main.transform.forward * 1000f;
		Vector3 cameraPos = Camera.main.transform.position;
		Array.Sort(Renderers, (SpriteRenderer l, SpriteRenderer r) => Math.Sign(Vector3.Dot(fwd, l.transform.position - cameraPos) - Vector3.Dot(fwd, r.transform.position - cameraPos)));
		for (int num = Renderers.Length - 1; num >= 0; num--)
		{
			Renderers[num].sortingOrder = num;
		}
	}

	private void OnEnable()
	{
		if (Renderers == null)
		{
			Renderers = GetComponentsInChildren<SpriteRenderer>(true);
		}
		this.StartCoroutine(SortingRoutine(), ref sortingRoutine);
	}

	private void OnDisable()
	{
		this.StopCoroutine(ref sortingRoutine);
	}

	private void OnTransformChildrenChanged()
	{
		Renderers = GetComponentsInChildren<SpriteRenderer>(true);
	}

	private IEnumerator SortingRoutine()
	{
		Vector3 fwd = -Camera.main.transform.forward * 1000f;
		WaitForSeconds waiter = new WaitForSeconds(0.1f);
		OnTransformChildrenChanged();
		while (true)
		{
			yield return waiter;
			Vector3 rootPos = base.transform.position;
			SpriteRenderer[] renderers = Renderers;
			foreach (SpriteRenderer spriteRenderer in renderers)
			{
				spriteRenderer.sortingOrder = Mathf.RoundToInt(Vector3.Dot(fwd, spriteRenderer.transform.position - rootPos));
			}
		}
	}
}
