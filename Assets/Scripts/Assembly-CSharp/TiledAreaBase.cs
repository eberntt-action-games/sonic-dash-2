using System;
using Pathfinding;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class TiledAreaBase : TiledGrid
{
	protected override void Awake()
	{
		Map.onGridUpdate = (Map.GridUpdateEventHandler)Delegate.Combine(Map.onGridUpdate, new Map.GridUpdateEventHandler(UpdateGrid));
		base.Awake();
	}

	protected override void OnDestroy()
	{
		Map.onGridUpdate = (Map.GridUpdateEventHandler)Delegate.Remove(Map.onGridUpdate, new Map.GridUpdateEventHandler(UpdateGrid));
		base.OnDestroy();
	}

	public void UpdateGrid(Vector3 center, int onGridUpdatewidth, int depth, float _angle)
	{
		GridGraph gridGraph = AstarPath.active.astarData.gridGraph;
		Init(new Vector2(gridGraph.center.x - (float)gridGraph.width * 0.5f, gridGraph.center.z - (float)gridGraph.depth * 0.5f), gridGraph.width, gridGraph.depth);
	}
}
