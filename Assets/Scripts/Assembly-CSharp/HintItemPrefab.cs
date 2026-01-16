using UnityEngine;
using UnityEngine.UI;

public class HintItemPrefab : GUIItem
{
	[SerializeField]
	protected Text countText;

	[SerializeField]
	protected Image image;

	public virtual void Init(Sprite sprite)
	{
		image.enabled = true;
		image.sprite = sprite;
		countText.enabled = false;
	}

	public virtual void Init(string text)
	{
		countText.enabled = true;
		countText.text = text;
		image.enabled = false;
	}
}
