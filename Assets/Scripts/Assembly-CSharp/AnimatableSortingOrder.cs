using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
public class AnimatableSortingOrder : MonoBehaviour
{
	private Renderer sr;

	private SortingGroup sg;

	[Tooltip("Слой")]
	public float sortingLayer;

	private static WaitForSeconds waiter = new WaitForSeconds(0.08f);

	private void Awake()
	{
		sr = GetComponent<Renderer>();
		sg = GetComponent<SortingGroup>();
		if (sr != null)
		{
			sortingLayer = sr.sortingOrder;
		}
		if (sg != null)
		{
			sortingLayer = sg.sortingOrder;
		}
	}

	private void OnEnable()
	{
		if (Application.isPlaying)
		{
			StopAllCoroutines();
			if (sr != null)
			{
				StartCoroutine(SpriteSorter());
			}
			if (sg != null)
			{
				StartCoroutine(GroupSorter());
			}
		}
	}

	private IEnumerator SpriteSorter()
	{
		while (true)
		{
			int layer = (int)sortingLayer;
			sr.sortingOrder = layer;
			yield return waiter;
		}
	}

	private IEnumerator GroupSorter()
	{
		while (true)
		{
			int layer = (int)sortingLayer;
			sg.sortingOrder = layer;
			yield return waiter;
		}
	}
}
