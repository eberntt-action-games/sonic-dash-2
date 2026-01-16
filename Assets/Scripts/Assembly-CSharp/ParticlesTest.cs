using UnityEngine;

public class ParticlesTest : MonoBehaviour
{
	[Id(typeof(ItemDatabase))]
	public int id;

	public int amount = 15;

	private int total;

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Alpha3))
		{
			HUD.instance.SetupResourceParticles(id, base.transform.position, total, total += amount);
		}
		if (Input.GetKeyDown(KeyCode.Alpha4))
		{
			HUD.instance.SetupResourceParticlesToWorldPoint(id, base.transform.position, total, total += amount);
		}
		if (Input.GetKeyDown(KeyCode.Alpha0))
		{
			PlayerPrefs.DeleteAll();
			Application.LoadLevel(0);
		}
	}
}
