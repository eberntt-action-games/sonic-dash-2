using UnityEngine;

public class LoadedItem : MonoBehaviour
{
	[SerializeField]
	private SpriteRenderer image;

	public void Init(Sprite item)
	{
		image.sprite = item;
	}
}
