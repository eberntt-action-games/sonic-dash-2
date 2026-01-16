using System;
using System.Collections.Generic;
using Pathfinding.Serialization;
using Pathfinding.Serialization.JsonFx;
using UnityEngine;

namespace Pathfinding
{
	[JsonOptIn]
	public class PointGraph : NavGraph
	{
		[JsonMember]
		public Transform root;

		[JsonMember]
		public string searchTag;

		[JsonMember]
		public float maxDistance;

		[JsonMember]
		public Vector3 limits;

		[JsonMember]
		public bool raycast = true;

		[JsonMember]
		public bool use2DPhysics;

		[JsonMember]
		public bool thickRaycast;

		[JsonMember]
		public float thickRaycastRadius = 1f;

		[JsonMember]
		public bool recursive = true;

		[JsonMember]
		public bool autoLinkNodes = true;

		[JsonMember]
		public LayerMask mask;

		public PointNode[] nodes;

		public int nodeCount;

		public override void GetNodes(GraphNodeDelegateCancelable del)
		{
			if (nodes != null)
			{
				for (int i = 0; i < nodeCount && del(nodes[i]); i++)
				{
				}
			}
		}

		public override NNInfo GetNearest(Vector3 position, NNConstraint constraint, GraphNode hint)
		{
			return GetNearestForce(position, constraint);
		}

		public override NNInfo GetNearestForce(Vector3 position, NNConstraint constraint)
		{
			if (nodes == null)
			{
				return default(NNInfo);
			}
			float num = ((!constraint.constrainDistance) ? float.PositiveInfinity : AstarPath.active.maxNearestNodeDistanceSqr);
			float num2 = float.PositiveInfinity;
			GraphNode graphNode = null;
			float num3 = float.PositiveInfinity;
			GraphNode graphNode2 = null;
			for (int i = 0; i < nodeCount; i++)
			{
				PointNode pointNode = nodes[i];
				float sqrMagnitude = (position - (Vector3)pointNode.position).sqrMagnitude;
				if (sqrMagnitude < num2)
				{
					num2 = sqrMagnitude;
					graphNode = pointNode;
				}
				if (constraint == null || (sqrMagnitude < num3 && sqrMagnitude < num && constraint.Suitable(pointNode)))
				{
					num3 = sqrMagnitude;
					graphNode2 = pointNode;
				}
			}
			NNInfo result = new NNInfo(graphNode);
			result.constrainedNode = graphNode2;
			if (graphNode2 != null)
			{
				result.constClampedPosition = (Vector3)graphNode2.position;
			}
			else if (graphNode != null)
			{
				result.constrainedNode = graphNode;
				result.constClampedPosition = (Vector3)graphNode.position;
			}
			return result;
		}

		public PointNode AddNode(Int3 position)
		{
			return AddNode(new PointNode(active), position);
		}

		public T AddNode<T>(T nd, Int3 position) where T : PointNode
		{
			if (nodes == null || nodeCount == nodes.Length)
			{
				PointNode[] array = new PointNode[(nodes == null) ? 4 : Math.Max(nodes.Length + 4, nodes.Length * 2)];
				for (int i = 0; i < nodeCount; i++)
				{
					array[i] = nodes[i];
				}
				nodes = array;
			}
			nd.SetPosition(position);
			nd.GraphIndex = graphIndex;
			nd.Walkable = true;
			nodes[nodeCount] = nd;
			nodeCount++;
			AddToLookup(nd);
			return nd;
		}

		public static int CountChildren(Transform tr)
		{
			int num = 0;
			foreach (Transform item in tr)
			{
				num++;
				num += CountChildren(item);
			}
			return num;
		}

		public void AddChildren(ref int c, Transform tr)
		{
			foreach (Transform item in tr)
			{
				nodes[c].SetPosition((Int3)item.position);
				nodes[c].Walkable = true;
				nodes[c].gameObject = item.gameObject;
				c++;
				AddChildren(ref c, item);
			}
		}

		public void RebuildNodeLookup()
		{
		}

		public void AddToLookup(PointNode node)
		{
		}

		public override void ScanInternal(OnScanStatus statusCallback)
		{
			if (root == null)
			{
				GameObject[] array = ((searchTag == null) ? null : GameObject.FindGameObjectsWithTag(searchTag));
				if (array == null)
				{
					nodes = new PointNode[0];
					nodeCount = 0;
					return;
				}
				nodes = new PointNode[array.Length];
				nodeCount = nodes.Length;
				for (int i = 0; i < nodes.Length; i++)
				{
					nodes[i] = new PointNode(active);
				}
				for (int j = 0; j < array.Length; j++)
				{
					nodes[j].SetPosition((Int3)array[j].transform.position);
					nodes[j].Walkable = true;
					nodes[j].gameObject = array[j].gameObject;
				}
			}
			else if (!recursive)
			{
				nodes = new PointNode[root.childCount];
				nodeCount = nodes.Length;
				for (int k = 0; k < nodes.Length; k++)
				{
					nodes[k] = new PointNode(active);
				}
				int num = 0;
				foreach (Transform item in root)
				{
					nodes[num].SetPosition((Int3)item.position);
					nodes[num].Walkable = true;
					nodes[num].gameObject = item.gameObject;
					num++;
				}
			}
			else
			{
				nodes = new PointNode[CountChildren(root)];
				nodeCount = nodes.Length;
				for (int l = 0; l < nodes.Length; l++)
				{
					nodes[l] = new PointNode(active);
				}
				int c = 0;
				AddChildren(ref c, root);
			}
			if (!(maxDistance >= 0f))
			{
				return;
			}
			List<PointNode> list = new List<PointNode>(3);
			List<uint> list2 = new List<uint>(3);
			for (int m = 0; m < nodes.Length; m++)
			{
				list.Clear();
				list2.Clear();
				PointNode pointNode = nodes[m];
				for (int n = 0; n < nodes.Length; n++)
				{
					if (m != n)
					{
						PointNode pointNode2 = nodes[n];
						float dist = 0f;
						if (IsValidConnection(pointNode, pointNode2, out dist))
						{
							list.Add(pointNode2);
							list2.Add((uint)Mathf.RoundToInt(dist * 1000f));
						}
					}
				}
				pointNode.connections = list.ToArray();
				pointNode.connectionCosts = list2.ToArray();
			}
		}

		public virtual bool IsValidConnection(GraphNode a, GraphNode b, out float dist)
		{
			dist = 0f;
			if (!a.Walkable || !b.Walkable)
			{
				return false;
			}
			Vector3 vector = (Vector3)(a.position - b.position);
			if ((!Mathf.Approximately(limits.x, 0f) && Mathf.Abs(vector.x) > limits.x) || (!Mathf.Approximately(limits.y, 0f) && Mathf.Abs(vector.y) > limits.y) || (!Mathf.Approximately(limits.z, 0f) && Mathf.Abs(vector.z) > limits.z))
			{
				return false;
			}
			dist = vector.magnitude;
			if (maxDistance == 0f || dist < maxDistance)
			{
				if (!raycast)
				{
					return true;
				}
				Ray ray = new Ray((Vector3)a.position, (Vector3)(b.position - a.position));
				Ray ray2 = new Ray((Vector3)b.position, (Vector3)(a.position - b.position));
				if (use2DPhysics)
				{
					if (thickRaycast)
					{
						if (!Physics2D.CircleCast(ray.origin, thickRaycastRadius, ray.direction, dist, mask) && !Physics2D.CircleCast(ray2.origin, thickRaycastRadius, ray2.direction, dist, mask))
						{
							return true;
						}
					}
					else if (!Physics2D.Linecast((Vector3)a.position, (Vector3)b.position, mask) && !Physics2D.Linecast((Vector3)b.position, (Vector3)a.position, mask))
					{
						return true;
					}
				}
				else if (thickRaycast)
				{
					if (!Physics.SphereCast(ray, thickRaycastRadius, dist, mask) && !Physics.SphereCast(ray2, thickRaycastRadius, dist, mask))
					{
						return true;
					}
				}
				else if (!Physics.Linecast((Vector3)a.position, (Vector3)b.position, mask) && !Physics.Linecast((Vector3)b.position, (Vector3)a.position, mask))
				{
					return true;
				}
			}
			return false;
		}

		public override void PostDeserialization()
		{
			RebuildNodeLookup();
		}

		public override void RelocateNodes(Matrix4x4 oldMatrix, Matrix4x4 newMatrix)
		{
			base.RelocateNodes(oldMatrix, newMatrix);
			RebuildNodeLookup();
		}

		public override void SerializeExtraInfo(GraphSerializationContext ctx)
		{
			if (nodes == null)
			{
				ctx.writer.Write(-1);
			}
			ctx.writer.Write(nodeCount);
			for (int i = 0; i < nodeCount; i++)
			{
				if (nodes[i] == null)
				{
					ctx.writer.Write(-1);
					continue;
				}
				ctx.writer.Write(0);
				nodes[i].SerializeNode(ctx);
			}
		}

		public override void DeserializeExtraInfo(GraphSerializationContext ctx)
		{
			int num = ctx.reader.ReadInt32();
			if (num == -1)
			{
				nodes = null;
				return;
			}
			nodes = new PointNode[num];
			nodeCount = num;
			for (int i = 0; i < nodes.Length; i++)
			{
				if (ctx.reader.ReadInt32() != -1)
				{
					nodes[i] = new PointNode(active);
					nodes[i].DeserializeNode(ctx);
				}
			}
		}
	}
}
