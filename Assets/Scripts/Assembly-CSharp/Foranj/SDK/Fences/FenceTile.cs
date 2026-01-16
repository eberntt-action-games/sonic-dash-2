using Pathfinding;
using UnityEngine;

namespace Foranj.SDK.Fences
{
	public class FenceTile
	{
		public HouseFence Fence;

		public GraphNode Node { get; set; }

		public Direction Direction { get; set; }

		public GameObject go { get; set; }

		public FenceView View { get; set; }
	}
}
