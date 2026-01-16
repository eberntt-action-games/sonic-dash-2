using UnityEngine;

public class OceanLayer : MonoBehaviour
{
	public Vector2 waveSpeed;

	private Material mat;

	private void Start()
	{
		mat = GetComponent<Renderer>().material;
	}

	private void Update()
	{
		Vector2 mainTextureOffset = mat.mainTextureOffset;
		mainTextureOffset.Set((mainTextureOffset.x + waveSpeed.x * Time.deltaTime) % 1f, (mainTextureOffset.y + waveSpeed.y * Time.deltaTime) % 1f);
		mat.mainTextureOffset = mainTextureOffset;
	}
}
