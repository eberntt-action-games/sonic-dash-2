using UnityEngine;

[ExecuteInEditMode]
public class TempObject : MonoBehaviour
{
	private void OnEnable()
	{
		if (base.transform.parent == null)
		{
			Object.DestroyImmediate(this);
		}
	}
}
