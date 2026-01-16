using UnityEngine;

public class Materials : MonoBehaviour
{
	private static Materials instance;

	[SerializeField]
	private Material[] list = new Material[0];

	public Materials()
	{
		instance = this;
	}

	public static Material Get(MaterialType _type)
	{
		return instance.list.Get((int)_type);
	}
}
