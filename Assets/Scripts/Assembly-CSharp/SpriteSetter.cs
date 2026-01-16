using UnityEngine;

public class SpriteSetter : MonoBehaviour
{
	[SerializeField]
	private SpriteRenderer[] sprites;

	public void Set(Sprite _sprite)
	{
		SpriteRenderer[] array = sprites;
		foreach (SpriteRenderer spriteRenderer in array)
		{
			spriteRenderer.sprite = _sprite;
		}
	}
}
