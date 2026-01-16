using UnityEngine;
using UnityEngine.UI;

public class ShopItemDescriptionPrefab : ItemPrefab
{
	[SerializeField]
	protected Text maxText;

	public void Init(Sprite sprite, int count, bool up)
	{
		image.enabled = true;
		image.sprite = sprite;
		countText.text = ((!up) ? ("-" + count) : ("+" + count));
		maxText.enabled = false;
	}

	public void Init(Sprite sprite, int count)
	{
		image.enabled = true;
		image.sprite = sprite;
		countText.text = count.ToString();
		maxText.enabled = false;
	}

	public new void Init(Sprite sprite, string text)
	{
		image.enabled = true;
		image.sprite = sprite;
		countText.text = text;
		maxText.enabled = false;
	}

	public void Init(string text)
	{
		image.enabled = false;
		countText.text = text;
	}

	public void Init(int count, bool plus = false)
	{
		image.enabled = true;
		image.sprite = ShopWindow.GetPriceSprite(SpritesEnum.People);
		maxText.enabled = true;
		countText.text = ((!plus) ? ("+" + count) : count.ToString());
	}

	internal void Init(Icons icon, int showBonus)
	{
		image.enabled = true;
		image.sprite = icon.GetSprite();
		countText.text = "+" + showBonus + "%";
		maxText.enabled = false;
	}
}
