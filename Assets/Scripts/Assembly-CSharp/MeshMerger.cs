using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class MeshMerger : MonoBehaviour
{
	private void Reset()
	{
		MeshFilter component = GetComponent<MeshFilter>();
		MeshFilter[] componentsInChildren = GetComponentsInChildren<MeshFilter>();
		CombineInstance[] array = new CombineInstance[componentsInChildren.Length];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (!(componentsInChildren[i] == component))
			{
				array[i].mesh = componentsInChildren[i].sharedMesh;
				array[i].transform = componentsInChildren[i].transform.localToWorldMatrix;
				componentsInChildren[i].gameObject.active = false;
			}
		}
		Mesh mesh = new Mesh();
		mesh.name = base.name + " (merged)";
		mesh.CombineMeshes(array, true, true);
		component.sharedMesh = mesh;
		base.transform.gameObject.SetActive(true);
		MeshRenderer component2 = GetComponent<MeshRenderer>();
		component2.sharedMaterials = componentsInChildren.Last().GetComponent<MeshRenderer>().sharedMaterials;
	}
}
