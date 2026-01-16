using UnityEngine;
using UnityEngine.UI;

public class SpriteToggle : GUIItem
{
	[SerializeField]
	private Sprite activeSprite;

	[SerializeField]
	private Sprite passiveSprite;

	[SerializeField]
	private Image image;

	private bool _isCheced = true;

	public bool Active
	{
		get
		{
			return _isCheced;
		}
		set
		{
			_isCheced = value;
			if (passiveSprite == null)
			{
				image.color = ((!value) ? new Color(1f, 1f, 1f, 0.5f) : Color.white);
			}
			else
			{
				image.sprite = ((!value) ? passiveSprite : activeSprite);
			}
		}
	}
}
