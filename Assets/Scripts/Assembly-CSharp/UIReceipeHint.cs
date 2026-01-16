using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Tools;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIReceipeHint : WindowBase, IPointerClickHandler, IEventSystemHandler
{
	[SerializeField]
	protected Text titleText;

	[SerializeField]
	protected RectTransform hintTransform;

	[SerializeField]
	private Transform hintBG;

	[SerializeField]
	protected GUIList componentsItems;

	[SerializeField]
	protected Text countText;

	[SerializeField]
	protected Text timeText;

	private Canvas _myCanvas;

	public override void OnClose()
	{
		componentsItems.Clear();
		base.OnClose();
	}

	protected override void Awake()
	{
		_myCanvas = UIMainInterface.MainInterface.myCanvas;
		base.Awake();
	}

	public void SetPosition()
	{
		Vector2 localPoint;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(_myCanvas.transform as RectTransform, Input.mousePosition, _myCanvas.worldCamera, out localPoint);
		float x = ((!(localPoint.x < -250f)) ? 1.25f : (-0.25f));
		float y = ((!(localPoint.y > -30f)) ? 0f : 0.8f);
		localPoint = _myCanvas.transform.TransformPoint(localPoint);
		hintTransform.pivot = new Vector2(x, y);
		hintTransform.transform.localPosition = localPoint;
	}

	internal void Init(ItemCraftData receipe)
	{
		if (receipe != null)
		{
			Init(receipe.Item.id, receipe.Item.name.CapitalLocalize(), null, receipe.Time, receipe.Components);
		}
	}

	internal void Init(int _itemId, string _title, string _description, int _time, IList<Item> _items, bool _hideOwned = false)
	{
		Open();
		titleText.enabled = !string.IsNullOrEmpty(_title);
		if (titleText.enabled)
		{
			titleText.text = _title;
		}
		timeText.gameObject.SetActive(_time > 0);
		timeText.text = Clocks.SecToTime(_time);
		componentsItems.Clear();
		int num = 0;
		foreach (Item _item in _items)
		{
			ItemPrefab itemPrefab = (ItemPrefab)componentsItems.getElement(num++);
			if (_item.id == Player.Current.Items.Coins.id || _hideOwned)
			{
				itemPrefab.Init(_item.id, _item.Count.ToString());
			}
			else
			{
				itemPrefab.Init(_item);
			}
		}
		countText.text = Player.Current.Items.ItemCount(_itemId).ToString();
		OnInit();
	}

	public void OnInit()
	{
		base.transform.SetAsLastSibling();
		SetPosition();
		base.transform.position = hintTransform.localPosition;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		Close();
	}
}
