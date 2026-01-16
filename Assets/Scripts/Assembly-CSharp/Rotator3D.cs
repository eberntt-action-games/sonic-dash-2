using System.Collections;
using UnityEngine;

public class Rotator3D : MonoBehaviour
{
	public Vector3 RotationSpeed = new Vector3(0f, 0f, 15f);

	private void OnEnable()
	{
		StartCoroutine("rotation");
	}

	private void OnDisable()
	{
		StopCoroutine("rotation");
	}

	private IEnumerator rotation()
	{
		Transform trans = base.transform;
		while (true)
		{
			trans.Rotate(RotationSpeed * Time.deltaTime);
			yield return null;
		}
	}
}
