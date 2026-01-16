using UnityEngine;

[ExecuteInEditMode]
public class LookDown : MonoBehaviour
{
	private void LateUpdate()
	{
		if (UIRoulette.rolling)
		{
			base.transform.rotation = Quaternion.Euler(Vector3.zero);
		}
	}

	public static void Apply(Transform _transform)
	{
		_transform.rotation = Quaternion.Euler(Vector3.zero);
	}
}
