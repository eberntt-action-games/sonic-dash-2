using Foranj.SDK;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.UI;

public class ItemPrefab : GUIItem
{
	[SerializeField]
	protected Text countText;

	[SerializeField]
	protected Image image;

	public virtual void Init(Item component)
	{
		image.sprite = ItemDatabase.instance[component.id].icon;
		int num = component.Count;
		int num2 = Player.Current.Items.ItemCount(component.id);
		if (num2 >= num)
		{
			countText.color = GUIItem.GoodColor;
		}
		else
		{
			countText.color = GUIItem.BadColor;
		}
		countText.text = num2 + "/" + num;
	}

	public virtual void Init(int id, string count)
	{
		ItemData itemData = ItemDatabase.instance[id];
		image.sprite = ((!(itemData != null)) ? null : itemData.icon);
		countText.color = Color.white;
		countText.text = count;
	}

	public virtual void Init(Sprite _sprite, string _text = null)
	{
		image.sprite = _sprite;
		if (!(countText == null) && !string.IsNullOrEmpty(_text))
		{
			countText.text = _text;
		}
	}

	public void Init(Sprite _sprite, Color _color, string _text = null)
	{
		Init(_sprite, _text);
		countText.color = _color;
	}

	public virtual void Init(int id)
	{
		image.sprite = ItemDatabase.instance[id].icon;
	}

	public void SetImage(Sprite _sprite)
	{
		image.sprite = _sprite;
	}
}
