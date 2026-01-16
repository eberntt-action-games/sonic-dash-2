using UnityEngine;

public class RemoveEmptyRenderers : MonoBehaviour
{
	private void Reset()
	{
		SpriteRenderer[] componentsInChildren = GetComponentsInChildren<SpriteRenderer>(true);
		SpriteRenderer[] array = componentsInChildren;
		foreach (SpriteRenderer spriteRenderer in array)
		{
			if (spriteRenderer.sprite == null)
			{
				Debug.Log("Removing empty renderer " + spriteRenderer);
				Object.DestroyImmediate(spriteRenderer);
			}
		}
	}
}
