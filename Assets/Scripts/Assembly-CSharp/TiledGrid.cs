using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class TiledGrid : MonoBehaviour
{
	public interface ITile
	{
		int NodeInGridIndex { get; }
	}

	public enum OptimizationType
	{
		Tiled = 0,
		OptimizedSimple = 1,
		OptimizedRepeat = 2,
		OptimizedTiled = 3
	}

	[Flags]
	protected enum PatternType
	{
		Center = 0,
		Border0 = 1,
		Border90 = 2,
		Border180 = 4,
		Border270 = 8,
		Corner0 = 3,
		Corner90 = 6,
		Corner180 = 0xC,
		Corner270 = 9,
		Empty = 0xF,
		InvCorner0 = 0x10,
		InvCorner90 = 0x11,
		InvCorner180 = 0x12,
		InvCorner270 = 0x13,
		Background = 0x14
	}

	[Serializable]
	public class Pattern
	{
		public Vector2[] UVs;

		public Vector3[] Vertex;

		public float Ratio = 1f;

		public float Tiling = 1f;

		public Pattern(Pattern _source)
		{
			UVs = _source.UVs.ToArray();
			Vertex = _source.Vertex.ToArray();
			Ratio = _source.Ratio;
			Tiling = _source.Tiling;
		}

		public Pattern(Sprite _sprite)
			: this(_sprite.UVs())
		{
		}

		public Pattern(Rect _rect)
		{
			UVs = new Vector2[4];
			UVs[0] = new Vector2(_rect.xMin, _rect.yMin);
			UVs[1] = new Vector2(_rect.xMax, _rect.yMin);
			UVs[2] = new Vector2(_rect.xMin, _rect.yMax);
			UVs[3] = new Vector2(_rect.xMax, _rect.yMax);
			Ratio = _rect.width / _rect.height;
			Vertex = new Vector3[4];
			Vertex[0] = new Vector3(-0.5f, 0f, -0.5f);
			Vertex[1] = new Vector3(0.5f, 0f, -0.5f);
			Vertex[2] = new Vector3(-0.5f, 0f, 0.5f);
			Vertex[3] = new Vector3(0.5f, 0f, 0.5f);
		}

		public bool IsInitialized()
		{
			return UVs != null && UVs.Length > 0;
		}

		public Pattern Rotate(float _angle)
		{
			Quaternion quaternion = Quaternion.AngleAxis(_angle, Vector3.up);
			for (int num = Vertex.Length - 1; num >= 0; num--)
			{
				Vertex[num] = quaternion * Vertex[num];
			}
			return this;
		}
	}

	protected class GridElement
	{
		public PatternType Pattern = PatternType.Empty;

		public int XScale = 1;

		public int YScale = 1;

		public void Reset(PatternType _type = PatternType.Empty)
		{
			Pattern = _type;
			XScale = 1;
			YScale = 1;
		}
	}

	[SerializeField]
	[HideInInspector]
	private Pattern[] patterns;

	[Header("Optimization")]
	public OptimizationType OptimizeCenter = OptimizationType.OptimizedSimple;

	public OptimizationType OptimizeSides = OptimizationType.OptimizedSimple;

	public bool BackgroundAsSubmesh;

	public bool DoAnimate;

	public bool EmptyOutsideBorders = true;

	protected int width;

	protected int depth;

	protected int widthReal;

	protected int depthReal;

	private MeshFilter _filter;

	protected GameObject HighlightPrefab;

	protected int gridDepth = 1;

	protected GridElement[][] grid;

	protected Vector3 startPosition;

	protected Vector3 widthSize;

	protected Vector3 heightSize;

	private static GridElement[] emptyElement = new GridElement[2]
	{
		new GridElement
		{
			Pattern = PatternType.Empty,
			XScale = 1,
			YScale = 1
		},
		new GridElement
		{
			Pattern = PatternType.Empty,
			XScale = 1,
			YScale = 1
		}
	};

	private static GridElement[] centerElement = new GridElement[2]
	{
		new GridElement
		{
			Pattern = PatternType.Center,
			XScale = 1,
			YScale = 1
		},
		new GridElement
		{
			Pattern = PatternType.Center,
			XScale = 1,
			YScale = 1
		}
	};

	protected IList currentList;

	private Mesh prevMesh;

	private GameObject tempObj;

	protected MeshFilter Filter
	{
		get
		{
			if (_filter == null)
			{
				_filter = GetComponent<MeshFilter>();
			}
			return _filter;
		}
	}

	public bool IsInitialized
	{
		get
		{
			return grid != null;
		}
	}

	protected virtual void Awake()
	{
		for (int num = patterns.Length - 1; num >= 0; num--)
		{
			if (patterns[num] != null && !patterns[num].IsInitialized())
			{
				patterns[num] = null;
			}
		}
		HighlightPrefab = new GameObject();
		HighlightPrefab.name = "Copy";
		HighlightPrefab.SetActive(false);
		HighlightPrefab.transform.SetParent(base.transform);
		HighlightPrefab.transform.position = base.transform.position;
		HighlightPrefab.AddComponent<MeshFilter>().sharedMesh = null;
		MeshRenderer meshRenderer = HighlightPrefab.AddComponent<MeshRenderer>();
		meshRenderer.material = GetComponent<MeshRenderer>().sharedMaterial;
		HighlightPrefab.gameObject.AddComponent<MonoBase>();
	}

	protected virtual void OnDestroy()
	{
		if (Filter.sharedMesh != null)
		{
			DestroyObject(Filter.sharedMesh);
		}
	}

	public void Init(Vector2 _startPoint, int _width, int _depth)
	{
		gridDepth = ((!BackgroundAsSubmesh) ? 1 : 2);
		width = _width;
		depth = _depth;
		widthReal = width;
		depthReal = depth;
		int num = ((!Application.isPlaying) ? 2 : gridDepth);
		grid = new GridElement[widthReal * depthReal][];
		for (int num2 = grid.Length - 1; num2 >= 0; num2--)
		{
			grid[num2] = new GridElement[num];
			for (int num3 = num - 1; num3 >= 0; num3--)
			{
				grid[num2][num3] = new GridElement();
			}
		}
		startPosition = new Vector3(_startPoint.x, 0f, _startPoint.y);
		widthSize = new Vector3(1f, 0f, 0f);
		heightSize = new Vector3(0f, 0f, 1f);
		ResetCurrentList();
	}

	private int GetNodeIndex(ITile _node)
	{
		return _node.NodeInGridIndex;
	}

	private void ApplyToNode(ITile _node, PatternType _type, int _depth = 0)
	{
		grid[_node.NodeInGridIndex][_depth].Pattern = _type;
	}

	private GridElement[] Get(int _x, int _y)
	{
		return grid[_x + _y * widthReal];
	}

	private GridElement[] GetSafe(int _x, int _y)
	{
		if (_x < 0 || _x >= widthReal || _y < 0 || _y >= depthReal)
		{
			return (!EmptyOutsideBorders) ? centerElement : emptyElement;
		}
		return grid[_x + _y * widthReal];
	}

	private void CalculateType(int _nodeIndex)
	{
		int num = _nodeIndex % widthReal;
		int num2 = _nodeIndex / widthReal;
		bool flag = GetSafe(num - 1, num2)[0].Pattern == PatternType.Empty;
		bool flag2 = GetSafe(num + 1, num2)[0].Pattern == PatternType.Empty;
		bool flag3 = GetSafe(num, num2 - 1)[0].Pattern == PatternType.Empty;
		bool flag4 = GetSafe(num, num2 + 1)[0].Pattern == PatternType.Empty;
		PatternType patternType = (PatternType)((flag ? 4 : 0) | (flag2 ? 1 : 0) | (flag3 ? 2 : 0) | (flag4 ? 8 : 0));
		if (patternType == PatternType.Center)
		{
			if (GetSafe(num - 1, num2 - 1)[0].Pattern == PatternType.Empty)
			{
				patternType = PatternType.InvCorner270;
			}
			else if (GetSafe(num + 1, num2 - 1)[0].Pattern == PatternType.Empty)
			{
				patternType = PatternType.InvCorner180;
			}
			else if (GetSafe(num + 1, num2 + 1)[0].Pattern == PatternType.Empty)
			{
				patternType = PatternType.InvCorner90;
			}
			else if (GetSafe(num - 1, num2 + 1)[0].Pattern == PatternType.Empty)
			{
				patternType = PatternType.InvCorner0;
			}
		}
		grid[_nodeIndex][0].Pattern = patternType;
	}

	public void Apply<T>(List<T> _nodes) where T : ITile
	{
		IEnumerator enumerator = ApplyRoutine(_nodes);
		while (enumerator.MoveNext())
		{
		}
		enumerator.MoveNext();
	}

	public void ApplySoft<T>(List<T> _nodes) where T : ITile
	{
		StopAllCoroutines();
		StartCoroutine(ApplyRoutine(_nodes));
	}

	private void ResetCurrentList()
	{
		if (currentList != null)
		{
			foreach (ITile current in currentList)
			{
				GridElement[] array = grid[current.NodeInGridIndex];
				for (int num = array.Length - 1; num >= 0; num--)
				{
					array[num].Reset();
				}
			}
		}
		currentList = null;
	}

	private IEnumerator ApplyRoutine<T>(List<T> _nodes) where T : ITile
	{
		yield return null;
		ResetCurrentList();
		currentList = _nodes;
		yield return null;
		foreach (T _node in _nodes)
		{
			ITile node = _node;
			ApplyToNode(node, PatternType.Center);
			if (BackgroundAsSubmesh)
			{
				ApplyToNode(node, PatternType.Background, 1);
			}
		}
		yield return null;
		foreach (T _node2 in _nodes)
		{
			ITile tile = _node2;
			CalculateType(tile.NodeInGridIndex);
		}
		yield return null;
		if (OptimizeCenter != OptimizationType.Tiled || OptimizeSides == OptimizationType.Tiled || BackgroundAsSubmesh)
		{
			foreach (T _node3 in _nodes)
			{
				GridElement[] array = grid[_node3.NodeInGridIndex];
				int num = _node3.NodeInGridIndex % widthReal;
				int y = _node3.NodeInGridIndex / widthReal;
				for (int num2 = gridDepth - 1; num2 >= 0; num2--)
				{
					GridElement gridElement = array[num2];
					switch (gridElement.Pattern)
					{
					case PatternType.Center:
					case PatternType.Border90:
					case PatternType.Border270:
					case PatternType.Background:
						{
							switch (gridElement.Pattern)
							{
							case PatternType.Center:
								if (OptimizeCenter == OptimizationType.Tiled)
								{
									goto end_IL_0274;
								}
								break;
							case PatternType.Border90:
							case PatternType.Border270:
								if (OptimizeSides == OptimizationType.Tiled)
								{
									goto end_IL_0274;
								}
								break;
							}
							GridElement gridElement2 = GetSafe(num - 1, y)[num2];
							if (gridElement2.Pattern == gridElement.Pattern)
							{
								gridElement2.Pattern = PatternType.Empty;
								gridElement.XScale += gridElement2.XScale;
							}
							break;
						}
						end_IL_0274:
						break;
					}
				}
			}
			yield return null;
			foreach (T _node4 in _nodes)
			{
				int x = _node4.NodeInGridIndex % widthReal;
				int num3 = _node4.NodeInGridIndex / widthReal;
				GridElement[] array2 = grid[_node4.NodeInGridIndex];
				for (int num4 = gridDepth - 1; num4 >= 0; num4--)
				{
					GridElement gridElement3 = array2[num4];
					switch (gridElement3.Pattern)
					{
					case PatternType.Center:
					case PatternType.Border0:
					case PatternType.Border180:
					case PatternType.Background:
						{
							switch (gridElement3.Pattern)
							{
							case PatternType.Center:
								if (OptimizeCenter == OptimizationType.Tiled)
								{
									goto end_IL_042a;
								}
								break;
							case PatternType.Border0:
							case PatternType.Border180:
								if (OptimizeSides == OptimizationType.Tiled)
								{
									goto end_IL_042a;
								}
								break;
							}
							GridElement gridElement4 = GetSafe(x, num3 - 1)[num4];
							if (gridElement4.Pattern == gridElement3.Pattern && gridElement4.XScale == gridElement3.XScale)
							{
								gridElement4.Pattern = PatternType.Empty;
								gridElement3.YScale += gridElement4.YScale;
							}
							break;
						}
						end_IL_042a:
						break;
					}
				}
			}
			yield return null;
		}
		yield return null;
		List<Vector3> vertex = new List<Vector3>(_nodes.Count * 4 * gridDepth);
		yield return null;
		List<Vector2> uvs = new List<Vector2>(_nodes.Count * 4 * gridDepth);
		yield return null;
		List<int>[] triangles = new List<int>[gridDepth];
		for (int num5 = gridDepth - 1; num5 >= 0; num5--)
		{
			triangles[num5] = new List<int>(_nodes.Count * 6);
		}
		yield return null;
		for (int num6 = _nodes.Count - 1; num6 >= 0; num6--)
		{
			CreateMesh(_nodes[num6].NodeInGridIndex, vertex, uvs, triangles);
		}
		yield return null;
		Mesh mesh = new Mesh();
		mesh.subMeshCount = gridDepth;
		mesh.SetVertices(vertex);
		mesh.SetUVs(0, uvs);
		for (int i = 0; i < gridDepth; i++)
		{
			mesh.SetTriangles(triangles[i], i);
		}
		mesh.RecalculateBounds();
		MeshCalculated(mesh);
		SwitchMeshes(mesh, Filter.sharedMesh);
	}

	protected virtual void MeshCalculated(Mesh _mesh)
	{
	}

	protected new static void DestroyObject(UnityEngine.Object _object)
	{
		if (!(_object == null))
		{
			UnityEngine.Object.Destroy(_object);
		}
	}

	protected virtual void SwitchMeshes(Mesh _meshNew, Mesh _meshPrevious)
	{
		Filter.sharedMesh = _meshNew;
		if (Application.isPlaying && DoAnimate)
		{
			StartCoroutine(SwitchMeshesRoutine(_meshPrevious));
			return;
		}
		Filter.sharedMesh = _meshNew;
		if (_meshPrevious != null)
		{
			DestroyObject(_meshPrevious);
		}
	}

	protected void SwitchMeshes(Mesh _meshNew)
	{
		SwitchMeshes(_meshNew, Filter.sharedMesh);
	}

	private IEnumerator SwitchMeshesRoutine(Mesh _meshPrevious)
	{
		if (!(_meshPrevious == null))
		{
			if (prevMesh != null)
			{
				DestroyObject(prevMesh);
			}
			prevMesh = _meshPrevious;
			if (tempObj == null)
			{
				tempObj = UnityEngine.Object.Instantiate(HighlightPrefab);
			}
			tempObj.GetComponent<MeshFilter>().sharedMesh = _meshPrevious;
			MeshRenderer rndTemp = tempObj.GetComponent<MeshRenderer>();
			MeshRenderer rnd = GetComponent<MeshRenderer>();
			tempObj.SetActive(true);
			float time = 0f;
			while (time < 1f)
			{
				rnd.material.color = new Color(1f, 1f, 1f, time);
				rndTemp.material.color = new Color(1f, 1f, 1f, 1f - time);
				time += Time.deltaTime * 3f;
				yield return null;
			}
			rnd.material.color = new Color(1f, 1f, 1f, 1f);
			tempObj.SetActive(false);
			DestroyObject(prevMesh);
			prevMesh = null;
		}
	}

	private void CreateMesh(int _gridIndex, List<Vector3> _vertex, List<Vector2> _uv, List<int>[] _triangles)
	{
		GridElement[] array = grid[_gridIndex];
		Vector3 vector = startPosition + widthSize * (_gridIndex % widthReal) + heightSize * (_gridIndex / widthReal) + new Vector3(1f, 0f, 1f);
		for (int num = gridDepth - 1; num >= 0; num--)
		{
			GridElement gridElement = array[num];
			Pattern pattern = patterns[(int)gridElement.Pattern];
			if (pattern != null)
			{
				Vector2 b = Vector2.one;
				Int2 @int = new Int2(1, 1);
				switch (gridElement.Pattern)
				{
				case PatternType.Border0:
				case PatternType.Border180:
					switch (OptimizeSides)
					{
					case OptimizationType.OptimizedRepeat:
						b = new Vector2(Mathf.Round((float)gridElement.YScale / pattern.Ratio), 1f);
						break;
					case OptimizationType.OptimizedTiled:
						@int = new Int2(1, Mathf.Max(1, Mathf.RoundToInt((float)gridElement.YScale * pattern.Tiling)));
						break;
					}
					break;
				case PatternType.Border90:
				case PatternType.Border270:
					switch (OptimizeSides)
					{
					case OptimizationType.OptimizedRepeat:
						b = new Vector2(Mathf.Round((float)gridElement.XScale / pattern.Ratio), 1f);
						break;
					case OptimizationType.OptimizedTiled:
						@int = new Int2(Mathf.Max(1, Mathf.RoundToInt((float)gridElement.XScale * pattern.Tiling)), 1);
						break;
					}
					break;
				case PatternType.Center:
					if (OptimizeCenter == OptimizationType.OptimizedRepeat)
					{
						b = new Vector2(gridElement.XScale, gridElement.YScale);
					}
					break;
				case PatternType.Background:
					b = new Vector2(gridElement.XScale, gridElement.YScale);
					break;
				}
				List<int> list = _triangles[num];
				Vector3 vector2 = new Vector3((float)gridElement.XScale / (float)@int.x, 0f, (float)gridElement.YScale / (float)@int.y);
				Vector3 vector3 = vector - vector2 * 0.5f;
				for (int num2 = @int.x - 1; num2 >= 0; num2--)
				{
					for (int num3 = @int.y - 1; num3 >= 0; num3--)
					{
						int count = _vertex.Count;
						for (int num4 = 3; num4 >= 0; num4--)
						{
							_vertex.Add(vector3 + Vector3.Scale(pattern.Vertex[num4] - num2 * widthSize - num3 * heightSize, vector2));
							_uv.Add(Vector2.Scale(pattern.UVs[num4], b));
						}
						list.Add(count);
						list.Add(count + 2);
						list.Add(count + 1);
						list.Add(count + 2);
						list.Add(count + 3);
						list.Add(count + 1);
					}
				}
			}
		}
	}
}
