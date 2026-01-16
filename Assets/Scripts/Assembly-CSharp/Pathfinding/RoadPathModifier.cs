using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	[Serializable]
	public class RoadPathModifier : MonoModifier
	{
		public Vector3 AbsoluteOffsetX = new Vector3(0f, 0.2f, 0f);

		public Vector3 AbsoluteOffsetZ = new Vector3(0.2f, 0f, 0f);

		public float Offset = 0.5f;

		public override ModifierData input
		{
			get
			{
				return ModifierData.All;
			}
		}

		public override ModifierData output
		{
			get
			{
				ModifierData modifierData = ModifierData.VectorPath;
				return modifierData | ModifierData.StrictVectorPath;
			}
		}

		public override void Apply(Path p, ModifierData source)
		{
			if (p.vectorPath == null)
			{
				Debug.LogWarning("Can't process NULL path (has another modifier logged an error?)");
				return;
			}
			List<Vector3> list = null;
			list = OffsetPath(p.vectorPath);
			if (list != p.vectorPath)
			{
				ListPool<Vector3>.Release(p.vectorPath);
				p.vectorPath = list;
			}
		}

		public List<Vector3> OffsetPath(List<Vector3> path)
		{
			List<Vector3> list = ListPool<Vector3>.Claim();
			list.Add(path[0]);
			for (int i = 0; i < path.Count; i++)
			{
				Vector3 lhs = ((i != 0) ? (path[i] - path[i - 1]) : (path[i + 1] - path[i]));
				Vector3 rhs = ((i != 0) ? ((path.GetClamped(i + 2) - path.GetClamped(i)) * 0.3f + (path.GetClamped(i + 1) - path.GetClamped(i - 1)) * 0.7f) : (path.GetClamped(i + 1) - path.GetClamped(i)));
				lhs.Normalize();
				rhs.Normalize();
				Vector3 lhs2 = new Vector3(lhs.z, 0f, 0f - lhs.x);
				float num = 1f - Mathf.Max(Vector3.Dot(lhs2, rhs), 0f) * 3f - Mathf.Min(Vector3.Dot(lhs2, rhs), 0f) * 2f;
				lhs = new Vector3(rhs.z, 0f, 0f - rhs.x) * Offset * num + AbsoluteOffsetX * Mathf.Abs(Vector3.Dot(lhs, Vector3.right)) + AbsoluteOffsetZ * Mathf.Abs(Vector3.Dot(lhs, Vector3.forward));
				list.Add(path[i] + lhs);
			}
			return list;
		}
	}
}
