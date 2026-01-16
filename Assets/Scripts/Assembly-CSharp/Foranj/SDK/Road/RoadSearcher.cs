using System;
using System.Collections.Generic;
using UnityEngine;

namespace Foranj.SDK.Road
{
	public class RoadSearcher
	{
		private class RoadNode
		{
			public RoadPoint RoadPoint { get; set; }

			public float LengthFromStart { get; set; }

			public RoadNode CameFrom { get; set; }

			public float LengthToEnd { get; set; }

			public float FullLength
			{
				get
				{
					return LengthFromStart + LengthToEnd;
				}
			}
		}

		public RoadBase Road { get; set; }

		public RoadPoint EndPoint { get; set; }

		public RoadSearcher(RoadBase road, RoadPoint endPoint)
		{
			Road = road;
			EndPoint = endPoint;
		}

		private List<RoadNode> GetNeibours(RoadNode roadNode)
		{
			List<RoadNode> list = new List<RoadNode>();
			RoadPoint[] array = new RoadPoint[4]
			{
				new RoadPoint(roadNode.RoadPoint.Point + new Vector2(Road.CellWidth, 0f), Road),
				new RoadPoint(roadNode.RoadPoint.Point + new Vector2(0f - Road.CellWidth, 0f), Road),
				new RoadPoint(roadNode.RoadPoint.Point + new Vector2(0f, 0f - Road.CellHeight), Road),
				new RoadPoint(roadNode.RoadPoint.Point + new Vector2(0f, Road.CellHeight), Road)
			};
			foreach (RoadPoint roadPoint in array)
			{
				if (roadPoint.IsAvailible())
				{
					RoadNode roadNode2 = new RoadNode();
					roadNode2.RoadPoint = roadPoint;
					roadNode2.CameFrom = roadNode;
					roadNode2.LengthFromStart = roadNode.LengthFromStart + Road.CellWidth;
					roadNode2.LengthToEnd = Math.Abs(EndPoint.Point.x - roadPoint.Point.x) + Math.Abs(EndPoint.Point.y - roadPoint.Point.y);
					RoadNode item = roadNode2;
					list.Add(item);
				}
			}
			return list;
		}

		public List<RoadPoint> FindPath(RoadPoint startPoint)
		{
			List<RoadNode> list = new List<RoadNode>();
			List<RoadNode> list2 = new List<RoadNode>();
			RoadNode roadNode = new RoadNode();
			roadNode.RoadPoint = startPoint;
			roadNode.CameFrom = null;
			roadNode.LengthFromStart = 0f;
			roadNode.LengthToEnd = Math.Abs(startPoint.Point.x - EndPoint.Point.x) + Math.Abs(startPoint.Point.y - EndPoint.Point.y);
			RoadNode item = roadNode;
			list.Add(item);
			while (list.Count > 0)
			{
				for (int i = 0; i < list.Count - 1; i++)
				{
					for (int j = 0; j < list.Count - i - 1; j++)
					{
						if (list[j].FullLength > list[j + 1].FullLength)
						{
							RoadNode value = list[j];
							list[j] = list[j + 1];
							list[j + 1] = value;
						}
					}
				}
				RoadNode roadNode2 = list.First();
				if (roadNode2.RoadPoint.Point == EndPoint.Point)
				{
					return GetPathForNode(roadNode2);
				}
				list.Remove(roadNode2);
				list2.Add(roadNode2);
				if (list2.Count > 100)
				{
					Debug.Log("too long way for me");
					return new List<RoadPoint>();
				}
				foreach (RoadNode neibour in GetNeibours(roadNode2))
				{
					bool flag = false;
					foreach (RoadNode item2 in list2)
					{
						if (item2.RoadPoint == neibour.RoadPoint)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						continue;
					}
					RoadNode roadNode3 = null;
					foreach (RoadNode item3 in list)
					{
						if (item3.RoadPoint == neibour.RoadPoint)
						{
							roadNode3 = item3;
						}
					}
					if (roadNode3 == null)
					{
						list.Add(neibour);
					}
					else if (roadNode3.LengthFromStart > neibour.LengthFromStart)
					{
						roadNode3.CameFrom = roadNode2;
						roadNode3.LengthFromStart = neibour.LengthFromStart;
					}
				}
			}
			return new List<RoadPoint>();
		}

		private List<RoadPoint> GetPathForNode(RoadNode roadNode)
		{
			List<RoadPoint> list = new List<RoadPoint>();
			for (RoadNode roadNode2 = roadNode; roadNode2 != null; roadNode2 = roadNode2.CameFrom)
			{
				list.Add(roadNode2.RoadPoint);
			}
			return list;
		}
	}
}
