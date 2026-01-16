using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class MeshDivider : MonoBehaviour
{
	private void Reset()
	{
		MeshFilter[] componentsInChildren = GetComponentsInChildren<MeshFilter>();
		MeshFilter[] array = componentsInChildren;
		foreach (MeshFilter filter in array)
		{
			Divide(filter);
		}
	}

	public static void Divide(MeshFilter _filter)
	{
		Mesh sharedMesh = _filter.sharedMesh;
		if (sharedMesh.subMeshCount < 2)
		{
			return;
		}
		Debug.Log("Dividing " + _filter.name);
		MeshRenderer component = _filter.gameObject.GetComponent<MeshRenderer>();
		Vector3[] vertices = sharedMesh.vertices;
		Vector2[] uv = sharedMesh.uv;
		for (int i = 0; i < sharedMesh.subMeshCount; i++)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			int[] triangles = sharedMesh.GetTriangles(i);
			List<Vector3> list = new List<Vector3>(triangles.Length * 3);
			List<Vector2> list2 = new List<Vector2>();
			int num = 0;
			int[] array = new int[triangles.Length];
			for (int j = 0; j < triangles.Length; j++)
			{
				int num2 = triangles[j];
				int value;
				if (!dictionary.TryGetValue(num2, out value))
				{
					value = num++;
					list.Add(vertices[num2]);
					list2.Add(uv[num2]);
					dictionary.Add(num2, value);
				}
				array[j] = value;
			}
			Mesh mesh = new Mesh();
			mesh.SetVertices(list);
			mesh.SetTriangles(array, 0);
			mesh.SetUVs(0, list2);
			mesh.RecalculateNormals();
			mesh.RecalculateTangents();
			mesh.RecalculateBounds();
			GameObject gameObject = new GameObject();
			gameObject.transform.SetParent(_filter.transform, false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.name = _filter.name + "[" + i + "]";
			mesh.name = gameObject.name;
			gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterial = ((!(component != null)) ? null : component.sharedMaterials.Get(i));
		}
		if (component != null)
		{
			component.enabled = false;
		}
	}

	private static void DrawList(IEnumerable _enum)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		bool flag = true;
		foreach (object item in _enum)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(item.ToString());
		}
		stringBuilder.Append("}");
		Debug.Log(stringBuilder.ToString());
	}
}
