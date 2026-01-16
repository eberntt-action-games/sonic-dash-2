using Foranj.SDK;
using UnityEngine;
using UnityEngine.UI;

public class ColorDragItem : DragItemPrefab
{
	[SerializeField]
	private Image ruby;

	public override void Init(int id)
	{
		myId = id;
		image.sprite = ItemDatabase.instance[id].icon;
		Discolor(Player.Current.Items.ItemCount(id) != 0);
		ruby.enabled = Player.Current.Items.ItemCount(id) == 0;
	}

	public override void Init(int id, int count, int need, bool _showCount = true)
	{
		Active = true;
		Discolor(Player.Current.Items.ItemCount(id) != 0);
		ruby.enabled = Player.Current.Items.ItemCount(id) == 0;
		base.Init(id, count, need, _showCount);
	}
}
