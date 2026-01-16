using UnityEngine;

public class ZoneBorder : MonoBehaviour
{
	[SerializeField]
	[HideInInspector]
	private Transform trans;

	private void OnEnable()
	{
		trans.gameObject.SetActive(true);
	}

	private void OnDisable()
	{
		trans.gameObject.SetActive(false);
	}
}
