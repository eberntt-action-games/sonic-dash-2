using System;
using System.Collections.Generic;
using Candlelight;
using UnityEngine;

public class MeshSorter : MonoBehaviour
{
	public enum Method
	{
		ByCameraDistance = 0,
		ByHeight = 1
	}

	private class Triangle
	{
		public int Pnt1;

		public int Pnt2;

		public int Pnt3;

		public Vector4 Clr;

		public Vector3 Mid;

		public Triangle(int _pnt1, int _pnt2, int _pnt3, Mesh _mesh)
		{
			Pnt1 = _pnt1;
			Pnt2 = _pnt2;
			Pnt3 = _pnt3;
			Color b = _mesh.colors[_pnt1];
			Color a = _mesh.colors[_pnt1];
			Color a2 = _mesh.colors[_pnt1];
			Color color = Color.Lerp(a2, Color.Lerp(a, b, 0.33f), 0.33f);
			Clr = new Vector4(color.r, color.g, color.b, color.a);
			Mid = (_mesh.vertices[Pnt1] + _mesh.vertices[Pnt2] + _mesh.vertices[Pnt3]) / 3f;
		}
	}

	public Method SortMethod;

	public Vector3 PosKoefs = Vector3.one;

	public Vector4 ColorKoef = Vector4.zero;

	[SerializeField]
	[PropertyBackingField("Mesh")]
	private MeshFilter _mesh;

	public MeshFilter Mesh
	{
		get
		{
			return null;
		}
		set
		{
			if (!(value == null))
			{
				_mesh = null;
				SortMesh(value);
			}
		}
	}

	private void SortMesh(MeshFilter _mesh)
	{
		if (_mesh.sharedMesh == null)
		{
			return;
		}
		Mesh sharedMesh = _mesh.sharedMesh;
		for (int num = sharedMesh.subMeshCount - 1; num >= 0; num--)
		{
			int[] triangles = sharedMesh.GetTriangles(num);
			List<Triangle> list = new List<Triangle>(triangles.Length / 3);
			for (int i = 0; i < triangles.Length; i += 3)
			{
				list.Add(new Triangle(triangles[i], triangles[i + 1], triangles[i + 2], sharedMesh));
			}
			switch (SortMethod)
			{
			case Method.ByHeight:
				list.Sort(SortByHeight);
				break;
			case Method.ByCameraDistance:
				list.Sort(SortByDistance);
				break;
			}
			int num2 = 0;
			foreach (Triangle item in list)
			{
				triangles[num2++] = item.Pnt1;
				triangles[num2++] = item.Pnt2;
				triangles[num2++] = item.Pnt3;
			}
			sharedMesh.SetTriangles(triangles, num);
		}
	}

	private int SortByHeight(Triangle _triangle, Triangle _triangle1)
	{
		return Math.Sign(_triangle.Mid.y - _triangle1.Mid.y);
	}

	private int SortByDistance(Triangle _triangleL, Triangle _triangleR)
	{
		Vector3 forward = Camera.main.transform.forward;
		Vector3 vector = -forward * 100000f;
		float num = Vector3.Dot(forward, vector - Vector3.Scale(_triangleL.Mid, PosKoefs)) + Vector4.Dot(_triangleL.Clr, ColorKoef);
		float num2 = Vector3.Dot(forward, vector - Vector3.Scale(_triangleR.Mid, PosKoefs)) + Vector4.Dot(_triangleL.Clr, ColorKoef);
		return Math.Sign(num - num2);
	}
}
