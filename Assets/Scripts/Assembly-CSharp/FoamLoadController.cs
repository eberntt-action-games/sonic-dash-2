using Foranj.SDK;
using UnityEngine;

public class FoamLoadController : MonoBehaviour
{
	public GameObject[] waves;

	private void Update()
	{
		if (Player.Current.Loaded)
		{
			AfterLoad();
		}
	}

	private void AfterLoad()
	{
		for (int i = 0; i < waves.Length; i++)
		{
			waves[i].SetActive(true);
		}
		Object.Destroy(this);
	}
}
