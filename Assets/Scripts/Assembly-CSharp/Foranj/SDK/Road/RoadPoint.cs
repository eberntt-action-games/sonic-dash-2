using System;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

namespace Foranj.SDK.Road
{
	[Serializable]
	public class RoadPoint
	{
		public Vector2 Point;

		public bool IsCross;

		public bool NotDeleted;

		public RoadPointType Type;

		public RoadBase Road { get; set; }

		public Vector2 PointToWorld
		{
			get
			{
				return new Vector2(Road.transform.localPosition.x + Point.x, Road.transform.localPosition.z + Point.y);
			}
		}

		public Vector3 PointToWorld3D
		{
			get
			{
				return new Vector3(Road.transform.localPosition.x + Point.x, 0f, Road.transform.localPosition.z + Point.y);
			}
			set
			{
				Point = new Vector2(value.x - Road.transform.localPosition.x, value.z - Road.transform.localPosition.z);
			}
		}

		public RoadPoint(Vector3 worldPoint, RoadBase road)
		{
			Road = road;
			Vector2 vector = Road.transform.localPosition.xz();
			float cellWidth = Road.CellWidth;
			Vector2 vector2 = worldPoint.xz();
			if ((vector2.x - vector.x) % cellWidth != 0f)
			{
				int num = 0;
				while (Math.Abs(vector2.x - (vector.x + (float)num * cellWidth)) > Road.CellWidth / 2f)
				{
					num = ((!(vector.x < vector2.x)) ? (num - 1) : (num + 1));
				}
				vector2.x = vector.x + (float)num * cellWidth;
			}
			cellWidth = Road.CellHeight;
			if ((vector2.y - vector.y) % cellWidth != 0f)
			{
				int num2 = 0;
				while (Math.Abs(vector2.y - (vector.y + (float)num2 * cellWidth)) > Road.CellHeight / 2f)
				{
					num2 = ((!(vector.y < vector2.y)) ? (num2 - 1) : (num2 + 1));
				}
				vector2.y = vector.y + (float)num2 * cellWidth;
			}
			Point = new Vector2((float)Math.Round(vector2.x - vector.x, 1), (float)Math.Round(vector2.y - vector.y, 1));
		}

		public RoadPoint(Vector2 point, RoadBase road)
		{
			Road = road;
			Point = point;
		}

		public bool IsAvailible()
		{
			List<GraphNode> pointNodes = GetPointNodes();
			bool result = true;
			foreach (GraphNode item in pointNodes)
			{
				if ((item.Tag == 0 && (item.mapObject != null || item.area == -1)) || !item.Walkable || (!Road.HaveNeiberhoods(this) && item.area == -1) || !AreaManager.GetUnlocked(item.area))
				{
					result = false;
				}
			}
			return result;
		}

		public Rect GetPointRect()
		{
			return new Rect(Point.x - Road.CellWidth / 2f, Point.y - Road.CellHeight / 2f, Road.CellWidth, Road.CellHeight);
		}

		public Rect GetPointWorldRect()
		{
			return new Rect(PointToWorld.x - Road.CellWidth / 2f, PointToWorld.y - Road.CellHeight / 2f, Road.CellWidth, Road.CellHeight);
		}

		public List<GraphNode> GetPointNodes()
		{
			try
			{
				GridGraph gridGraph = AstarPath.active.astarData.gridGraph;
				return gridGraph.GetNodesInArea(new Bounds(new Vector3(PointToWorld.x, 0f, PointToWorld.y), new Vector3(Road.CellWidth, 1f, Road.CellHeight)));
			}
			catch (NullReferenceException)
			{
				return new List<GraphNode>();
			}
		}

		public bool NodesContainPoint(RoadPoint roadPoint)
		{
			if (roadPoint.GetPointNodes().Count == 0)
			{
				return false;
			}
			foreach (GraphNode pointNode in roadPoint.GetPointNodes())
			{
				if (GetPointNodes().Contains(pointNode))
				{
					return true;
				}
			}
			return false;
		}

		public bool NodesContainPoint(Vector2 point, RoadBase road)
		{
			RoadPoint roadPoint = new RoadPoint(point, road);
			foreach (GraphNode pointNode in roadPoint.GetPointNodes())
			{
				if (!GetPointNodes().Contains(pointNode))
				{
					return false;
				}
			}
			return true;
		}
	}
}
