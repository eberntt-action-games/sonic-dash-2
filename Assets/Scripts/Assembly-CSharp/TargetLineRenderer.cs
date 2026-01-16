using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(LineRenderer))]
public class TargetLineRenderer : MonoBehaviour
{
	public Transform Target;

	private LineRenderer rnd;

	private void Awake()
	{
		rnd = GetComponent<LineRenderer>();
		rnd.useWorldSpace = true;
		rnd.positionCount = 2;
	}

	private void OnValidate()
	{
		if (rnd == null)
		{
			Awake();
		}
	}

	private void Update()
	{
		if (!(Target == null) && !(rnd == null))
		{
			rnd.SetPosition(0, base.transform.position);
			rnd.SetPosition(1, Target.position);
		}
	}
}
