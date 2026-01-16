using UnityEngine;

public class TransformResetter : MonoBehaviour
{
	public bool ResetPosition;

	public bool ResetRotation;

	public bool ResetScale;

	private Transform trans;

	private Vector3 startPosition;

	private Vector3 startScale;

	private Quaternion startRotation;

	private void Awake()
	{
		trans = base.transform;
		startPosition = trans.localPosition;
		startScale = trans.localScale;
		startRotation = trans.localRotation;
	}

	private void OnEnable()
	{
		if (ResetPosition)
		{
			trans.localPosition = startPosition;
		}
		if (ResetRotation)
		{
			trans.localRotation = startRotation;
		}
		if (ResetScale)
		{
			trans.localScale = startScale;
		}
	}
}
