using System;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class MapSimple : MonoBehaviour
{
	private class NodeElement
	{
		public IMapObject Object;

		public int Priority;

		public Func<Vector3, bool> CollisionChecker;

		public NodeElement(IMapObject _o, int _priority, Func<Vector3, bool> _collisionChecker = null)
		{
			Object = _o;
			Priority = _priority;
			CollisionChecker = _collisionChecker;
		}
	}

	private class Node
	{
		private List<NodeElement> Objects = new List<NodeElement>();

		public int AreaIndex = -1;

		public int Count
		{
			get
			{
				return Objects.Count;
			}
		}

		public void Add(IMapObject _object, int _priority = 0, Func<Vector3, bool> _collisionChecker = null)
		{
			for (int i = 0; i < Objects.Count; i++)
			{
				NodeElement nodeElement = Objects[i];
				if (_priority > nodeElement.Priority)
				{
					Objects.Insert(i, new NodeElement(_object, _priority, _collisionChecker));
					return;
				}
			}
			Objects.Add(new NodeElement(_object, _priority, _collisionChecker));
		}

		public void Remove(IMapObject _object)
		{
			for (int num = Objects.Count - 1; num >= 0; num--)
			{
				if (Objects[num].Object == _object)
				{
					Objects.RemoveAt(num);
					break;
				}
			}
		}

		public IMapObject GetObject(Vector3 _point, int _depth = 0)
		{
			for (int i = _depth; i < Objects.Count; i++)
			{
				NodeElement nodeElement = Objects[i];
				if (nodeElement == null || nodeElement.Object == null)
				{
					Objects.RemoveAt(i);
				}
				else if (nodeElement.Object.IsClickable && (nodeElement.CollisionChecker == null || nodeElement.CollisionChecker(_point)))
				{
					return nodeElement.Object;
				}
			}
			return null;
		}

		public List<IMapObject> GetObjects(Vector3 _point, int _depth = 0)
		{
			List<IMapObject> list = new List<IMapObject>(Objects.Count);
			for (int i = _depth; i < Objects.Count; i++)
			{
				NodeElement nodeElement = Objects[i];
				if (nodeElement == null || nodeElement.Object == null)
				{
					Objects.RemoveAt(i);
				}
				else if (nodeElement.Object.IsClickable && (nodeElement.CollisionChecker == null || nodeElement.CollisionChecker(_point)))
				{
					list.Add(nodeElement.Object);
				}
			}
			return list;
		}
	}

	public struct Point
	{
		public int X;

		public int Y;

		public Point(int _x, int _y)
		{
			X = _x;
			Y = _y;
		}
	}

	private int mapWidth;

	private int mapHeight;

	private Node[,] mapGrid;

	private Vector3 HalfGrid = new Vector3(0.5f, 0f, 0.5f);

	private float heightPerCell;

	private float cameraXKoef;

	private Bounds sceneBounds = new Bounds(new Vector3(0.5f, 0f, 0.5f), Vector3.one * 100f);

	private static readonly Vector3 AwayVector;

	private Dictionary<IMapObject, List<Node>> nodeLinks = new Dictionary<IMapObject, List<Node>>();

	public static MapSimple Instance { get; private set; }

	private Node this[int _x, int _y, bool _createOnNull = false]
	{
		get
		{
			if (_x < 0 || _y < 0 || _x >= mapWidth || _y >= mapHeight)
			{
				return null;
			}
			Node node = mapGrid[_x, _y];
			if (node == null && _createOnNull)
			{
				node = new Node();
				mapGrid[_x, _y] = node;
			}
			return node;
		}
	}

	private Node this[Point _point, bool _createOnNull = false]
	{
		get
		{
			return this[_point.X, _point.Y, _createOnNull];
		}
	}

	static MapSimple()
	{
		AwayVector = new Vector3(-1f, 0f, -1f).normalized;
		Map.OnApplyNavArea += delegate(MapObject _o)
		{
			Instance.ObjectPut(_o);
		};
		MapObject.OnRemove = (Action<MapObject>)Delegate.Combine(MapObject.OnRemove, (Action<MapObject>)delegate(MapObject _o)
		{
			Instance.ObjectRemove(_o);
		});
	}

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		RefreshBounds();
		mapGrid = new Node[mapWidth, mapHeight];
		float f = GameCamera.instance.transform.rotation.eulerAngles.x * (float)Math.PI / 180f;
		cameraXKoef = Mathf.Sin(f) / Mathf.Cos(f);
		heightPerCell = Mathf.Sqrt(2f) * cameraXKoef;
	}

	private void RefreshBounds()
	{
		if (!(AstarPath.active == null) && AstarPath.active.astarData != null && AstarPath.active.astarData.gridGraph != null)
		{
			GridGraph gridGraph = AstarPath.active.astarData.gridGraph;
			sceneBounds = new Bounds
			{
				extents = new Vector3((float)gridGraph.Width * 0.5f, 1f, (float)gridGraph.Depth * 0.5f),
				center = gridGraph.center - HalfGrid
			};
			mapWidth = gridGraph.Width;
			mapHeight = gridGraph.Depth;
		}
	}

	public IMapObject GetObject(Vector3 _position, int _depth = 0)
	{
		Point point = World2Map(_position);
		Node node = this[point.X, point.Y, false];
		return (node == null) ? null : node.GetObject(_position, _depth);
	}

	public List<IMapObject> GetObjects(Vector3 _position, int _depth = 0)
	{
		Point point = World2Map(_position);
		Node node = this[point.X, point.Y, false];
		return (node == null) ? new List<IMapObject>(0) : node.GetObjects(_position, _depth);
	}

	private float Sqr(float _value)
	{
		return _value * _value;
	}

	public void ObjectAdd(IMapObject _object, int _baseDepth = 0)
	{
		if (_object == null || _object.IsDynamic)
		{
			return;
		}
		List<Node> orNew = nodeLinks.GetOrNew(_object);
		Vector3 pos = _object.transform.position;
		Vector3 floatHSize = (_object.Size * 0.495f).SetY(0f);
		float heightTrans = _object.Size.y / cameraXKoef;
		Func<Vector3, bool> func = delegate(Vector3 _vector3)
		{
			float num8 = Mathf.Clamp(Vector3.Dot(_vector3 - pos, AwayVector), 0f, heightTrans);
			Vector3 vector = pos + AwayVector * num8;
			if (Mathf.Abs(vector.x - _vector3.x) > floatHSize.x)
			{
				return false;
			}
			return !(Mathf.Abs(vector.z - _vector3.z) > floatHSize.z);
		};
		Point point = World2Map(pos - floatHSize);
		Point point2 = World2Map(pos + floatHSize);
		for (int num = point2.X; num >= point.X; num--)
		{
			for (int num2 = point2.Y; num2 >= point.Y; num2--)
			{
				SetNode(num, num2, _object, orNew, _baseDepth);
			}
		}
		float num3 = 0.5f * Mathf.Sqrt(Sqr((1f - _object.Size.x) % 1f) + Sqr((1f - _object.Size.z) % 1f)) * cameraXKoef;
		int num4 = Mathf.CeilToInt((_object.Size.y - num3) / heightPerCell);
		if (num4 <= 0)
		{
			return;
		}
		for (int num5 = 1; num5 <= num4; num5++)
		{
			int priority = _baseDepth + num5;
			Func<Vector3, bool> collistionCheck = ((num4 - num5 != 0) ? null : func);
			for (int num6 = point2.X; num6 > point.X; num6--)
			{
				SetNode(num6 - num5, point.Y - num5, _object, orNew, priority, func);
			}
			for (int num7 = point2.Y; num7 > point.Y; num7--)
			{
				SetNode(point.X - num5, num7 - num5, _object, orNew, priority, func);
			}
			SetNode(point2.X + 1 - num5, point.Y - num5, _object, orNew, priority, func);
			SetNode(point.X - num5, point2.Y + 1 - num5, _object, orNew, priority, func);
			SetNode(point.X - num5, point.Y - num5, _object, orNew, priority, collistionCheck);
		}
	}

	public void ObjectAdd(IMapObject _object, Vector3 _position, int _depth = 0)
	{
		if (_object != null)
		{
			Point point = World2Map(_position);
			SetNode(point.X, point.Y, _object, nodeLinks.GetOrNew(_object), _depth);
		}
	}

	public void ObjectPut(IMapObject _object, int _baseDepth = 0)
	{
		if (_object == null)
		{
			return;
		}
		List<Node> orNew = nodeLinks.GetOrNew(_object);
		foreach (Node item in orNew)
		{
			item.Remove(_object);
		}
		ObjectAdd(_object, _baseDepth);
	}

	public void ObjectPut(IMapObject _object, Vector3 _position, int _depth = 0)
	{
		if (_object == null)
		{
			return;
		}
		List<Node> orNew = nodeLinks.GetOrNew(_object);
		foreach (Node item in orNew)
		{
			item.Remove(_object);
		}
		ObjectAdd(_object, _position, _depth);
	}

	private void SetNode(int _x, int _y, IMapObject _object, List<Node> _nodeList, int _priority = 0, Func<Vector3, bool> _collistionCheck = null)
	{
		Node node = this[_x, _y, true];
		if (node != null)
		{
			node.Add(_object, _priority, _collistionCheck);
			_nodeList.Add(node);
		}
	}

	public void ObjectRemove(IMapObject _object)
	{
		if (_object == null)
		{
			return;
		}
		List<Node> orDefault = nodeLinks.GetOrDefault(_object);
		if (orDefault == null)
		{
			return;
		}
		foreach (Node item in orDefault)
		{
			item.Remove(_object);
		}
		nodeLinks.Remove(_object);
	}

	public void AreaSet(Bounds _bounds, int _index)
	{
		Point point = World2Map(_bounds.min);
		Point point2 = World2Map(_bounds.max);
		for (int num = point2.X; num >= point.X; num--)
		{
			for (int num2 = point2.Y; num2 >= point.Y; num2--)
			{
				SetArea(num, num2, _index);
			}
		}
	}

	public int AreaGet(Vector3 _position)
	{
		Node node = this[World2Map(_position), false];
		return (node == null) ? (-1) : node.AreaIndex;
	}

	private void SetArea(int _x, int _y, int _index)
	{
		Node node = this[_x, _y, true];
		node.AreaIndex = _index;
	}

	private Point World2Map(Vector3 _point)
	{
		return new Point(Mathf.RoundToInt(_point.x - sceneBounds.min.x), Mathf.RoundToInt(_point.z - sceneBounds.min.z));
	}

	private Vector3 Map2World(Point _point)
	{
		return new Vector3(sceneBounds.min.x + (float)_point.X, 0f, sceneBounds.min.z + (float)_point.Y);
	}

	private void OnDrawGizmos()
	{
		RefreshBounds();
		Vector3 vector = -Camera.main.transform.forward + HalfGrid;
		Gizmos.color = new Color(1f, 1f, 1f, 0.3f);
		for (float num = sceneBounds.min.x; num <= sceneBounds.max.x; num += 1f)
		{
			Gizmos.DrawLine(new Vector3(num, 0f, sceneBounds.min.z) + vector, new Vector3(num, 0f, sceneBounds.max.z) + vector);
		}
		for (float num2 = sceneBounds.min.z; num2 <= sceneBounds.max.z; num2 += 1f)
		{
			Gizmos.DrawLine(new Vector3(sceneBounds.min.x, 0f, num2) + vector, new Vector3(sceneBounds.max.x, 0f, num2) + vector);
		}
	}
}
