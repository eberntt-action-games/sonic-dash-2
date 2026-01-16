using UnityEngine;

public class RandomOffset : MonoBehaviour
{
	public Vector3 MaxOffset;

	private void Awake()
	{
		base.transform.position += MaxOffset.RandomXYZ(-1f);
		Object.Destroy(this);
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.DrawWireCube(base.transform.position, MaxOffset * 2f);
	}
}
