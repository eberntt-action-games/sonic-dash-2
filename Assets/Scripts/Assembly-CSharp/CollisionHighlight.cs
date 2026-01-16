using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CollisionHighlight : MonoBehaviour
{
	public static CollisionHighlight instance;

	private const int MaxSize = 10;

	private const int DepthBonusZone = 2;

	private Mesh mesh;

	private MeshFilter filter;

	private float nodeSize;

	private float nodeHalfSize;

	[SerializeField]
	private Color normalColor;

	[SerializeField]
	private Color collisionColor;

	[SerializeField]
	private Color bonusColor;

	private Color clearColor = Color.clear;

	private Color[] currentColors;

	private Color[] targetColors;

	private Color[] normalColorPattern;

	private Color[] bonusColorPattern;

	private Color[] collisionColorPattern;

	private Color[] clearColorPattern;

	private Vector2[] clearUVs;

	private Vector2[] uvPattern00 = new Vector2[4]
	{
		new Vector2(0f, 1f),
		new Vector2(0.5f, 1f),
		new Vector2(0f, 0.5f),
		new Vector2(0.5f, 0.5f)
	};

	private Vector2[] uvPattern13 = new Vector2[4]
	{
		new Vector2(0f, 0.5f),
		new Vector2(0f, 1f),
		new Vector2(0.5f, 0.5f),
		new Vector2(0.5f, 1f)
	};

	private Vector2[] uvPattern14 = new Vector2[4]
	{
		new Vector2(0.5f, 1f),
		new Vector2(0.5f, 0.5f),
		new Vector2(0f, 1f),
		new Vector2(0f, 0.5f)
	};

	private Vector2[] uvPattern15 = new Vector2[4]
	{
		new Vector2(0.5f, 0.5f),
		new Vector2(0f, 0.5f),
		new Vector2(0.5f, 1f),
		new Vector2(0f, 1f)
	};

	private Vector2[] uvPattern01 = new Vector2[4]
	{
		new Vector2(0f, 0.5f),
		new Vector2(0.5f, 0.5f),
		new Vector2(0f, 0f),
		new Vector2(0.5f, 0f)
	};

	private Vector2[] uvPattern05 = new Vector2[4]
	{
		new Vector2(0.5f, 1f),
		new Vector2(1f, 1f),
		new Vector2(0.5f, 0.5f),
		new Vector2(1f, 0.5f)
	};

	private MeshRenderer rnd;

	private bool lerpColorsRoutineDone = true;

	[SerializeField]
	private float lerpColorSpeed = 2f;

	private void Awake()
	{
		instance = this;
		mesh = new Mesh();
		filter = GetComponent<MeshFilter>();
		filter.sharedMesh = mesh;
		rnd = GetComponent<MeshRenderer>();
		rnd.enabled = false;
		clearColor = normalColor;
		clearColor.a = 0f;
		normalColorPattern = new Color[4] { normalColor, normalColor, normalColor, normalColor };
		collisionColorPattern = new Color[4] { collisionColor, collisionColor, collisionColor, collisionColor };
		clearColorPattern = new Color[4] { clearColor, clearColor, clearColor, clearColor };
		bonusColorPattern = new Color[4] { bonusColor, bonusColor, bonusColor, bonusColor };
	}

	private void Start()
	{
		RebuildHighlightMesh();
	}

	private void OnDestroy()
	{
		instance = null;
		Object.Destroy(mesh);
	}

	public void ShowCollisions(MapObject mapObject, List<GraphNode> nodes, bool bonusNodes = false)
	{
		if (mapObject.data.Settings.ObjectType == MapObject.Type.FreeWalker)
		{
			return;
		}
		Vector3 position = mapObject.transform.position;
		Vector2[] array = clearUVs.Clone() as Vector2[];
		position.z -= mapObject.MapSize.z * 0.5f + 1.5f;
		position.x -= mapObject.MapSize.x * 0.5f + 1.5f;
		position.y = base.transform.position.y;
		base.transform.position = position;
		int num = (int)mapObject.MapSize.x;
		int num2 = (int)mapObject.MapSize.z;
		if (nodes.Count != num * num2)
		{
			HideCollisions();
			return;
		}
		for (int i = 0; i < 100; i++)
		{
			int num3 = i % 10;
			int num4 = Mathf.FloorToInt(i / 10);
			int index = i * 4;
			if (num3 > 1 && num3 < num2 + 2 && num4 > 1 && num4 < num + 2)
			{
				int num5 = num3 - 2;
				int num6 = num4 - 2;
				int index2 = num5 + num6 * num2;
				if (!bonusNodes)
				{
					if (num2 == 1 && num == 1)
					{
						uvPattern01.CopyTo(array, index);
					}
					else if (num5 == num2 - 1 && num6 == num - 1)
					{
						uvPattern15.CopyTo(array, index);
					}
					else if (num5 == 0 && num6 == 0)
					{
						uvPattern00.CopyTo(array, index);
					}
					else if (num6 == num - 1 && num5 == 0)
					{
						uvPattern14.CopyTo(array, index);
					}
					else if (num6 == 0 && num5 == num2 - 1)
					{
						uvPattern13.CopyTo(array, index);
					}
				}
				if (!Map.NodeIsAvailable(mapObject, nodes[index2]))
				{
					collisionColorPattern.CopyTo(targetColors, index);
				}
				else
				{
					normalColorPattern.CopyTo(targetColors, index);
				}
			}
			else if (bonusNodes && num4 < num + 4 && num3 < num2 + 4)
			{
				bonusColorPattern.CopyTo(targetColors, index);
				if ((num4 == 0 || num4 == num + 2 + 1) && (num3 == 0 || num3 == num2 + 2 + 1))
				{
					clearColorPattern.CopyTo(targetColors, index);
				}
				if (num3 == 0)
				{
					if (num4 == 1)
					{
						uvPattern00.CopyTo(array, index);
					}
					else if (num4 == num + 2)
					{
						uvPattern14.CopyTo(array, index);
					}
				}
				if (num3 == num2 + 2 + 1)
				{
					if (num4 == 1)
					{
						uvPattern13.CopyTo(array, index);
					}
					else if (num4 == num + 2)
					{
						uvPattern15.CopyTo(array, index);
					}
				}
				if (num4 == 0)
				{
					if (num3 == 1)
					{
						uvPattern00.CopyTo(array, index);
					}
					else if (num3 == num2 + 2)
					{
						uvPattern13.CopyTo(array, index);
					}
				}
				if (num4 == num + 2 + 1)
				{
					if (num3 == 1)
					{
						uvPattern14.CopyTo(array, index);
					}
					else if (num3 == num2 + 2)
					{
						uvPattern15.CopyTo(array, index);
					}
				}
			}
			else
			{
				clearColorPattern.CopyTo(targetColors, index);
			}
		}
		if (lerpColorsRoutineDone)
		{
			StartCoroutine(LerpColors(true));
		}
		mesh.uv = array;
	}

	public void HideCollisions()
	{
		for (int i = 0; i < targetColors.Length; i++)
		{
			targetColors[i] = Color.clear;
		}
		if (lerpColorsRoutineDone)
		{
			StartCoroutine(LerpColors(false));
		}
	}

	private void RebuildHighlightMesh()
	{
		GridGraph gridGraph = AstarPath.active.graphs[0] as GridGraph;
		nodeSize = gridGraph.nodeSize;
		nodeHalfSize = nodeSize * 0.5f;
		Vector3[] array = new Vector3[400];
		int[] array2 = new int[600];
		clearUVs = new Vector2[array.Length];
		currentColors = new Color[array.Length];
		targetColors = new Color[array.Length];
		for (int i = 0; i < currentColors.Length; i++)
		{
			currentColors[i] = Color.clear;
		}
		for (int j = 0; j < 100; j++)
		{
			int num = j * 4;
			int num2 = j * 6;
			Vector2 vector = new Vector2((float)(j % 10) * nodeSize, (float)Mathf.FloorToInt(j / 10) * nodeSize);
			array[num] = new Vector3(vector.x - nodeHalfSize, 0f, vector.y - nodeHalfSize);
			array[num + 1] = new Vector3(vector.x + nodeHalfSize, 0f, vector.y - nodeHalfSize);
			array[num + 2] = new Vector3(vector.x - nodeHalfSize, 0f, vector.y + nodeHalfSize);
			array[num + 3] = new Vector3(vector.x + nodeHalfSize, 0f, vector.y + nodeHalfSize);
			array2[num2] = num;
			array2[num2 + 1] = num + 2;
			array2[num2 + 2] = num + 1;
			array2[num2 + 3] = num + 2;
			array2[num2 + 4] = num + 3;
			array2[num2 + 5] = num + 1;
			uvPattern05.CopyTo(clearUVs, num);
		}
		mesh.vertices = array;
		mesh.colors = currentColors;
		mesh.uv = clearUVs;
		mesh.SetTriangles(array2, 0);
		mesh.RecalculateBounds();
		base.transform.Rotate(0f, 270f, 0f);
		base.transform.localScale = new Vector3(1f, 1f, -1f);
	}

	private IEnumerator LerpColors(bool _isVisible)
	{
		lerpColorsRoutineDone = false;
		rnd.enabled = true;
		yield return null;
		while (true)
		{
			bool done = true;
			for (int i = 0; i < currentColors.Length; i++)
			{
				if (currentColors[i] != targetColors[i])
				{
					float a = currentColors[i].a;
					currentColors[i] = Color.Lerp(currentColors[i], targetColors[i], Time.deltaTime * lerpColorSpeed);
					currentColors[i].a = Mathf.Lerp(a, targetColors[i].a, Time.deltaTime * lerpColorSpeed);
					done = false;
				}
			}
			mesh.colors = currentColors;
			if (done)
			{
				break;
			}
			yield return null;
		}
		lerpColorsRoutineDone = true;
		rnd.enabled = _isVisible;
	}
}
