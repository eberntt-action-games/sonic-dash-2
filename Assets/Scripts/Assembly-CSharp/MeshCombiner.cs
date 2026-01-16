using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class MeshCombiner : MonoBehaviour
{
	public MeshFilter[] Meshes = new MeshFilter[0];

	[SerializeField]
	[HideInInspector]
	private MeshFilter[] prevMeshes = new MeshFilter[0];

	private void OnValidate()
	{
		bool flag = false;
		if (prevMeshes.Length != Meshes.Length)
		{
			flag = true;
		}
		else
		{
			MeshFilter[] array = prevMeshes;
			foreach (MeshFilter meshFilter in array)
			{
				if (meshFilter != null && Meshes.IndexOf(meshFilter) < 0)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				MeshFilter[] meshes = Meshes;
				foreach (MeshFilter meshFilter2 in meshes)
				{
					if (meshFilter2 != null && prevMeshes.IndexOf(meshFilter2) < 0)
					{
						flag = true;
						break;
					}
				}
			}
		}
		if (flag)
		{
			prevMeshes = Meshes.ToArray();
			Mesh mesh = new Mesh();
			CombineInstance[] array2 = new CombineInstance[Meshes.Length];
			for (int k = 0; k < Meshes.Length; k++)
			{
				array2[k].mesh = Meshes[k].sharedMesh;
				array2[k].transform = Meshes[k].transform.localToWorldMatrix;
			}
			GetComponent<MeshFilter>().mesh = mesh;
			GetComponent<MeshFilter>().mesh.CombineMeshes(array2);
		}
	}
}
