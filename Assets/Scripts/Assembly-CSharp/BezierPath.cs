using UnityEngine;

public class BezierPath : MonoBehaviour
{
	public Transform[] nodes;

	public Vector3 this[int index]
	{
		get
		{
			return nodes[index].position;
		}
	}

	public int count
	{
		get
		{
			return nodes.Length;
		}
	}

	public Transform[] reverseNodes
	{
		get
		{
			Transform[] array = new Transform[nodes.Length];
			for (int i = 0; i < nodes.Length; i++)
			{
				array[i] = nodes[nodes.Length - 1 - i];
			}
			return array;
		}
	}
}
