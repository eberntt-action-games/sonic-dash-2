using System.Collections;
using UnityEngine;

public class ScrollingUVs : MonoBehaviour
{
	public int materialIndex;

	public Vector2 uvAnimationRate = new Vector2(1f, 0f);

	public string textureName = "_MainTex";

	private Vector2 uvOffset = Vector2.zero;

	private Renderer renderer;

	private void Awake()
	{
		renderer = GetComponent<Renderer>();
	}

	private void OnBecameVisible()
	{
		StopCoroutine("UpdateRoutine");
		StartCoroutine("UpdateRoutine");
	}

	private void OnBecameInvisible()
	{
		StopCoroutine("UpdateRoutine");
	}

	private IEnumerator UpdateRoutine()
	{
		while (true)
		{
			yield return new WaitForEndOfFrame();
			uvOffset += uvAnimationRate * Time.deltaTime;
			if (uvOffset.x > 1f)
			{
				uvOffset.x -= 2f;
			}
			if (uvOffset.y > 1f)
			{
				uvOffset.y -= 2f;
			}
			renderer.materials[materialIndex].SetTextureOffset(textureName, uvOffset);
		}
	}
}
