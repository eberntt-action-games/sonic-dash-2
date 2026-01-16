using UnityEngine;

public class PrefabSpawner : MonoBehaviour
{
	public GameObject Prefab;

	public Vector3 Position = Vector3.zero;

	public bool KeepPrefabRotation = true;

	private GameObject instance;

	private void Awake()
	{
		if (!(instance != null))
		{
			GameObject gameObject = Object.Instantiate(Prefab);
			Transform transform = gameObject.transform;
			transform.SetParent(base.transform, true);
			transform.localPosition = Position;
			transform.localScale = Vector3.one;
			if (!KeepPrefabRotation)
			{
				transform.localRotation = Quaternion.identity;
			}
			gameObject.gameObject.SetActive(true);
			instance = gameObject;
		}
	}
}
