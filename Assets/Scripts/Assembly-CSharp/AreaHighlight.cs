using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class AreaHighlight : TiledAreaBase
{
	public static AreaHighlight instance;

	private Mesh[] areaMeshesSorted;

	private List<Mesh> areaMeshes;

	private Area currentlyApplied;

	private const int cacheSize = 5;

	protected override void Awake()
	{
		base.Awake();
		instance = this;
		Area.OnGlobalUnlocked += ClearCache;
		Init();
	}

	public void Init()
	{
		if (areaMeshes == null)
		{
			areaMeshesSorted = new Mesh[AreaManager.instance.MaxID + 1];
			areaMeshes = new List<Mesh>(areaMeshesSorted.Length);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		instance = null;
		Area.OnGlobalUnlocked -= ClearCache;
		foreach (Mesh areaMesh in areaMeshes)
		{
			TiledGrid.DestroyObject(areaMesh);
		}
		areaMeshes.Clear();
	}

	private void ClearCache(Area _area, bool _b)
	{
		if (_b)
		{
			ClearCache(_area.Index);
		}
	}

	private void ClearCache(int _areaIndex)
	{
		Mesh mesh = areaMeshesSorted.Get(_areaIndex);
		if (mesh != null)
		{
			Debug.Log("Cleared cache: " + mesh);
			TiledGrid.DestroyObject(mesh);
			areaMeshesSorted[_areaIndex] = null;
			areaMeshes.Remove(mesh);
		}
	}

	private void ClearCache(Mesh _mesh)
	{
		if (_mesh == null)
		{
			return;
		}
		Debug.Log("Cleared cache: " + _mesh);
		TiledGrid.DestroyObject(_mesh);
		if (areaMeshes.Remove(_mesh))
		{
			int num = areaMeshesSorted.IndexOf(_mesh);
			if (num >= 0)
			{
				areaMeshesSorted[num] = null;
			}
		}
	}

	public void ShowHighlight(Area _area)
	{
		if (_area == null)
		{
			HideHighlight();
			return;
		}
		Mesh mesh = areaMeshesSorted.Get(_area.Index);
		if (mesh != null)
		{
			currentlyApplied = null;
			StopAllCoroutines();
			SwitchMeshes(mesh);
		}
		else
		{
			currentlyApplied = _area;
			ApplySoft(_area.Nodes);
		}
	}

	public void ShowHighlight(List<GridNode> _nodes)
	{
		if (_nodes != null)
		{
			currentlyApplied = null;
			ApplySoft(_nodes);
		}
	}

	protected override void MeshCalculated(Mesh _mesh)
	{
		if (currentlyApplied != null)
		{
			_mesh.name = currentlyApplied.name + "_mesh";
			Debug.Log("Cached mesh: " + _mesh.name);
			areaMeshes.Add(_mesh);
			areaMeshesSorted[currentlyApplied.Index] = _mesh;
			while (areaMeshes.Count > 5)
			{
				ClearCache(areaMeshes[0]);
			}
			currentlyApplied = null;
		}
	}

	public void HideHighlight()
	{
		SwitchMeshes(null);
	}

	protected override void SwitchMeshes(Mesh _meshNew, Mesh _meshPrevious)
	{
		base.Filter.sharedMesh = _meshNew;
		if (_meshNew != null && DoAnimate && Application.isPlaying)
		{
			StopAllCoroutines();
			StartCoroutine(ShowMeshRoutine());
		}
		if (!(_meshPrevious == null))
		{
			if (DoAnimate && Application.isPlaying)
			{
				GameObject gameObject = Object.Instantiate(HighlightPrefab);
				gameObject.transform.SetParent(base.transform, true);
				gameObject.transform.position = base.transform.position;
				gameObject.SetActive(true);
				gameObject.GetComponent<MonoBase>().StartCoroutine(HideMeshRoutine(gameObject, _meshPrevious));
			}
			else if (!areaMeshes.Contains(_meshPrevious))
			{
				TiledGrid.DestroyObject(_meshPrevious);
			}
		}
	}

	private IEnumerator ShowMeshRoutine()
	{
		MeshRenderer rnd = GetComponent<MeshRenderer>();
		float time = 0f;
		while (time < 1f)
		{
			rnd.material.color = new Color(1f, 1f, 1f, time);
			time += Time.deltaTime * 8f;
			yield return null;
		}
		rnd.material.color = new Color(1f, 1f, 1f, 1f);
	}

	private IEnumerator HideMeshRoutine(GameObject _obj, Mesh _mesh)
	{
		if (_mesh == null)
		{
			TiledGrid.DestroyObject(_obj);
			yield break;
		}
		_obj.GetComponent<MeshFilter>().sharedMesh = _mesh;
		MeshRenderer rnd = _obj.GetComponent<MeshRenderer>();
		float time = 0f;
		while (time < 1f)
		{
			rnd.material.color = new Color(1f, 1f, 1f, 1f - time);
			time += Time.deltaTime * 3f;
			yield return null;
		}
		if (!areaMeshes.Contains(_mesh))
		{
			TiledGrid.DestroyObject(_mesh);
		}
		TiledGrid.DestroyObject(_obj);
	}
}
