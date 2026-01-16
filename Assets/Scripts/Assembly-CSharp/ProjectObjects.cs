using Candlelight;
using UnityEngine;

public class ProjectObjects : MonoBehaviour
{
	public LayerMask Mask;

	public float Dir = 1f;

	[SerializeField]
	[PropertyBackingField("DoIt")]
	private bool doIt;

	public bool DoIt
	{
		get
		{
			return doIt;
		}
		set
		{
			Execute();
		}
	}

	private void Execute()
	{
		foreach (Transform item in base.transform)
		{
			Ray ray = new Ray(item.position, item.forward * Dir);
			Vector3 position = item.position;
			item.position -= Dir * 5000f * item.forward;
			RaycastHit hitInfo;
			Physics.Raycast(ray, out hitInfo, 10000f, Mask);
			item.position = ((!(hitInfo.collider != null)) ? position : hitInfo.point);
		}
	}
}
