using System;
using Foranj.SDK;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BoatBubble : GUIItem, IClickable, IEventSystemHandler
{
	public Text CountText;

	public SpriteRenderer ItemImage;

	public Animation MyAnimation;

	private bool enough;

	private Item myItem;

	private Action onTap;

	public bool Active
	{
		set
		{
			base.gameObject.SetActive(value);
		}
	}

	public void Init(Item _item, Action _onTap)
	{
		if (Player.Active.IsCurrent())
		{
			Active = true;
			myItem = _item;
			onTap = _onTap;
			PlayerItems.ItemsUpdatedEventGlobal -= PlayerItemsOnItemsUpdatedEventGlobal;
			PlayerItems.ItemsUpdatedEventGlobal += PlayerItemsOnItemsUpdatedEventGlobal;
			Init();
		}
	}

	private void Init()
	{
		ItemImage.sprite = myItem.Data.icon;
		int num = myItem.Count;
		int num2 = Player.Current.Items.ItemCount(myItem.id);
		enough = num <= num2;
		CountText.color = ((!enough) ? GUIItem.BadColor : GUIItem.GoodColor);
		CountText.text = num2 + "/" + num;
		MyAnimation.Play((!enough) ? "ClickIcoStop" : "ClickIcoAnim");
	}

	private void PlayerItemsOnItemsUpdatedEventGlobal(Player player, int pId, int pCount, StatisticTag pStatisticTag)
	{
		if (this == null)
		{
			Debug.LogError("Event called from destroyed object...");
			PlayerItems.ItemsUpdatedEventGlobal -= PlayerItemsOnItemsUpdatedEventGlobal;
		}
		else if (base.gameObject.activeSelf && myItem != null && myItem.id == pId)
		{
			Init();
		}
	}

	private void OnEnable()
	{
		MyAnimation.Play((!enough) ? "ClickIcoStop" : "ClickIcoAnim");
		if (Player.Active.IsCurrent())
		{
			PlayerItems.ItemsUpdatedEventGlobal -= PlayerItemsOnItemsUpdatedEventGlobal;
			PlayerItems.ItemsUpdatedEventGlobal += PlayerItemsOnItemsUpdatedEventGlobal;
		}
	}

	private void OnDisable()
	{
		PlayerItems.ItemsUpdatedEventGlobal -= PlayerItemsOnItemsUpdatedEventGlobal;
	}

	public void OnTap()
	{
		onTap.Execute();
	}
}
