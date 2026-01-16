using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding
{
	[Serializable]
	public class EuclideanEmbedding
	{
		public HeuristicOptimizationMode mode;

		public int seed;

		public Transform pivotPointRoot;

		public int spreadOutCount = 1;

		private uint[] costs = new uint[8];

		private int maxNodeIndex;

		private int pivotCount;

		[NonSerialized]
		public bool dirty;

		private GraphNode[] pivots;

		private uint ra = 12820163u;

		private uint rc = 1140671485u;

		private uint rval;

		private object lockObj = new object();

		public uint GetRandom()
		{
			rval = ra * rval + rc;
			return rval;
		}

		private void EnsureCapacity(int index)
		{
		}

		public uint GetHeuristic(int nodeIndex1, int nodeIndex2)
		{
			return 0u;
		}

		private void GetClosestWalkableNodesToChildrenRecursively(Transform tr, List<GraphNode> nodes)
		{
			foreach (Transform item in tr)
			{
				NNInfo nearest = AstarPath.active.GetNearest(item.position, NNConstraint.Default);
				if (nearest.node != null && nearest.node.Walkable)
				{
					nodes.Add(nearest.node);
				}
				GetClosestWalkableNodesToChildrenRecursively(tr, nodes);
			}
		}

		public void RecalculatePivots()
		{
		}

		public void RecalculateCosts()
		{
			dirty = false;
		}

		public void OnDrawGizmos()
		{
		}
	}
}
