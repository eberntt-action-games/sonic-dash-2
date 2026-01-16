using System.Collections;
using UnityEngine;

public class Rotator : MonoBehaviour
{
	public float RotationSpeed = 15f;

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
			trans.Rotate(0f, 0f, RotationSpeed * Time.deltaTime);
			yield return null;
		}
	}
}
